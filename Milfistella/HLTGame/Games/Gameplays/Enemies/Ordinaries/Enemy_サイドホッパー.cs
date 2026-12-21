using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;
using HLTStudio.Tools;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_サイドホッパー : EnemyBase
	{
		private readonly int GemValue;
		// 240x160の素材。透明な余白を除き、接地中の足先までを地形判定に含める。
		private const double BODY_HALF_WIDTH = 106.0;
		private const double BODY_HALF_HEIGHT = 58.0;
		// 地上に張り付く場合の接触判定の中心からのズレ・ジャンプ中(ピクセル単位)
		private const double CRASH_JUMP_X_ZURE = 0.0;
		private const double CRASH_JUMP_Y_ZURE = 0.0;
		// 地上に張り付く場合の接触判定の中心からのズレ・接地中(ピクセル単位)
		private const double CRASH_STAND_X_ZURE = 0.0;
		private const double CRASH_STAND_Y_ZURE = 10.0;
		// 画像全体の幅・高さに対する接触判定の割合（1.0で画像と同じ大きさ）。
		private const double CRASH_WIDTH_RATE = 0.7;
		private const double CRASH_HEIGHT_RATE = 0.6;
		private const double GRAVITY = 0.4;
		private const double FALL_SPEED_MAX = 12.0;
		private const int NORMAL_HP = 8;
		private const int HARD_HP = 24;
		private const double STRONG_SPEED_RATE = 1.6;
		private readonly bool Strong;
		private readonly APicture[] AnimationPictures;
		private readonly int Direction;
		private readonly XRandom Random;
		private bool Initialized;
		private bool Grounded;
		private int Facing = -1;
		private int WaitFrame;
		private int WaitDuration = 30;
		private int FacingFrame;
		private int SmallJumps;
		private double TangentSpeed;
		private double NormalSpeed;

		// 面から離れる方向。床8、天井2、左壁6、右壁4。
		public Enemy_サイドホッパー(double x, double y, int direction = 8, bool strong = false, bool highHP = false)
			: base(x, y, highHP ? HARD_HP : NORMAL_HP, 2, false)
		{
			if (direction != 2 && direction != 4 && direction != 6 && direction != 8)
				throw new ArgumentOutOfRangeException("direction");

			this.GemValue = (highHP ? 500 : 200) + (strong ? 100 : 0);
			this.Strong = strong;
			this.AnimationPictures = strong ? (highHP ? Pictures.Enemy_サイドホッパー強硬 : Pictures.Enemy_サイドホッパー強) : (highHP ? Pictures.Enemy_サイドホッパー硬 : Pictures.Enemy_サイドホッパー);
			this.WaitDuration = strong ? 15 : 30;
			this.Direction = direction;
			this.Random = new XRandom(((uint)x << 16) ^ (uint)y ^ ((uint)direction << 24));
		}

		private bool Vertical { get { return this.Direction == 2 || this.Direction == 8; } }
		private int Sign { get { return this.Direction == 2 || this.Direction == 6 ? 1 : -1; } }
		private double HalfX { get { return this.Vertical ? BODY_HALF_WIDTH : BODY_HALF_HEIGHT; } }
		private double HalfY { get { return this.Vertical ? BODY_HALF_HEIGHT : BODY_HALF_WIDTH; } }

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
					if (!this.Initialized)
					{
						this.Crash = ACrash.CreateNone();
						yield return true;
						continue;
					}
					this.Grounded = true;
					this.ChooseFacing();
				}

				if (this.Grounded)
				{
					// 支持面がなくなった場合は、その面の重力方向へ落下する。
					if (!this.IsBodyBlocked(this.X - (this.Vertical ? 0.0 : this.Sign * 0.5), this.Y - (this.Vertical ? this.Sign * 0.5 : 0.0)))
						this.Grounded = false;
					else
					{
						this.WaitFrame++;
						if (++this.FacingFrame >= (this.Strong ? 12 : 24))
							this.ChooseFacing();
						if (this.WaitDuration <= this.WaitFrame && (0 < this.SmallJumps || this.IsPlayerNear() || this.IsPlayerAbove()))
							this.StartJump(false);
					}
				}
				if (!this.Grounded)
					this.Move();

				if (this.X + this.HalfX < 0.0 || APGame.I.Field.W < this.X - this.HalfX ||
					this.Y + this.HalfY < 0.0 || APGame.I.Field.H < this.Y - this.HalfY)
					yield break;

				bool preparing = this.WaitDuration - 8 <= this.WaitFrame && (0 < this.SmallJumps || this.IsPlayerNear() || this.IsPlayerAbove());
				int frame = this.Grounded ? (preparing ? 1 : 0) : 2;
				APicture picture = this.AnimationPictures[frame];
				double offset = frame == 1 ? -4.0 : 0.0;
				double drawX = this.X - (this.Vertical ? 0.0 : this.Sign * offset);
				double drawY = this.Y - (this.Vertical ? this.Sign * offset : 0.0);
				if (!this.IsOutOfCamera(picture, drawX, drawY))
				{
					double angle = this.Direction == 8 ? 0.0 : this.Direction == 2 ? Math.PI : this.Direction == 6 ? Math.PI / 2.0 : -Math.PI / 2.0;
					int localSign = this.Direction == 8 || this.Direction == 6 ? 1 : -1;
					// 素材は左向き。天井と右壁では回転後の接線方向も反転する。
					DD.SetZoom(-this.Facing * localSign, 1.0);
					DD.SetRotate(angle);
					DD.Draw(picture, new D2Point(drawX - APGame.I.Camera.X, drawY - APGame.I.Camera.Y));
					double width = picture.W * CRASH_WIDTH_RATE;
					double height = picture.H * CRASH_HEIGHT_RATE;
					// 接地中・ジャンプ中のズレを選び、張り付き面に合わせて回転する。
					double crashOffsetX = this.Grounded ? CRASH_STAND_X_ZURE : CRASH_JUMP_X_ZURE;
					double crashOffsetY = this.Grounded ? CRASH_STAND_Y_ZURE : CRASH_JUMP_Y_ZURE;
					double crashX = this.X + (this.Vertical ? localSign * crashOffsetX : -this.Sign * crashOffsetY);
					double crashY = this.Y + (this.Vertical ? -this.Sign * crashOffsetY : localSign * crashOffsetX);
					this.Crash = ACrash.CreateRect(D4Rect.XYWH(crashX, crashY, this.Vertical ? width : height, this.Vertical ? height : width));
				}
				else
					this.Crash = ACrash.CreateNone();

				yield return true;
			}
		}

		protected override void P_Damaged(WeaponBase shot, int damagePoint)
		{
			base.P_Damaged(shot, damagePoint);
			if (this.Initialized && this.Grounded)
				this.StartJump(true);
		}

		private double PlayerTangent { get { return this.Vertical ? APGame.I.Player.X - this.X : APGame.I.Player.Y - this.Y; } }
		private double PlayerNormal { get { return (this.Vertical ? APGame.I.Player.Y - this.Y : APGame.I.Player.X - this.X) * this.Sign; } }

		private bool IsPlayerNear()
		{
			return Math.Abs(this.PlayerTangent) < (this.Strong ? 420.0 : 280.0) && -80.0 < this.PlayerNormal && this.PlayerNormal < (this.Strong ? 360.0 : 240.0);
		}

		private bool IsPlayerAbove()
		{
			// 壁・天井型では「上部」を、その張り付き面から離れる側に読み替える。
			return Math.Abs(this.PlayerTangent) < (this.Strong ? 240.0 : 160.0) && 120.0 < this.PlayerNormal && this.PlayerNormal < (this.Strong ? 700.0 : 560.0);
		}

		private void ChooseFacing()
		{
			int side = Math.Sign(this.PlayerTangent);
			if (side != 0)
				this.Facing = side;
			// 同じ高さでは確実にプレイヤーへ向く。壁型は面からの距離を用いる。
			if (80.0 < Math.Abs(this.PlayerNormal) && this.Random.GetRate() < (this.Strong ? 0.05 : 0.2))
				this.Facing = -this.Facing;
			this.FacingFrame = 0;
		}

		private void StartJump(bool damaged)
		{
			this.ChooseFacing();
			if (!damaged && this.SmallJumps == 0 && !this.IsPlayerAbove() && this.Random.GetRate() < 0.45)
				this.SmallJumps = 2 + (int)(this.Random.GetRate() * 3.0);
			bool small = !damaged && 0 < this.SmallJumps;
			if (small)
				this.SmallJumps--;
			else
				this.SmallJumps = 0;

			this.NormalSpeed = small ? 4.0 + this.Random.GetRate() * 2.0 : 8.0 + this.Random.GetRate() * 5.0;
			this.TangentSpeed = this.Facing * (small ? 2.0 + this.Random.GetRate() : 3.0 + this.Random.GetRate() * 2.0);
			this.WaitDuration = small ? 10 + (int)(this.Random.GetRate() * 9.0) : 24 + (int)(this.Random.GetRate() * 25.0);
			if (this.Strong)
			{
				// 反応範囲と向きの追従に加え、横移動を速め、着地後の待機も短縮する。
				this.TangentSpeed *= STRONG_SPEED_RATE;
				this.WaitDuration = Math.Max(6, this.WaitDuration / 2);
			}
			this.WaitFrame = 0;
			this.Grounded = false;
		}

		private void Move()
		{
			// 各面に向かう重力で放物線を描く。接線方向はジャンプ開始時に決める。
			if (this.MoveAxis(this.TangentSpeed, !this.Vertical))
			{
				this.TangentSpeed = -this.TangentSpeed;
				this.Facing = -this.Facing;
			}
			// 壁型は面から離れる方向が水平なので、その速度も強化する。
			if (this.MoveAxis(this.NormalSpeed * this.Sign * (!this.Vertical && this.Strong ? STRONG_SPEED_RATE : 1.0), this.Vertical))
			{
				if (this.NormalSpeed < 0.0)
				{
					this.Grounded = true;
					this.WaitFrame = 0;
					this.TangentSpeed = 0.0;
				}
				this.NormalSpeed = 0.0;
			}
			if (!this.Grounded)
				this.NormalSpeed = Math.Max(-FALL_SPEED_MAX, this.NormalSpeed - GRAVITY);
		}

		private bool IsOutOfCamera(APicture picture, double drawX, double drawY)
		{
			// 描画位置の補正と壁型の90度回転を含む画像矩形で判定する。
			double halfWidth = (this.Vertical ? picture.W : picture.H) / 2.0;
			double halfHeight = (this.Vertical ? picture.H : picture.W) / 2.0;
			return drawX + halfWidth <= APGame.I.Camera.X ||
				APGame.I.Camera.X + GameConfig.ScreenSize.W <= drawX - halfWidth ||
				drawY + halfHeight <= APGame.I.Camera.Y ||
				APGame.I.Camera.Y + GameConfig.ScreenSize.H <= drawY - halfHeight;
		}

		private bool AttachInitially()
		{
			I2Point center = APCommon.ToTablePoint(new D2Point(this.X, this.Y));
			int limit = this.Vertical ? APGame.I.Field.H / APConsts.TILE_H : APGame.I.Field.W / APConsts.TILE_W;
			for (int distance = 0; distance <= limit; distance++)
			{
				I2Point tile = new I2Point(center.X - (this.Vertical ? 0 : this.Sign * distance), center.Y - (this.Vertical ? this.Sign * distance : 0));
				I2Point outside = new I2Point(tile.X + (this.Vertical ? 0 : this.Sign), tile.Y + (this.Vertical ? this.Sign : 0));
				if (!APGame.I.Field.GetTile(tile).IsWall() || APGame.I.Field.GetTile(outside).IsWall())
					continue;

				double x = this.Vertical ? this.X : (tile.X + (this.Sign > 0 ? 1 : 0)) * APConsts.TILE_W + this.Sign * this.HalfX;
				double y = this.Vertical ? (tile.Y + (this.Sign > 0 ? 1 : 0)) * APConsts.TILE_H + this.Sign * this.HalfY : this.Y;
				if (this.IsBodyBlocked(x, y))
					continue;
				this.X = x;
				this.Y = y;
				return true;
			}
			return false;
		}

		private bool IsBodyBlocked(double x, double y)
		{
			I2Point lt = APCommon.ToTablePoint(new D2Point(x - this.HalfX + 0.000001, y - this.HalfY + 0.000001));
			I2Point rb = APCommon.ToTablePoint(new D2Point(x + this.HalfX - 0.000001, y + this.HalfY - 0.000001));
			for (int tx = lt.X; tx <= rb.X; tx++)
				for (int ty = lt.Y; ty <= rb.Y; ty++)
					if (APGame.I.Field.GetTile(new I2Point(tx, ty)).IsWall())
						return true;
			return false;
		}

		private bool MoveAxis(double amount, bool vertical)
		{
			// 高い跳躍でも1ピクセル以下ずつ調べ、薄い地形を通り抜けない。
			int steps = (int)Math.Ceiling(Math.Abs(amount));
			if (steps == 0)
				return false;
			double step = amount / steps;
			for (int index = 0; index < steps; index++)
			{
				double x = this.X + (vertical ? 0.0 : step);
				double y = this.Y + (vertical ? step : 0.0);
				I2Point lt = APCommon.ToTablePoint(new D2Point(x - this.HalfX + 0.000001, y - this.HalfY + 0.000001));
				I2Point rb = APCommon.ToTablePoint(new D2Point(x + this.HalfX - 0.000001, y + this.HalfY - 0.000001));
				bool blocked = false;
				for (int tx = lt.X; tx <= rb.X; tx++)
					for (int ty = lt.Y; ty <= rb.Y; ty++)
					{
						if (!APGame.I.Field.GetTile(new I2Point(tx, ty)).IsWall())
							continue;
						blocked = true;
						if (vertical)
							y = step > 0.0 ? Math.Min(y, ty * APConsts.TILE_H - this.HalfY) : Math.Max(y, (ty + 1) * APConsts.TILE_H + this.HalfY);
						else
							x = step > 0.0 ? Math.Min(x, tx * APConsts.TILE_W - this.HalfX) : Math.Max(x, (tx + 1) * APConsts.TILE_W + this.HalfX);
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
