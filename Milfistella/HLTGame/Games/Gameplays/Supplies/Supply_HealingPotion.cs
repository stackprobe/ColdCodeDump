using System;
using HLTStudio.Commons;
using HLTStudio.GameCommons;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Supplies
{
	public class Supply_HealingPotion : SupplyBase
	{
		private static readonly APicture IconPicture = new APicture(@"Supply\HealingPotion.png");
		private static readonly ASoundEffect HealingSound = new ASoundEffect(@"SoundEffect\HealingPotion_wv_[350].wav");
		private static readonly ASoundEffect RefusedSound = new ASoundEffect(@"SoundEffect\ItemRefused_wv_[350].wav");
		public const string ID = "HealingPotion";
		public override string Id { get { return ID; } }
		public override string Name { get { return "回復薬"; } }
		public override APicture Icon { get { return IconPicture; } }
		public override string UsedMessage { get { return "体力が少し回復した！"; } }

		public override string GetUnusedMessage(GameStatus status)
		{
			return "もう体力は最大です。";
		}

		public override bool TryUse(GameStatus status)
		{
			if (status.HPMax <= status.HP)
				return false;

			status.HP += Math.Min(5, status.HPMax - status.HP);
			return true;
		}

		public override void OnUsed()
		{
			HealingSound.Play();
			DD.TL.Add(SCommon.Supplier(Effects.HealingPotion()));
		}

		public override void OnUnused()
		{
			RefusedSound.Play();
		}
	}
}
