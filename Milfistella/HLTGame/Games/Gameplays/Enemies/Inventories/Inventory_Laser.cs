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
	public class Inventory_Laser : InventoryBase
	{
		public Inventory_Laser(double x, double y)
			: base(x, y)
		{ }

		protected override string GetTitle()
		{
			return "壁貫通レーザー";
		}

		protected override APicture GetPicture()
		{
			return Pictures.Inventory_Rapid;
		}

		protected override void Obtained()
		{
			GameStatus.I.ObtainWeapon(WeaponCatalog.Shot_e.LASER);
		}

		protected override bool HasObtained()
		{
			return GameStatus.I.OwnedWeapons.Any(v => v == WeaponCatalog.Shot_e.LASER);
		}
	}
}
