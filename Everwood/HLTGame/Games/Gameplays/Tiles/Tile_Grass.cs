using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Tiles
{
	public class Tile_Grass : TileBase
	{
		public override TileBase.Kind_e GetKind()
		{
			return Kind_e.GROUND;
		}

		public override void Draw(I2Point tilePt, D2Point drawPt)
		{
			DD.Draw(Pictures.Grass, drawPt);
		}

		public override void DrawSimply(I2Point tilePt, D2Point drawPt)
		{
			TileCommon.DrawSimply(tilePt, drawPt, Pictures.Grass);
		}
	}
}
