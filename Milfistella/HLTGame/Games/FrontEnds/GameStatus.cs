using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using HLTStudio.Commons;
using HLTStudio.Games.Gameplays.Weapons;
using HLTStudio.Games.Gameplays.Supplies;
using HLTStudio.Tools;

namespace HLTStudio.Games.FrontEnds
{
	/// <summary>
	/// ゲームの内部状態
	/// セーブ・ロードによってゲームデータスロットに格納・読み込まれる。
	/// インスタンスの初期状態は「ゲームスタート時の状態」でなければならない。
	/// </summary>
	public class GameStatus
	{
		private static GameStatus _i = null;

		public static GameStatus I
		{
			get
			{
				if (_i == null)
					_i = new GameStatus();

				return _i;
			}
		}

		/// <summary>
		/// リセットする。
		/// -- ゲームスタート時の状態に戻す。
		/// </summary>
		public static void Reset()
		{
			_i = null;
		}

		public string LastSavedFieldName = "Default";

		/// <summary>
		/// 体力の最大値
		/// 1～
		/// </summary>
		public int HPMax = 10;

		/// <summary>
		/// 体力
		/// -1 == 死亡
		/// 0 == (不使用・予約)
		/// 1～ == 残り体力
		/// </summary>
		public int HP = 10;

		/// <summary>
		/// 所持マジックジェム
		/// </summary>
		public long MagicGem;
		public long DisplayedMagicGem { get; private set; }

		internal void UpdateDisplayedMagicGem()
		{
			decimal difference = (decimal)this.DisplayedMagicGem - this.MagicGem;
			if (Math.Abs(difference) < 100)
				this.DisplayedMagicGem -= Math.Sign(difference);
			else
				this.DisplayedMagicGem = (long)(this.MagicGem + decimal.Truncate(difference * 0.9m));
		}

		/// <summary>
		/// 装備している武器
		/// 値：
		/// -- SelectableWeapons-のインデックス
		/// </summary>
		public int EquippedWeapon = 0;

		/// <summary>
		/// 所持している武器リスト
		/// 要素の値：
		/// -- WeaponCatalog.Shot_e
		/// </summary>
		public WeaponCatalog.Shot_e[] OwnedWeapons = new WeaponCatalog.Shot_e[]
		{
			WeaponCatalog.Shot_e.NORMAL,
		};

		/// <summary>
		/// C・Dで選択できる魔法。所持魔法から重複なく選び、この順序で切り替える。
		/// 最低1つ必要。
		/// </summary>
		public WeaponCatalog.Shot_e[] SelectableWeapons = new WeaponCatalog.Shot_e[]
		{
			WeaponCatalog.Shot_e.NORMAL,
		};

		public List<OwnedSupply> OwnedSupplies = new List<OwnedSupply>();

		public WeaponCatalog.Shot_e CurrentWeapon
		{
			get { return this.SelectableWeapons[this.EquippedWeapon]; }
		}

		public void ObtainWeapon(WeaponCatalog.Shot_e weapon)
		{
			if (!this.OwnedWeapons.Contains(weapon))
				this.OwnedWeapons = this.OwnedWeapons.Concat(new[] { weapon }).ToArray();

			if (!this.SelectableWeapons.Contains(weapon))
				this.SelectableWeapons = this.SelectableWeapons.Concat(new[] { weapon }).ToArray();

			this.EquippedWeapon = Array.IndexOf(this.SelectableWeapons, weapon);
		}

		public void AddSupply(string supplyId, int count)
		{
			SupplyCatalog.I.GetSupply(supplyId);

			if (count <= 0)
				throw new ArgumentOutOfRangeException("count");

			OwnedSupply owned = this.OwnedSupplies.SingleOrDefault(v => v.SupplyId == supplyId);

			if (owned == null)
				this.OwnedSupplies.Add(new OwnedSupply(supplyId, count));
			else
				owned.Count = checked(owned.Count + count);
		}

		public bool UseSupply(string supplyId)
		{
			OwnedSupply owned = this.OwnedSupplies.SingleOrDefault(v => v.SupplyId == supplyId);

			if (owned == null || owned.Count <= 0 || !SupplyCatalog.I.GetSupply(supplyId).TryUse(this))
				return false;

			owned.Count--;

			if (owned.Count == 0)
				this.OwnedSupplies.Remove(owned);

			return true;
		}

		/// <summary>
		/// ジャンプ回数の上限
		/// 1 == 通常
		/// 2 == 2-段ジャンプまで可能
		/// 3 == 3-段ジャンプまで可能
		/// ...
		/// </summary>
		public int JumpMax = 1;

		private GameStatus()
		{
			// none
		}

		/// <summary>
		/// 開発・デバッグ用にステータスを強化する。
		/// </summary>
		public void Cheat()
		{
			this.OwnedWeapons = new WeaponCatalog.Shot_e[]
			{
				WeaponCatalog.Shot_e.NORMAL,
				WeaponCatalog.Shot_e.RAPID,
			};

			this.SelectableWeapons = this.OwnedWeapons.ToArray();
			this.EquippedWeapon = 0;
			if (!this.OwnedSupplies.Any(v => v.SupplyId == Supply_HealingPotion.ID))
				this.AddSupply(Supply_HealingPotion.ID, 3);

			this.JumpMax = 2;
		}

		private const string SERIALIZED_DATA_START_MARK = "<GameStatus>";
		private const string SERIALIZED_DATA_END_MARK = "</GameStatus>";

		public string Serialize()
		{
			List<object> dest = new List<object>();

			dest.Add(SERIALIZED_DATA_START_MARK);

			// ---- 保存データここから ----

			dest.Add(this.LastSavedFieldName);
			dest.Add(this.HPMax);
			dest.Add(this.HP);
			dest.Add(this.EquippedWeapon);
			dest.Add(IntArrayTools.Serialize(this.OwnedWeapons.Select(v => (int)v).ToArray()));
			dest.Add(this.JumpMax);
			dest.Add(IntArrayTools.Serialize(this.SelectableWeapons.Select(v => (int)v).ToArray()));
			dest.Add(SCommon.Serializer.I.Join(this.OwnedSupplies.Select(v =>
				SCommon.Serializer.I.Join(new[] { v.SupplyId, v.Count.ToString() })).ToArray()));
			dest.Add(this.MagicGem);

			// ---- 保存データここまで ----

			dest.Add(SERIALIZED_DATA_END_MARK);

			return SCommon.Serializer.I.Join(dest.Select(v => v.ToString()).ToArray());
		}

		public void Deserialize(string serializedString)
		{
			string[] src = SCommon.Serializer.I.Split(serializedString);
			int c = 0;

			if (src[c++] != SERIALIZED_DATA_START_MARK)
				throw new Exception("Bad SERIALIZED_DATA_START_MARK");

			// ---- 保存データここから ----

			this.LastSavedFieldName = src[c++];
			this.HPMax = int.Parse(src[c++]);
			this.HP = int.Parse(src[c++]);
			this.EquippedWeapon = int.Parse(src[c++]);
			this.OwnedWeapons = IntArrayTools.Deserialize(src[c++]).Select(v => (WeaponCatalog.Shot_e)v).ToArray();
			this.JumpMax = int.Parse(src[c++]);
			this.SelectableWeapons = IntArrayTools.Deserialize(src[c++]).Select(v => (WeaponCatalog.Shot_e)v).ToArray();
			this.OwnedSupplies = SCommon.Serializer.I.Split(src[c++])
				.Select(v =>
				{
					string[] supplyIdAndCount = SCommon.Serializer.I.Split(v);

					return new OwnedSupply(supplyIdAndCount[0], int.Parse(supplyIdAndCount[1]));
				})
				.ToList();
			this.MagicGem = long.Parse(src[c++]);

			// ---- 保存データここまで ----

			if (src[c++] != SERIALIZED_DATA_END_MARK)
				throw new Exception("Bad SERIALIZED_DATA_END_MARK");

			this.DisplayedMagicGem = this.MagicGem;
		}
	}
}
