using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_スクリー : EnemyBase
	{
		private readonly int GemValue;
		// 原寸100x100の透明な余白を除いた、回転軸方向と横方向の大きさ。
		private const double BODY_HALF_LENGTH = 36.0;
		private const double BODY_HALF_WIDTH = 43.0;
		private const int WAIT_FRAME_MAX = 180;
		private const int WAIT_FRAME_MIN = 30;
		private const double APPROACH_DISTANCE = 240.0;
		private const double CLOSE_DISTANCE = 80.0;

		// 発進する方向。テンキー方式：下2、左4、右6、上8。
		private int Direction;
		private bool Initialized;
		private bool Moving;
		private bool HasLanded;
		private int WaitFrame;
		private int MoveFrame;
		private double Speed;
		private double Wobble;
		private double Animation;
		private readonly double WobblePhase;
		private readonly double Acceleration;
		private readonly double FallSpeedMax;
		private readonly APicture[] AnimationPictures;

		public Enemy_スクリー(double x, double y, int direction, int variant = 0)
			: base(x, y, variant == 2 ? 16 : variant == 1 ? 8 : 4, 2, false)
		{
			if (direction != 2 && direction != 4 && direction != 6 && direction != 8)
				throw new ArgumentOutOfRangeException("direction");

			if (variant < 0 || 2 < variant)
				throw new ArgumentOutOfRangeException("variant");

			// 通常、青紫の高速、黄色の超高速。最高速までの時間は共通。
			double speedRate = 1.0 + variant * 0.5;
			this.GemValue = 200 + variant * 100;
			this.Acceleration = 0.35 * speedRate;
			this.FallSpeedMax = 7.0 * speedRate;
			this.AnimationPictures = variant == 2 ? Pictures.Enemy_スクリー黄色 : variant == 1 ? Pictures.Enemy_スクリー青紫 : Pictures.Enemy_スクリー;
			this.Direction = direction;
			this.WobblePhase = (x + y * 3.0) * 0.1;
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
					this.AttachInitially();
					this.Initialized = true;
				}

				if (!this.Moving)
				{
					this.WaitFrame++;
					double distance = new D2Point(this.X, this.Y).GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y));

					if (WAIT_FRAME_MIN <= this.WaitFrame &&
						((this.HasLanded ? WAIT_FRAME_MAX <= this.WaitFrame || distance < CLOSE_DISTANCE : distance < APPROACH_DISTANCE) || this.IsPlayerInFallPath()))
					{
						this.Moving = true;
						this.Speed = 0.0;
						this.MoveFrame = 0;
						this.Wobble = 0.0;
					}
				}
				if (this.Moving)
					this.Move();

				this.Animation = (this.Animation + (this.Moving ? 1.0 / 3.0 : 1.0 / 18.0)) % 4.0;

				// 移動によって画面外へ出たフレームも描画と当たり判定を省略する。
				if (!this.IsOutOfCamera())
				{
					double angle = this.Direction == 2 ? 0.0 : this.Direction == 4 ? Math.PI / 2.0 : this.Direction == 6 ? -Math.PI / 2.0 : Math.PI;

					// 待機中は尾を壁に張り付け、発進時に反転して先端から落下する。
					DD.SetRotate(angle + (this.Moving ? 0.0 : Math.PI));
					DD.Draw(this.AnimationPictures[(int)this.Animation], new D2Point(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y));
					this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), 26.0);
				}
				else
					this.Crash = ACrash.CreateNone();

				yield return true;
			}
		}

		private bool Vertical { get { return this.Direction == 2 || this.Direction == 8; } }
		private int Sign { get { return this.Direction == 2 || this.Direction == 6 ? 1 : -1; } }

		private bool IsPlayerInFallPath()
		{
			double dx = APGame.I.Player.X - this.X;
			double dy = APGame.I.Player.Y - this.Y;
			double forward = (this.Vertical ? dy : dx) * this.Sign;
			double sideways = this.Vertical ? dx : dy;

			// 敵の接触半径26とプレイヤーの幅・高さを含む、進行方向の当たり判定。
			if (forward <= 0.0 || (this.Vertical ? 36.0 : 58.0) < Math.Abs(sideways))
				return false;

			// 接触できる位置までに、本体の幅を塞ぐ地形があれば発進条件に含めない。
			double travel = Math.Max(0.0, forward - (this.Vertical ? 58.0 : 36.0));
			if (travel == 0.0)
				return true;

			double start = (this.Vertical ? this.Y : this.X) + this.Sign * (BODY_HALF_LENGTH + 0.000001);
			double end = (this.Vertical ? this.Y : this.X) + this.Sign * (BODY_HALF_LENGTH + travel);
			double cross = this.Vertical ? this.X : this.Y;
			D2Point lt = this.Vertical ?
				new D2Point(cross - BODY_HALF_WIDTH + 0.000001, Math.Min(start, end)) :
				new D2Point(Math.Min(start, end), cross - BODY_HALF_WIDTH + 0.000001);
			D2Point rb = this.Vertical ?
				new D2Point(cross + BODY_HALF_WIDTH - 0.000001, Math.Max(start, end)) :
				new D2Point(Math.Max(start, end), cross + BODY_HALF_WIDTH - 0.000001);
			I2Point first = APCommon.ToTablePoint(lt);
			I2Point last = APCommon.ToTablePoint(rb);

			for (int x = first.X; x <= last.X; x++)
			{
				for (int y = first.Y; y <= last.Y; y++)
				{
					if (APGame.I.Field.GetTile(new I2Point(x, y)).IsWall())
						return false;
				}
			}
			return true;
		}

		private bool IsOutOfCamera()
		{
			// 透明な余白を除いた矩形で、描画と当たり判定の対象かを判定する。
			double halfX = this.Vertical ? BODY_HALF_WIDTH : BODY_HALF_LENGTH;
			double halfY = this.Vertical ? BODY_HALF_LENGTH : BODY_HALF_WIDTH;
			return this.X + halfX <= APGame.I.Camera.X ||
				APGame.I.Camera.X + GameConfig.ScreenSize.W <= this.X - halfX ||
				this.Y + halfY <= APGame.I.Camera.Y ||
				APGame.I.Camera.Y + GameConfig.ScreenSize.H <= this.Y - halfY;
		}

		private void AttachInitially()
		{
			// 配置セルから初期の張り付き面を探す。壁タイル内に配置した場合にも対応。
			for (int distance = 0; distance <= APConsts.TILE_W * 3; distance++)
			{
				D2Point probe = new D2Point(this.X, this.Y);
				if (this.Vertical) probe.Y -= this.Sign * distance;
				else probe.X -= this.Sign * distance;
				I2Point tile = APCommon.ToTablePoint(probe);
				I2Point outside = new I2Point(tile.X + (this.Vertical ? 0 : this.Sign), tile.Y + (this.Vertical ? this.Sign : 0));

				if (APGame.I.Field.GetTile(tile).IsWall() && !APGame.I.Field.GetTile(outside).IsWall())
				{
					if (this.Vertical)
						this.Y = (tile.Y + (this.Sign > 0 ? 1 : 0)) * APConsts.TILE_H + this.Sign * BODY_HALF_LENGTH;
					else
						this.X = (tile.X + (this.Sign > 0 ? 1 : 0)) * APConsts.TILE_W + this.Sign * BODY_HALF_LENGTH;
					return;
				}
			}
		}

		private void Move()
		{
			this.MoveFrame++;
			this.Speed = Math.Min(this.Speed + this.Acceleration, this.FallSpeedMax);
			// 正弦波の差分を使い、横方向のブレが累積して流されないようにする。
			double wobble = (Math.Sin(this.MoveFrame * 0.18 + this.WobblePhase) - Math.Sin(this.WobblePhase)) * 5.0;
			this.MoveAxis(wobble - this.Wobble, !this.Vertical);
			this.Wobble = wobble;

			if (this.MoveAxis(this.Sign * this.Speed, this.Vertical))
			{
				this.Moving = false;
				this.HasLanded = true;
				this.WaitFrame = 0;
				this.Direction = 10 - this.Direction;
			}
		}

		private bool MoveAxis(double amount, bool vertical)
		{
			// 1ピクセル以下に分割し、速い落下でも薄い壁を通り抜けない。
			int steps = (int)Math.Ceiling(Math.Abs(amount));
			if (steps == 0)
				return false;

			double step = amount / steps;
			double halfX = this.Vertical ? BODY_HALF_WIDTH : BODY_HALF_LENGTH;
			double halfY = this.Vertical ? BODY_HALF_LENGTH : BODY_HALF_WIDTH;

			for (int index = 0; index < steps; index++)
			{
				double x = this.X + (vertical ? 0.0 : step);
				double y = this.Y + (vertical ? step : 0.0);
				I2Point lt = APCommon.ToTablePoint(new D2Point(x - halfX + 0.000001, y - halfY + 0.000001));
				I2Point rb = APCommon.ToTablePoint(new D2Point(x + halfX - 0.000001, y + halfY - 0.000001));
				bool blocked = false;

				for (int tx = lt.X; tx <= rb.X; tx++)
				{
					for (int ty = lt.Y; ty <= rb.Y; ty++)
					{
						if (!APGame.I.Field.GetTile(new I2Point(tx, ty)).IsWall())
							continue;

						blocked = true;
						if (vertical)
							y = step > 0.0 ? Math.Min(y, ty * APConsts.TILE_H - halfY) : Math.Max(y, (ty + 1) * APConsts.TILE_H + halfY);
						else
							x = step > 0.0 ? Math.Min(x, tx * APConsts.TILE_W - halfX) : Math.Max(x, (tx + 1) * APConsts.TILE_W + halfX);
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
