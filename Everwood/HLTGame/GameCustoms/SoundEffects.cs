using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class SoundEffects
	{
		public static ASoundEffect Dummy = new ASoundEffect(@"General\Muon1s.wav");

		public static ASoundEffect Save = new ASoundEffect(@"Freebie\ユーフルカ\save-01.wav");
		public static ASoundEffect Load = new ASoundEffect(@"Freebie\ユーフルカ\load.wav");
		public static ASoundEffect Buy = new ASoundEffect(@"Freebie\ユーフルカ\shop.wav");

		public static ASoundEffect PlayerDamaged = new ASoundEffect(@"Freebie\小森平\ゲームボタン音\powerdown03.mp3");
		public static ASoundEffect EnemyDamaged = new ASoundEffect(@"Freebie\小森平\打撃攻撃\damage5.mp3");
		public static ASoundEffect EnemyKilled = new ASoundEffect(@"Freebie\小森平\兵器爆発\game_explosion6.mp3");

		public static ASoundEffect CrashToWall = new ASoundEffect(@"Freebie\小森平\ゲームボタン音\coin07.mp3");
	}
}
