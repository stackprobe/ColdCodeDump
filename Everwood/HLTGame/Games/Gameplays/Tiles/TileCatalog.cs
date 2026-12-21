using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;

namespace HLTStudio.Games.Gameplays.Tiles
{
	public class TileCatalog
	{
		private static TileCatalog _i = null;

		public static TileCatalog I
		{
			get
			{
				if (_i == null)
					_i = new TileCatalog();

				return _i;
			}
		}

		private List<string> Names = new List<string>();
		private Dictionary<string, Func<TileBase>> Creators = SCommon.CreateDictionary<Func<TileBase>>();

		private TileCatalog()
		{
			AddItems();
		}

		public readonly static string DEFAULT_TILE_NAME = "Grass";

		private void AddItems()
		{
			AddItem(DEFAULT_TILE_NAME, () => new Tile_Grass());
			AddItem("River", () => new Tile_River());
			AddItem("Tree", () => new Tile_Tree());
		}

		private void AddItem(string name, Func<TileBase> creator)
		{
			this.Names.Add(name);
			this.Creators.Add(name, creator);
		}

		public IList<string> GetNames()
		{
			return this.Names;
		}

		public TileBase CreateTile(string name)
		{
			if (!this.Creators.ContainsKey(name))
				throw new Exception("Bad name: " + name);

			TileBase tile = this.Creators[name]();
			return tile;
		}
	}
}
