using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class Enemy_Entrance : EnemyBase
	{
		/// <summary>
		/// フィールドに侵入した方向
		/// see: TAGameMaster.IntoDirection
		/// </summary>
		public int IntoDirection;

		public Enemy_Entrance(double x, double y, int intoDirection)
			: base(x, y, 0, 0, false)
		{
			this.IntoDirection = intoDirection;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				yield return true;
			}
		}
	}
}
