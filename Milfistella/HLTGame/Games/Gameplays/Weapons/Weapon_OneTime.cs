using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Weapons
{
	/// <summary>
	/// コンストラクタに指定された当たり判定を、このフレームだけ適用する。
	/// 手持ち武器を振り回した時の当たり判定などを想定
	/// -- 自機からの攻撃の当たり判定を自弾に設定する仕組みのため、自弾を経由する必要がある。
	/// </summary>
	public class Weapon_OneTime : WeaponBase
	{
		private ACrash OneTimeCrash;

		public Weapon_OneTime(int attackPoint, ACrash crash)
			: base(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2, attackPoint, true)
		{
			this.OneTimeCrash = crash;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			this.Crash = this.OneTimeCrash;

			// このフレームで生き残るために1回だけ真を返す。
			// -- 自弾が死亡するとクラッシュが無視される。
			yield return true;
		}
	}
}
