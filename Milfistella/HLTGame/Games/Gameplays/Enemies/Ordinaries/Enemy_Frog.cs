using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Tools;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_Frog : EnemyBase
	{
		private XRandom Random;

		public Enemy_Frog(double x, double y)
			: base(x, y, 3, 3, false)
		{
			this.Random = new XRandom(((uint)x << 16) | (uint)y);
		}

		private bool FacingLeft = false;
		private int WaitFrame;

		private Func<bool> Jump = () => false;

		private const double JUMP_SPEED = 6.0;
		private const double HI_JUMP_SPEED = 12.0;

		public override int GetGemValue()
		{
			return 100;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (this.WaitFrame = 0; ; this.WaitFrame++)
			{
				while (APCommon.IsOutOfCamera(new D2Point(this.X, this.Y), 50.0)) // 画面外に居るときは休止する。
					yield return true;

				if (!this.Jump())
				{
					this.FacingLeft = APGame.I.Player.X < this.X;

					if (
						30 < this.WaitFrame &&
						(
							DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 300.0 ||
							Math.Abs(APGame.I.Player.Y - this.Y) < 32.0
						))
						this.Jump = SCommon.Supplier(this.E_Jump(this.Random.GetRate() < 0.5 ? JUMP_SPEED : HI_JUMP_SPEED));

					DD.SetZoom(this.FacingLeft ? 1.0 : -1.0, 1.0);
					DD.Draw(Pictures.Enemy_Frog, new D2Point(this.X - APGame.I.Camera.X, this.Y - 13 - APGame.I.Camera.Y));

					this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y - 10), 26.0);
				}
				yield return true;
			}
		}

		private IEnumerable<bool> E_Jump(double jumpSpeed)
		{
			double ySpeed = -jumpSpeed;

			const double SPEED_X = 3.0;
			const double GRAVITY = 0.5;

			for (int frame = 0; frame < 15; frame++)
			{
				DD.SetZoom(this.FacingLeft ? 1.0 : -1.0, -1.0);
				DD.Draw(Pictures.Enemy_Frog, new D2Point(this.X - APGame.I.Camera.X, this.Y - 13 - APGame.I.Camera.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y - 16), 26.0);

				yield return true;
			}
			for (int frame = 0; ; frame++)
			{
				if (this.FacingLeft)
				{
					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X - 20.0, this.Y))).IsWall())
						this.FacingLeft = false;
				}
				else
				{
					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X + 20.0, this.Y))).IsWall())
						this.FacingLeft = true;
				}
				if (
					ySpeed < 0.0 && // ? 上昇中
					APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y - 20.0))).IsWall()
					)
					ySpeed = 0.0;

				if (0.0 < ySpeed) // ? 降下中
				{
					I2Point pt = APCommon.ToTablePoint(new D2Point(this.X, this.Y + 30.0));

					if (APGame.I.Field.GetTile(pt).IsWall())
					{
						this.Y = pt.Y * APConsts.TILE_H - APConsts.TILE_H / 2;
						break;
					}
				}
				if (APGame.I.Field.H + 50.0 < this.Y) // ? 画面下に十分出た。
				{
					this.DeadFlag = true; // 消滅
				}

				this.X += this.FacingLeft ? -SPEED_X : SPEED_X;
				this.Y += ySpeed;

				ySpeed += GRAVITY;

				DD.SetZoom(this.FacingLeft ? 1.0 : -1.0, 1.0);
				DD.SetRotate(frame / 5.0 * (this.FacingLeft ? -1.0 : 1.0));
				DD.Draw(Pictures.Enemy_Frog, new D2Point(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), 26.0);

				yield return true;
			}
			this.WaitFrame = 0;
		}
	}
}
