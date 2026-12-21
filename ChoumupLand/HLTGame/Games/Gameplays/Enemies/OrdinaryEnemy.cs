using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class OrdinaryEnemy : EnemyBase
	{
		private double Speed;

		public OrdinaryEnemy()
			: this(
				(double)SCommon.CRandom.GetRange(GameConfig.ScreenSize.W - 250, GameConfig.ScreenSize.W - 50),
				SCommon.CRandom.GetDoubleRange(3.0, 6.0),
				SCommon.CRandom.GetBoolean())
		{ }

		private OrdinaryEnemy(double x, double speed, bool movingDown)
			: base(x, movingDown ? -100.0 : BattleField.Screen.H + 100.0, 30)
		{
			this.Speed = movingDown ? speed : -speed;
		}

		protected override IEnumerable<bool> E_EachFrame()
		{
			for (; ; )
			{
				if (this.HP <= 0)
				{
					DD.TL.Add(SCommon.Supplier(this.KilledEffect()));
					SoundEffects.EnemyKilled.Play();
					break;
				}

				this.Y += this.Speed;

				if (
					this.X < -100.0 ||
					this.X > BattleField.Screen.W + 100.0
					)
					break;

				DD.Draw(Pictures.OrdinaryEnemy, new D2Point(this.X, this.Y));

				DD.AddBright(this.Crashed ? 1.0 : 0.0);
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
