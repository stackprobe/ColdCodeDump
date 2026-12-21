using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Enemies.Bullets;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class FigureEightEnemy : EnemyBase
	{
		private const double CENTER_X = 228.0;
		private const double CENTER_Y = 190.0;
		private const double X_RADIUS = 145.0;
		private const double Y_RADIUS = 85.0;
		private const int FIRE_INTERVAL = 90;

		public FigureEightEnemy()
			: base(CENTER_X, -50.0, 45)
		{ }

		protected override IEnumerable<bool> E_EachFrame()
		{
			for (int frame = 0; ; frame++)
			{
				if (this.HP <= 0) // 体力ゼロなので死亡する。(自分で消える方式！)
				{
					DD.TL.Add(SCommon.Supplier(this.KilledEffect()));
					SoundEffects.EnemyKilled.Play();
					break;
				}

				if (frame < 60)
				{
					this.X = CENTER_X;
					this.Y = -50.0 + frame * 2.8;
				}
				else if (frame < 360)
				{
					double t = (frame - 60) * 0.045;

					this.X = CENTER_X + Math.Sin(t) * X_RADIUS;
					this.Y = CENTER_Y + Math.Sin(t * 2.0) * Y_RADIUS;
				}
				else
				{
					this.Y += 3.5;
				}

				if (BattleField.Screen.H + 80.0 < this.Y)
					break; // 画面外に出たので消える。(自分で退場する方式！)

				if (
					60 <= frame &&
					frame < 360 &&
					frame % FIRE_INTERVAL == 0
					)
				{
					GEMain.I.EnemyController.Add(new OrdinaryBullet(this.X, this.Y));
				}

				DD.SetBright(new D3Color(0.6, 1.0, 0.8));
				DD.Draw(Pictures.KOrdinaryEnemyB, new D2Point(this.X, this.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), 42.0);

				yield return true;
			}
		}

		private IEnumerable<bool> KilledEffect()
		{
			foreach (AScene scene in AScene.Create(8))
			{
				double size = 550.0 - 260.0 * scene.Rate;

				DD.SetAlpha(0.45);
				DD.SetBright(new D3Color(0.4, 1.0, 0.8));
				DD.SetSize(new D2Size(size, size));
				DD.Draw(Pictures.WhiteCircle, new D2Point(this.X, this.Y));

				yield return true;
			}
		}
	}
}
