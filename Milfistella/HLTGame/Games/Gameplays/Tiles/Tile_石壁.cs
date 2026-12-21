using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Tiles
{
	public class Tile_石壁 : TileBase
	{
		public override bool IsWall()
		{
			return true;
		}

		public override void Draw(I2Point tilePt, D2Point drawPt)
		{
			DD.Draw(Pictures.石壁, drawPt);
		}

		public override void DrawSimply(I2Point tilePt, D2Point drawPt)
		{
			TileCommon.DrawSimply(tilePt, drawPt, Pictures.石壁);
		}
	}
}
