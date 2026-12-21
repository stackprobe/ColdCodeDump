using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public class EnemyCatalog
	{
		private static EnemyCatalog _i = null;

		public static EnemyCatalog I
		{
			get
			{
				if (_i == null)
					_i = new EnemyCatalog();

				return _i;
			}
		}

		private List<string> Names = new List<string>();
		private Dictionary<string, Func<EnemyBase>> Creators = SCommon.CreateDictionary<Func<EnemyBase>>();

		private static double X = default(double);
		private static double Y = default(double);

		private EnemyCatalog()
		{
			AddItems();
		}

		public readonly static string DEFAULT_ENEMY_NAME = "None";

		private void AddItems()
		{
			AddItem(DEFAULT_ENEMY_NAME, () => new Enemy_None());
			AddItem("Entrance(West)", () => new Enemy_Entrance(X, Y, 4));
			AddItem("Entrance(East)", () => new Enemy_Entrance(X, Y, 6));
			AddItem("Entrance(North)", () => new Enemy_Entrance(X, Y, 8));
			AddItem("Entrance(South)", () => new Enemy_Entrance(X, Y, 2));
			AddItem("Entrance(Center)", () => new Enemy_Entrance(X, Y, 5));
			AddItem("SavePoint", () => new Enemy_SavePoint(X, Y));
			AddItem("Test0001", () => new Enemy_Test0001(X, Y, new I3Color(255, 255, 0)));
			AddItem("Test0002", () => new Enemy_Test0001(X, Y, new I3Color(255, 0, 255)));
			AddItem("Test0003", () => new Enemy_Test0001(X, Y, new I3Color(0, 255, 255)));
			AddItem("Dungeon", () => new Enemy_Dungeon(X, Y));
		}

		private void AddItem(string name, Func<EnemyBase> creator)
		{
			this.Names.Add(name);
			this.Creators.Add(name, creator);
		}

		public IList<string> GetNames()
		{
			return this.Names;
		}

		public EnemyBase CreateEnemy(string name, double x, double y)
		{
			if (!this.Creators.ContainsKey(name))
				throw new Exception("Bad name: " + name);

			X = x;
			Y = y;

			EnemyBase enemy = this.Creators[name]();

			X = default(double);
			Y = default(double);

			return enemy;
		}
	}
}
