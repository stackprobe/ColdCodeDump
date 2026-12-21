using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class Enemy_None : EnemyBase
	{
		public Enemy_None()
			: base(0.0, 0.0, 0, 0, false)
		{ }

		protected override IEnumerable<bool> E_Draw()
		{
			yield break;
		}
	}
}
