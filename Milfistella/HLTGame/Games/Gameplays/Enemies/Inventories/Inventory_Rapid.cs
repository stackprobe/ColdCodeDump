using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Enemies.Inventories
{
	public class Inventory_Rapid : InventoryBase
	{
		public Inventory_Rapid(double x, double y)
			: base(x, y)
		{ }

		protected override string GetTitle()
		{
			return "高速連射弾";
		}

		protected override APicture GetPicture()
		{
			return Pictures.Inventory_Rapid;
		}

		protected override void Obtained()
		{
			GameStatus.I.ObtainWeapon(WeaponCatalog.Shot_e.RAPID);
		}

		protected override bool HasObtained()
		{
			return GameStatus.I.OwnedWeapons.Any(v => v == WeaponCatalog.Shot_e.RAPID);
		}
	}
}
