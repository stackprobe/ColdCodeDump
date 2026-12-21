using System.Collections.Generic;

namespace HLTStudio.Games.Gameplays.Supplies
{
	public class SupplyCatalog
	{
		public static readonly SupplyCatalog I = new SupplyCatalog();

		private readonly Dictionary<string, SupplyBase> Supplies = new Dictionary<string, SupplyBase>();

		private SupplyCatalog()
		{
			// 新しい Supply_XXX を追加したら、固定IDでここに登録する。
			//
			this.AddSupply(new Supply_HealingPotion());
		}

		private void AddSupply(SupplyBase supply)
		{
			this.Supplies.Add(supply.Id, supply);
		}

		public SupplyBase GetSupply(string id)
		{
			return this.Supplies[id];
		}
	}
}