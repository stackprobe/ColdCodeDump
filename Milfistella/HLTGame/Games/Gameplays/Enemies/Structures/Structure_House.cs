using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Adventures;

namespace HLTStudio.Games.Gameplays.Enemies.Structures
{
	public class Structure_House : EnemyBase
	{
		// X は家の中心、Y は床面を基準とする。Y の負方向は上。
		private const double ENTRY_CENTER_X = -6.0;
		private const double ENTRY_CENTER_Y = -8.0;
		private const double ENTRY_W = 120.0;
		private const double ENTRY_H = 60.0;

		public Structure_House(double x, double y)
			: base(x, y, 0, 0, false)
		{ }

		private double FloorY => this.Y + APConsts.TILE_H / 2.0;

		public override void DrawBehindPlayer()
		{
			APicture picture = Pictures.House;
			D2Point drawPoint = new D2Point(
				this.X - APGame.I.Camera.X,
				this.FloorY - APGame.I.Camera.Y - picture.H / 2.0);

			DD.Draw(picture, drawPoint);
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				Milfistella player = APGame.I.Player;
				double playerFeetY = player.Y + APConsts.PLAYER_接地判定Pt_Y;

				if (player.DamageFrame == 0 &&
					Math.Abs(player.X - (this.X + ENTRY_CENTER_X)) <= ENTRY_W / 2 &&
					Math.Abs(playerFeetY - (this.FloorY + ENTRY_CENTER_Y)) <= ENTRY_H / 2)
				{
					this.DrawEntryBalloon(player);

					if (Inputs.DIR_8.GetInput() == 1)
					{
						this.EnterHouse();
					}
				}
				yield return true;
			}
		}

		private void DrawEntryBalloon(Milfistella player)
		{
			APicture picture = Pictures.HouseEntryBalloon;
			D2Point drawPoint = new D2Point(
				player.X - APGame.I.Camera.X + 32.0 + picture.W / 2.0,
				player.Y - APGame.I.Camera.Y - 34.0 - picture.H / 2.0);

			DD.Draw(picture, drawPoint);
		}

		private void EnterHouse()
		{
			Common.画面の切り替わり_暗転();

			// イベント突入
			new Adventure_House().Run();

			// フィールドの曲を再生する。
			MusicCatalog.I.GetMusic(APGame.I.Field.MusicProperty).Play();
		}
	}
}
