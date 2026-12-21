using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;

namespace HLTStudio.Games.Gameplays.Walls
{
	public class WallCatalog
	{
		private static WallCatalog _i = null;

		public static WallCatalog I
		{
			get
			{
				if (_i == null)
					_i = new WallCatalog();

				return _i;
			}
		}

		private List<string> Names = new List<string>();
		private Dictionary<string, Func<WallBase>> Creators = SCommon.CreateDictionary<Func<WallBase>>();

		private WallCatalog()
		{
			AddItems();
		}

		private void AddItems()
		{
			AddItem("OnePicture_0001", () => new Wall_OnePicture_0001());
			AddItem("OnePicture_0002", () => new Wall_OnePicture_0002());
			AddItem("OnePicture_0003", () => new Wall_OnePicture_0003());
		}

		private void AddItem(string name, Func<WallBase> creator)
		{
			this.Names.Add(name);
			this.Creators.Add(name, creator);
		}

		public IList<string> GetNames()
		{
			return this.Names;
		}

		public WallBase CreateWall(string name)
		{
			if (!this.Creators.ContainsKey(name))
				throw new Exception("Bad name: " + name);

			WallBase wall = this.Creators[name]();
			return wall;
		}
	}
}
