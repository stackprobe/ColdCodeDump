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

		public static bool Is自弾とプレイヤーの間には壁がある(WeaponBase shot, bool 水平方向に進む自弾)
		{
			D2Point a;
			D2Point b;

			if (水平方向に進む自弾)
			{
				a = new D2Point(APGame.I.Player.X, shot.Y);
				b = new D2Point(shot.X, shot.Y);
			}
			else // ? 垂直方向に進む自弾
			{
				a = new D2Point(shot.X, APGame.I.Player.Y);
				b = new D2Point(shot.X, shot.Y);
			}
			int div = (int)(DD.GetDistance(a, b) * 1.5 / APConsts.TILE_W);

			div = Math.Max(div, 3);

			foreach (AScene scene in AScene.Create(div))
			{
				D2Point pt = DD.AToBRate(a, b, scene.Rate);

				if (APGame.I.Field.GetTile(APCommon.ToTablePoint(pt)).IsWall())
					return true;
			}
			return false;
		}
	}
}
