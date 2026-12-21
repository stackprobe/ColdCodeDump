using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class Enemy_Dungeon : EnemyBase
	{
		public Enemy_Dungeon(double x, double y)
			: base(x, y, 0, 0, false)
		{ }

		private bool EnteredFlag = false;

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				if (
					!this.EnteredFlag &&
					DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 30.0 // 当たり判定
					)
				{
					//DUGameMaster.Run(); // 廃止

					MusicCatalog.I.GetMusic(APGame.I.BattleField.MusicProperty).Play(); // 音楽再開

					this.EnteredFlag = true;
				}

				if (!APCommon.IsOutOfCamera(new D2Point(this.X, this.Y), 100.0)) // カメラ外では描画しない。
				{
					DD.Draw(Pictures.Dummy, new D2Point(this.X, this.Y) - APGame.I.Camera.ToD2Point());
				}

				yield return true;
			}
		}
	}
}
