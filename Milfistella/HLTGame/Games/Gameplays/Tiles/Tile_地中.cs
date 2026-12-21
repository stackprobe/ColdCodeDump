using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Tiles
{
	public class Tile_地中 : TileBase
	{
		public override bool IsWall()
		{
			return true;
		}

		public override void Draw(I2Point tilePt, D2Point drawPt)
		{
			APicture picture;

			if (tilePt.Y < 1 || APGame.I.Field.GetTile(new I2Point(tilePt.X, tilePt.Y - 1)).IsWall())
				picture = Pictures.地中;
			else
				picture = Pictures.地面;

			DD.Draw(picture, drawPt);
		}

		public override void DrawSimply(I2Point tilePt, D2Point drawPt)
		{
			TileCommon.DrawSimply(tilePt, drawPt, Pictures.地中);
		}
	}
}
