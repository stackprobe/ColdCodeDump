using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio.Games.Gameplays.Weapons
{
	public class WeaponCatalog
	{
		private static WeaponCatalog _i = null;

		public static WeaponCatalog I
		{
			get
			{
				if (_i == null)
					_i = new WeaponCatalog();

				return _i;
			}
		}

		private List<string> Names = new List<string>();

		private WeaponCatalog()
		{
			AddItems();
		}

		private void AddItems()
		{
			AddItem("Normal");
			// ...
		}

		private void AddItem(string name)
		{
			this.Names.Add(name);
		}

		public IList<string> GetNames()
		{
			return this.Names;
		}
	}
}
