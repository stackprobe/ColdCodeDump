using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Enemies.Bullets;
using HLTStudio.Games.Gameplays.Enemies.Items;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class OrdinaryEnemy : EnemyBase
	{
		private double Speed;

		public OrdinaryEnemy()
			: this(
				(double)SCommon.CRandom.GetRange(100, 300),
				SCommon.CRandom.GetDoubleRange(3.0, 6.0),
				SCommon.CRandom.GetBoolean())
		{ }

		private OrdinaryEnemy(double y, double speed, bool movingRight)
			: base(movingRight ? -100.0 : BattleField.Screen.W + 100.0, y, 30)
		{
			this.Speed = movingRight ? speed : -speed;
		}

		protected override IEnumerable<bool> E_EachFrame()
		{
			for (int frame = 0; ; frame++)
			{
				if (this.HP <= 0) // 体力ゼロなので死亡する。(自分で消える方式！)
				{
					DD.TL.Add(SCommon.Supplier(this.KilledEffect()));
					SoundEffects.EnemyKilled.Play();
					GEMain.I.EnemyController.Add(new OrdinaryItem(this.X, this.Y));
					break;
				}

				this.X += this.Speed;

				if (
					this.X < -100.0 ||
					this.X > BattleField.Screen.W + 100.0
					)
					break; // 画面外に出たので消える。(自分で退場する方式！)

				if (!DD.IsOutOf(
					new D4Rect(0, 0, BattleField.Screen.W, BattleField.Screen.H),
					new D2Point(this.X, this.Y)
					))
				{
					if ((frame / 80) % 2 == 1)
					{
						if (frame % 8 == 0)
						{
							GEMain.I.EnemyController.Add(new OrdinaryBullet(this.X, this.Y));
						}
					}
				}

				//DD.AddBright(this.Crashed ? 1.0 : 0.0);
				DD.Draw(Pictures.OrdinaryEnemy, new D2Point(this.X, this.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), 40.0);

				yield return true;
			}
		}

		private IEnumerable<bool> KilledEffect()
		{
			foreach (AScene scene in AScene.Create(5))
			{
				double size = 500 - 200 * scene.Rate;

				DD.SetAlpha(0.5);
				DD.SetBright(new D3Color(1.0, 1.0, 0.0));
				DD.SetSize(new D2Size(size, size));
				DD.Draw(Pictures.WhiteCircle, new D2Point(this.X, this.Y));

				yield return true;
			}
		}
	}
}
