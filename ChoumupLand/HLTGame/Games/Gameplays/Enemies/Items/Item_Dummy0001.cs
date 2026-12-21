using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio.Games.Gameplays.Enemies.Items
{
	public class Item_Dummy0001 : ItemBase
	{
		public Item_Dummy0001(double x, double y)
			: base(x, y)
		{ }

		protected override IEnumerable<bool> E_EachFrame()
		{
			for (; ; )
			{
				// DUMMY
				// DUMMY
				// DUMMY

				yield return true;
			}
		}
	}
}
