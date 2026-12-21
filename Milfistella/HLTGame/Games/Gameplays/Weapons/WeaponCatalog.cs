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

		public enum Shot_e
		{
			NORMAL = 0,
			FIRE_BALL,
			LASER,
			WAVE_BEAM,
			RAPID,
		}

		private void AddItems()
		{
			// Shot_e の並びと一致すること。例えば、最初の "通常弾" は Shot_e.NORMAL と対応する。
			//
			AddItem("通常弾");
			AddItem("ファイアボール");
			AddItem("貫通レーザー");
			AddItem("波動ビーム");
			AddItem("高速連射弾");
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
