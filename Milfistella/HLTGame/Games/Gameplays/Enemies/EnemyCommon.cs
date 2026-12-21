using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Enemies.Items;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays.Enemies
{
	public static class EnemyCommon
	{
		/// <summary>
		/// 汎用・被弾イベント
		/// </summary>
		/// <param name="enemy">敵</param>
		/// <param name="shot">被弾した自弾</param>
		/// <param name="damagePoint">削られた体力</param>
		public static void Damaged(EnemyBase enemy, WeaponBase shot, int damagePoint)
		{
			SoundEffects.EnemyDamaged.Play();
		}

		/// <summary>
		/// 汎用・消滅イベント
		/// </summary>
		/// <param name="enemy">敵</param>
		/// <param name="destroyed">プレイヤー等(の攻撃行動)によって撃破されたか</param>
		public static void Killed(EnemyBase enemy, bool destroyed)
		{
			if (destroyed) // ? 撃破された。
			{
				DD.TL.Add(SCommon.Supplier(Effects.EnemyKilled(enemy.X, enemy.Y)));
				SoundEffects.EnemyKilled.Play();

				Item_MagicGem.Spawn(enemy.X, enemy.Y, enemy.GetGemValue());
			}
			else // ? 自滅・消滅 etc.
			{
				DD.TL.Add(SCommon.Supplier(Effects.Explode(enemy.X, enemy.Y, 1.0)));
			}
		}
	}
}
