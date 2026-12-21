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
	public class Enemy_Dog : EnemyBase
	{
		private XRandom Random;

		public Enemy_Dog(double x, double y)
			: base(x, y, 5, 5, false)
		{
			this.Random = new XRandom(((uint)x << 16) | (uint)y);
		}

		private bool FacingLeft = false;
		private int WaitFrame;

		private Func<bool> Run = () => false;

		public override int GetGemValue()
		{
			return 200;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (this.WaitFrame = 0; ; this.WaitFrame++)
			{
				while (APCommon.IsOutOfCamera(new D2Point(this.X, this.Y), 50.0)) // 画面外に居るときは休止する。
					yield return true;

				if (!this.Run())
				{
					this.FacingLeft = APGame.I.Player.X < this.X;

					if (
						30 < this.WaitFrame &&
						(
							DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 200.0 ||
							Math.Abs(APGame.I.Player.Y - this.Y) < 32.0
						))
						this.Run = SCommon.Supplier(this.E_Run());

					DD.SetZoom(this.FacingLeft ? 1.0 : -1.0, 1.0);
					DD.Draw(Pictures.Enemy_Dog, new D2Point(this.X, this.Y - 12.0) - APGame.I.Camera.ToD2Point());

					this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y - 12.0), 30.0);
				}
				yield return true;
			}
		}

		private IEnumerable<bool> E_Run()
		{
			APicture[] pictures = new APicture[]
			{
				Pictures.Enemy_Dog, // 1
				Pictures.Enemy_Dog, // 2
				Pictures.Enemy_Dog, // 3
			};

			for (int frame = 0; ; frame++)
			{
				if (
					30 < frame &&
					this.Random.GetRate() <
					(
						DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 400.0 ?
						0.0001 :
						0.03
					))
					break;

				if (this.Random.GetRate() < 0.05)
					this.FacingLeft = APGame.I.Player.X < this.X;

				if (this.FacingLeft)
				{
					if (!APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X - 30.0, this.Y + 20.0))).IsWall())
						this.FacingLeft = false;
				}
				else
				{
					if (!APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X + 30.0, this.Y + 20.0))).IsWall())
						this.FacingLeft = true;
				}

				const double SPEED = 6.0;

				this.X += this.FacingLeft ? -SPEED : SPEED;

				double fluctionY = Math.Sin(frame / 5.0) * 5.0;

				DD.SetZoom(this.FacingLeft ? 1.0 : -1.0, 1.0);
				DD.Draw(pictures[frame / 6 % 3], new D2Point(this.X - APGame.I.Camera.X, this.Y - 22.0 + fluctionY - APGame.I.Camera.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y - 22.0 + fluctionY), 30.0);

				yield return true;
			}
			this.WaitFrame = 0;
		}
	}
}
