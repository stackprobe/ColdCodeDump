using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Weapons
{
	public static class WeaponCommon
	{
		/// <summary>
		/// 汎用・消滅イベント
		/// </summary>
		/// <param name="shot">自弾</param>
		public static void Killed(WeaponBase shot)
		{
			DD.TL.Add(SCommon.Supplier(Effects.Explode(shot.X, shot.Y, 1.0)));
		}
	}
}
