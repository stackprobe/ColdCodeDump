using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Weapons
{
	public class OrdinaryWeapon : WeaponBase
	{
		public OrdinaryWeapon()
			: base(1)
		{ }

		protected override IEnumerable<bool> E_EachFrame()
		{
			for (; ; )
			{
				if (this.AttackPoint <= 0)
					break;

				this.X += 30.0;

				if (BattleField.Screen.W + 100.0 < this.X)
					break;

				DD.SetSize(new D2Size(16.0, 16.0));
				DD.Draw(Pictures.WhiteCircle, new D2Point(this.X, this.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), 8.0);

				yield return true;
			}
		}

		private IEnumerable<bool> KilledEffect()
		{
			DD.SetAlpha(0.5);
			DD.SetSize(new D2Size(40, 40));
			DD.Draw(Pictures.WhiteCircle, new D2Point(this.X, this.Y));

			yield break;
		}
	}
}
