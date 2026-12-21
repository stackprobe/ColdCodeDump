using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;

namespace HLTStudio.Games.Gameplays.Tiles
{
	public class Tile_None : TileBase
	{
		public override bool IsWall()
		{
			return false;
		}

		public override void Draw(I2Point tilePt, D2Point drawPt)
		{
			// noop
		}

		public override void DrawSimply(I2Point tilePt, D2Point drawPt)
		{
			// noop
		}
	}
}
