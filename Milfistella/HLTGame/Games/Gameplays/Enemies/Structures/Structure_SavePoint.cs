using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Enemies.Structures
{
	public class Structure_SavePoint : EnemyBase
	{
		public Structure_SavePoint(double x, double y)
			: base(x, y, 0, 0, false)
		{ }

		private bool SavedFlag = false;

		private double? GroundY = null;

		public override void DrawBehindPlayer()
		{
			if (!this.GroundY.HasValue)
				this.GroundY = this.FindGroundY();

			APicture picture = Pictures.SavePoint[(DD.ProcFrame / 16) % Pictures.SavePoint.Length];

			// 画像の最下行が台座の接地面。原寸で床の上面に合わせる。
			D2Point drawPoint = new D2Point(this.X, this.GroundY.Value - picture.H / 2.0);

			if (!APCommon.IsOutOfCamera(drawPoint, Math.Max(picture.W, picture.H) / 2.0)) // カメラ外では描画しない。
			{
				DD.Draw(picture, new D2Point(drawPoint.X - APGame.I.Camera.X, drawPoint.Y - APGame.I.Camera.Y));
			}
		}

		private double FindGroundY()
		{
			// 配置マスから下にある実際の床を探し、その上面を接地位置にする。
			I2Point tile = APCommon.ToTablePoint(new D2Point(this.X, this.Y));

			for (int y = tile.Y; y < APGame.I.Field.Table_H; y++)
			{
				if (APGame.I.Field.GetTile(new I2Point(tile.X, y)).IsWall())
					return y * APConsts.TILE_H;
			}
			return this.Y + APConsts.TILE_H / 2.0;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				if (this.SavedFlag)
				{
					if (DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) > 150.0) // ? 当たり判定_復活
					{
						this.SavedFlag = false;
					}
				}
				else
				{
					if (DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 50.0) // 当たり判定
					{
						SaveMenu.Run();
						this.SavedFlag = true;
					}
				}
				yield return true;
			}
		}
	}
}
