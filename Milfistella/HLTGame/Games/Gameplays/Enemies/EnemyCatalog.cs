using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.Games.Adventures;
using HLTStudio.Games.Gameplays.Enemies.Inventories;
using HLTStudio.Games.Gameplays.Enemies.Ordinaries;
using HLTStudio.Games.Gameplays.Enemies.Structures;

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
			AddItem("SavePoint", () => new Structure_SavePoint(X, Y));
			AddItem("House", () => new Structure_House(X, Y));
			AddItem("MagicShop_OldTown", () => new Structure_MagicShop(X, Y, Adventure_MagicShop.OldTown));
			AddItem("Test0001", () => new Enemy_Test0001(X, Y, new I3Color(255, 255, 0)));
			AddItem("Test0002", () => new Enemy_Test0001(X, Y, new I3Color(255, 0, 255)));
			AddItem("Test0003", () => new Enemy_Test0001(X, Y, new I3Color(0, 255, 255)));
			AddItem("DoubleJump", () => new Inventory_DoubleJump(X, Y));
			AddItem("Laser", () => new Inventory_Laser(X, Y));
			AddItem("Rapid", () => new Inventory_Rapid(X, Y));
			AddItem("青ノコノコ右", () => new Enemy_ノコノコ(X, Y, false, false));
			AddItem("青ノコノコ左", () => new Enemy_ノコノコ(X, Y, false, true));
			AddItem("赤ノコノコ右", () => new Enemy_ノコノコ(X, Y, true, false));
			AddItem("赤ノコノコ左", () => new Enemy_ノコノコ(X, Y, true, true));
			AddItem("Dog", () => new Enemy_Dog(X, Y));
			AddItem("Frog", () => new Enemy_Frog(X, Y));
			AddItem("サイドホッパー地面", () => new Enemy_サイドホッパー(X, Y, 8));
			AddItem("サイドホッパー左壁", () => new Enemy_サイドホッパー(X, Y, 6));
			AddItem("サイドホッパー右壁", () => new Enemy_サイドホッパー(X, Y, 4));
			AddItem("サイドホッパー天井", () => new Enemy_サイドホッパー(X, Y, 2));
			AddItem("サイドホッパー強地面", () => new Enemy_サイドホッパー(X, Y, 8, true, false));
			AddItem("サイドホッパー強左壁", () => new Enemy_サイドホッパー(X, Y, 6, true, false));
			AddItem("サイドホッパー強右壁", () => new Enemy_サイドホッパー(X, Y, 4, true, false));
			AddItem("サイドホッパー強天井", () => new Enemy_サイドホッパー(X, Y, 2, true, false));
			AddItem("サイドホッパー硬地面", () => new Enemy_サイドホッパー(X, Y, 8, false, true));
			AddItem("サイドホッパー硬左壁", () => new Enemy_サイドホッパー(X, Y, 6, false, true));
			AddItem("サイドホッパー硬右壁", () => new Enemy_サイドホッパー(X, Y, 4, false, true));
			AddItem("サイドホッパー硬天井", () => new Enemy_サイドホッパー(X, Y, 2, false, true));
			AddItem("サイドホッパー強硬地面", () => new Enemy_サイドホッパー(X, Y, 8, true, true));
			AddItem("サイドホッパー強硬左壁", () => new Enemy_サイドホッパー(X, Y, 6, true, true));
			AddItem("サイドホッパー強硬右壁", () => new Enemy_サイドホッパー(X, Y, 4, true, true));
			AddItem("サイドホッパー強硬天井", () => new Enemy_サイドホッパー(X, Y, 2, true, true));
			AddItem("リオ", () => new Enemy_リオ(X, Y));
			AddItem("リオ高HP", () => new Enemy_リオ(X, Y, 1));
			AddItem("リオ高速", () => new Enemy_リオ(X, Y, 2));
			AddItem("リオ超高速", () => new Enemy_リオ(X, Y, 3));
			AddItem("スクリー天井", () => new Enemy_スクリー(X, Y, 2));
			AddItem("スクリー地面", () => new Enemy_スクリー(X, Y, 8));
			AddItem("スクリー左壁", () => new Enemy_スクリー(X, Y, 6));
			AddItem("スクリー右壁", () => new Enemy_スクリー(X, Y, 4));
			AddItem("スクリー高速天井", () => new Enemy_スクリー(X, Y, 2, 1));
			AddItem("スクリー高速地面", () => new Enemy_スクリー(X, Y, 8, 1));
			AddItem("スクリー高速左壁", () => new Enemy_スクリー(X, Y, 6, 1));
			AddItem("スクリー高速右壁", () => new Enemy_スクリー(X, Y, 4, 1));
			AddItem("スクリー超高速天井", () => new Enemy_スクリー(X, Y, 2, 2));
			AddItem("スクリー超高速地面", () => new Enemy_スクリー(X, Y, 8, 2));
			AddItem("スクリー超高速左壁", () => new Enemy_スクリー(X, Y, 6, 2));
			AddItem("スクリー超高速右壁", () => new Enemy_スクリー(X, Y, 4, 2));
			AddItem("ジーマ低速低HP", () => new Enemy_ジーマ(X, Y, false, false));
			AddItem("ジーマ低速高HP", () => new Enemy_ジーマ(X, Y, false, true));
			AddItem("ジーマ高速低HP", () => new Enemy_ジーマ(X, Y, true, false));
			AddItem("ジーマ高速高HP", () => new Enemy_ジーマ(X, Y, true, true));
			AddItem("ジーマ大型", () => new Enemy_ジーマ(X, Y, false, true, true));
			AddItem("ジーマ大型02", () => new Enemy_ジーマ(X, Y, false, true, true, 1));
			AddItem("ジーマ大型03", () => new Enemy_ジーマ(X, Y, false, true, true, 2));
			AddItem("ジーマ大型04", () => new Enemy_ジーマ(X, Y, false, true, true, 3));
			AddItem("ジーマ低速低HP反", () => new Enemy_ジーマ(X, Y, false, false, false, counterclockwise: true));
			AddItem("ジーマ低速高HP反", () => new Enemy_ジーマ(X, Y, false, true, false, counterclockwise: true));
			AddItem("ジーマ高速低HP反", () => new Enemy_ジーマ(X, Y, true, false, false, counterclockwise: true));
			AddItem("ジーマ高速高HP反", () => new Enemy_ジーマ(X, Y, true, true, false, counterclockwise: true));
			AddItem("ジーマ大型反", () => new Enemy_ジーマ(X, Y, false, true, true, counterclockwise: true));
			AddItem("ジーマ大型02反", () => new Enemy_ジーマ(X, Y, false, true, true, 1, counterclockwise: true));
			AddItem("ジーマ大型03反", () => new Enemy_ジーマ(X, Y, false, true, true, 2, counterclockwise: true));
			AddItem("ジーマ大型04反", () => new Enemy_ジーマ(X, Y, false, true, true, 3, counterclockwise: true));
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
