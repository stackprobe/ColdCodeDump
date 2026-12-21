using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Enemies.Inventories
{
	public class Inventory_DoubleJump : InventoryBase
	{
		public Inventory_DoubleJump(double x, double y)
			: base(x, y)
		{ }

		protected override string GetTitle()
		{
			return "二段ジャンプ";
		}

		protected override APicture GetPicture()
		{
			return Pictures.Inventory_DoubleJump;
		}

		protected override void Obtained()
		{
			GameStatus.I.JumpMax = 2;
		}

		protected override bool HasObtained()
		{
			return 2 <= GameStatus.I.JumpMax;
		}
	}
}
