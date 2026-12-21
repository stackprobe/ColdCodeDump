using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Adventures;

namespace HLTStudio.Games.Gameplays.Enemies.Structures
{
	public class Structure_MagicShop : EnemyBase
	{
		private const double ENTRY_W = 112.0;
		private const double ENTRY_H = 60.0;
		private const double EXTERIOR_DRAW_OFFSET_Y = 2.0;
		private readonly Adventure_MagicShop.Shop Store;

		public Structure_MagicShop(double x, double y, Adventure_MagicShop.Shop store)
			: base(x, y, 0, 0, false)
		{
			this.Store = store;
		}

		private double FloorY => this.Y + APConsts.TILE_H / 2.0;

		public override void DrawBehindPlayer()
		{
			APicture picture = this.Store.Exterior;
			DD.Draw(picture, new D2Point(
				this.X - APGame.I.Camera.X, this.FloorY - APGame.I.Camera.Y - picture.H / 2.0 + EXTERIOR_DRAW_OFFSET_Y));
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				Milfistella player = APGame.I.Player;
				double feetY = player.Y + APConsts.PLAYER_接地判定Pt_Y;
				if (player.DamageFrame == 0 &&
					Math.Abs(player.X - this.X) <= ENTRY_W / 2 &&
					Math.Abs(feetY - (this.FloorY - 8.0)) <= ENTRY_H / 2)
				{
					APicture picture = Pictures.HouseEntryBalloon; // 「[上] 中に入る」は共通。
					DD.Draw(picture, new D2Point(
						player.X - APGame.I.Camera.X + 32.0 + picture.W / 2.0,
						player.Y - APGame.I.Camera.Y - 34.0 - picture.H / 2.0));

					if (Inputs.DIR_8.GetInput() == 1)
						this.EnterShop();
				}
				yield return true;
			}
		}

		private void EnterShop()
		{
			Common.画面の切り替わり_暗転();
			new Adventure_MagicShop(this.Store).Run();
			MusicCatalog.I.GetMusic(APGame.I.Field.MusicProperty).Play();
		}
	}
}
