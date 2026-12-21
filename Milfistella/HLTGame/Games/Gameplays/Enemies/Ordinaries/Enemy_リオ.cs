using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_リオ : EnemyBase
	{
		private readonly int GemValue;
		// 原寸240x120。2コマ共通の可視範囲に合わせた横長の矩形と描画中心。
		private const double BODY_HALF_WIDTH = 106.0;
		private const double BODY_HALF_HEIGHT = 43.0;
		// 画像全体の幅・高さに対する当たり判定の割合（1.0で画像と同じ大きさ）。
		private const double CRASH_WIDTH_RATE = 0.9;
		private const double CRASH_HEIGHT_RATE = 43.0 / 120.0;
		private const double DRAW_OFFSET_Y = 7.0;
		private const double APPROACH_X = 280.0;
		private const double APPROACH_Y = 560.0;
		private const double RISE_TRIGGER_HALF_WIDTH = 160.0;
		private const double RISE_TRIGGER_HEIGHT = 160.0;
		private const int WAIT_FRAMES = 30;
		private const double DIVE_SPEED = 9.0;
		private const double FLY_SPEED = 5.0;
		private const double RISE_SPEED = 5.0;
		private const double VERTICAL_ACCELERATION = 0.32;

		private enum Motion
		{
			Waiting,
			Diving,
			Flying,
			Rising,
		}

		private readonly double SpeedRate;
		private readonly double HeightCorrectionRate;
		private readonly double HeightCorrectionSpeedMax;
		private readonly APicture[] AnimationPictures;

		private bool Initialized;
		private Motion State;
		private int WaitFrame;
		private bool FlyingAlongGround;
		private int AnimationFrame;
		private int Direction = 1;
		private double SpeedX;
		private double SpeedY;
		private double TargetY;
		private int PreviousPlayerSide;

		public Enemy_リオ(double x, double y)
			: this(x, y, 0)
		{ }

		public Enemy_リオ(double x, double y, int variant)
			: base(x, y, 4 << variant, 2, false)
		{
			if (variant < 0 || 3 < variant)
				throw new ArgumentOutOfRangeException("variant");

			// 緑、通常色の高HP、黄色の高速、灰色の超高速。
			this.GemValue = 200 + variant * 100;
			this.SpeedRate = variant < 2 ? 1.0 : variant == 2 ? 1.5 : 2.0;
			this.HeightCorrectionRate = 0.006 + variant * 0.003;
			this.HeightCorrectionSpeedMax = 0.45 + variant * 0.25;
			this.AnimationPictures = variant == 3 ? Pictures.Enemy_リオ灰色 : variant == 2 ? Pictures.Enemy_リオ黄色 : variant == 1 ? Pictures.Enemy_リオ通常色 : Pictures.Enemy_リオ;
		}

		public override int GetGemValue()
		{
			return this.GemValue;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				if (!this.Initialized)
				{
					this.Initialized = this.AttachInitially();
					// 張り付ける天井がない配置では発進しない。
					if (!this.Initialized)
					{
						this.Crash = ACrash.CreateNone();
						yield return true;
						continue;
					}
				}

				if (this.State == Motion.Waiting)
				{
					this.WaitFrame = Math.Min(this.WaitFrame + 1, WAIT_FRAMES);
					double dx = APGame.I.Player.X - this.X;
					double dy = APGame.I.Player.Y - this.Y;
					if (WAIT_FRAMES <= this.WaitFrame && Math.Abs(dx) < APPROACH_X && 0.0 < dy && dy < APPROACH_Y)
						this.StartDive(false);
				}
				if (this.State != Motion.Waiting)
				{
					this.Move();
					if (this.State != Motion.Waiting)
						this.AnimationFrame = (this.AnimationFrame + 1) % 16;
				}

				// 天井のない場所からフィールド外へ飛び去った個体を残さない。
				if (this.X + BODY_HALF_WIDTH < 0.0 || APGame.I.Field.W < this.X - BODY_HALF_WIDTH ||
					this.Y + BODY_HALF_HEIGHT < 0.0 || APGame.I.Field.H < this.Y - BODY_HALF_HEIGHT)
					yield break;

				if (!this.IsOutOfCamera())
				{
					int frame = this.State == Motion.Waiting ? 0 : this.AnimationFrame / 8;
					APicture picture = this.AnimationPictures[frame];
					DD.Draw(picture, new D2Point(this.X - APGame.I.Camera.X, this.Y + DRAW_OFFSET_Y - APGame.I.Camera.Y));
					this.Crash = ACrash.CreateRect(D4Rect.XYWH(this.X, this.Y, picture.W * CRASH_WIDTH_RATE, picture.H * CRASH_HEIGHT_RATE));
				}
				else
					this.Crash = ACrash.CreateNone();

				yield return true;
			}
		}

		protected override void P_Damaged(WeaponBase shot, int damagePoint)
		{
			base.P_Damaged(shot, damagePoint);
			if (this.Initialized && this.State == Motion.Waiting)
				this.StartDive(true);
		}

		private void StartDive(bool forced)
		{
			this.State = Motion.Diving;
			this.Direction = APGame.I.Player.X < this.X ? -1 : 1;
			// 被弾時はプレイヤーが上にいても、制動距離を確保して必ず下へ飛び出す。
			this.TargetY = forced ? Math.Max(APGame.I.Player.Y, this.Y + 140.0) : APGame.I.Player.Y;
			this.SpeedX = 0.0;
			this.SpeedY = forced ? DIVE_SPEED * this.SpeedRate : 0.0;
			this.FlyingAlongGround = false;
			this.PreviousPlayerSide = Math.Sign(APGame.I.Player.X - this.X);
			this.AnimationFrame = 0;
		}

		private void Move()
		{
			int playerSide = Math.Sign(APGame.I.Player.X - this.X);
			bool passedPlayer = playerSide != 0 && this.PreviousPlayerSide != 0 && playerSide != this.PreviousPlayerSide;
			// X座標が一致したフレームでは直前の側を保持する。
			if (playerSide != 0)
				this.PreviousPlayerSide = playerSide;
			if (passedPlayer && (this.State == Motion.Diving || this.State == Motion.Flying))
				this.State = Motion.Rising;

			double playerHeight = this.Y - BODY_HALF_HEIGHT - APGame.I.Player.Y;
			if (this.State == Motion.Flying &&
				((Math.Abs(APGame.I.Player.X - this.X) <= RISE_TRIGGER_HALF_WIDTH &&
				0.0 < playerHeight && playerHeight <= RISE_TRIGGER_HEIGHT) || this.IsOutOfCamera()))
				this.State = Motion.Rising;

			// 速度倍率の二乗で加減速も変え、旋回と制動に必要な距離を保つ。
			double accelerationRate = this.SpeedRate * this.SpeedRate;
			double verticalAcceleration = VERTICAL_ACCELERATION * accelerationRate;
			double targetX;
			double targetY;
			if (this.State == Motion.Diving)
			{
				double remaining = Math.Max(0.0, this.TargetY - this.Y);
				// 制動距離に合わせて降下速度を落とし、同時に横方向へ加速する。
				targetY = Math.Min(DIVE_SPEED * this.SpeedRate, Math.Sqrt(2.0 * verticalAcceleration * remaining));
				targetX = this.Direction * FLY_SPEED * this.SpeedRate * (1.0 - Math.Min(1.0, remaining / 140.0));
				if (remaining <= 2.0 && this.SpeedY <= this.SpeedRate)
					this.State = Motion.Flying;
			}
			else if (this.State == Motion.Flying)
			{
				targetX = this.Direction * FLY_SPEED * this.SpeedRate;
				// 水平飛行を主としつつ、高度差が縮むほど補正も弱める。
				double correction = (APGame.I.Player.Y - this.Y) * this.HeightCorrectionRate;
				targetY = this.FlyingAlongGround ? 0.0 : Math.Max(-this.HeightCorrectionSpeedMax, Math.Min(this.HeightCorrectionSpeedMax, correction));
			}
			else
			{
				// 横移動の慣性を残して弧を描きながら上昇する。
				targetX = 0.0;
				targetY = -RISE_SPEED * this.SpeedRate;
			}
			this.SpeedX = Approach(this.SpeedX, targetX, 0.14 * accelerationRate);
			this.SpeedY = Approach(this.SpeedY, targetY, verticalAcceleration);

			if (this.MoveAxis(this.SpeedX, false))
			{
				this.SpeedX = -this.SpeedX;
				this.Direction = -this.Direction;
			}
			if (this.MoveAxis(this.SpeedY, true))
			{
				if (this.SpeedY < 0.0 && this.State == Motion.Rising)
				{
					this.State = Motion.Waiting;
					this.SpeedX = 0.0;
					this.SpeedY = 0.0;
					this.WaitFrame = 0;
					this.AnimationFrame = 0;
				}
				else if (0.0 < this.SpeedY)
				{
					// 接地後は地面にめり込まず、その高度で水平飛行を続ける。
					this.SpeedY = 0.0;
					// 上昇へ切り替えた直後の降下慣性による接地では、上昇を維持する。
					if (this.State != Motion.Rising)
					{
						this.FlyingAlongGround = true;
						this.State = Motion.Flying;
					}
				}
				else
				{
					this.SpeedY = 0.0;
					this.State = Motion.Rising;
				}
			}
		}

		private static double Approach(double value, double target, double amount)
		{
			return value < target ? Math.Min(value + amount, target) : Math.Max(value - amount, target);
		}

		private bool IsOutOfCamera()
		{
			return this.X + BODY_HALF_WIDTH <= APGame.I.Camera.X ||
				APGame.I.Camera.X + GameConfig.ScreenSize.W <= this.X - BODY_HALF_WIDTH ||
				this.Y + BODY_HALF_HEIGHT <= APGame.I.Camera.Y ||
				APGame.I.Camera.Y + GameConfig.ScreenSize.H <= this.Y - BODY_HALF_HEIGHT;
		}

		private bool AttachInitially()
		{
			I2Point center = APCommon.ToTablePoint(new D2Point(this.X, this.Y));
			// 配置セルから真上の天井下面を探す。壁タイル内への配置にも対応する。
			for (int ty = center.Y; 0 <= ty; ty--)
			{
				if (!APGame.I.Field.GetTile(new I2Point(center.X, ty)).IsWall() ||
					APGame.I.Field.GetTile(new I2Point(center.X, ty + 1)).IsWall())
					continue;

				double y = (ty + 1) * APConsts.TILE_H + BODY_HALF_HEIGHT;
				if (this.IsBodyBlocked(this.X, y))
					continue;

				this.Y = y;
				return true;
			}
			return false;
		}

		private bool IsBodyBlocked(double x, double y)
		{
			I2Point lt = APCommon.ToTablePoint(new D2Point(x - BODY_HALF_WIDTH + 0.000001, y - BODY_HALF_HEIGHT + 0.000001));
			I2Point rb = APCommon.ToTablePoint(new D2Point(x + BODY_HALF_WIDTH - 0.000001, y + BODY_HALF_HEIGHT - 0.000001));
			for (int tx = lt.X; tx <= rb.X; tx++)
				for (int ty = lt.Y; ty <= rb.Y; ty++)
					if (APGame.I.Field.GetTile(new I2Point(tx, ty)).IsWall())
						return true;
			return false;
		}

		private bool MoveAxis(double amount, bool vertical)
		{
			// 1ピクセル以下に分割し、急降下でも薄い地形を通り抜けない。
			int steps = (int)Math.Ceiling(Math.Abs(amount));
			if (steps == 0)
				return false;

			I2Point previousLt = new I2Point();
			I2Point previousRb = new I2Point();
			bool checkedArea = false;
			double step = amount / steps;
			for (int index = 0; index < steps; index++)
			{
				double x = this.X + (vertical ? 0.0 : step);
				double y = this.Y + (vertical ? step : 0.0);
				I2Point lt = APCommon.ToTablePoint(new D2Point(x - BODY_HALF_WIDTH + 0.000001, y - BODY_HALF_HEIGHT + 0.000001));
				I2Point rb = APCommon.ToTablePoint(new D2Point(x + BODY_HALF_WIDTH - 0.000001, y + BODY_HALF_HEIGHT - 0.000001));
				// 同じ移動処理内で空と確認したタイル範囲は再検索しない。
				if (checkedArea && lt.X == previousLt.X && lt.Y == previousLt.Y && rb.X == previousRb.X && rb.Y == previousRb.Y)
				{
					this.X = x;
					this.Y = y;
					continue;
				}
				previousLt = lt;
				previousRb = rb;
				checkedArea = true;
				bool blocked = false;
				for (int tx = lt.X; tx <= rb.X; tx++)
				{
					for (int ty = lt.Y; ty <= rb.Y; ty++)
					{
						if (!APGame.I.Field.GetTile(new I2Point(tx, ty)).IsWall())
							continue;

						blocked = true;
						if (vertical)
							y = step > 0.0 ? Math.Min(y, ty * APConsts.TILE_H - BODY_HALF_HEIGHT) : Math.Max(y, (ty + 1) * APConsts.TILE_H + BODY_HALF_HEIGHT);
						else
							x = step > 0.0 ? Math.Min(x, tx * APConsts.TILE_W - BODY_HALF_WIDTH) : Math.Max(x, (tx + 1) * APConsts.TILE_W + BODY_HALF_WIDTH);
					}
				}
				this.X = x;
				this.Y = y;
				if (blocked)
					return true;
			}
			return false;
		}
	}
}