using System;

namespace HLTStudio.Games.Gameplays.Supplies
{
	public class OwnedSupply
	{
		public string SupplyId { get; private set; }
		public int Count { get; internal set; }

		public OwnedSupply(string supplyId, int count)
		{
			if (string.IsNullOrEmpty(supplyId) || count <= 0)
				throw new ArgumentException("Bad owned supply");

			this.SupplyId = supplyId;
			this.Count = count;
		}
	}
}