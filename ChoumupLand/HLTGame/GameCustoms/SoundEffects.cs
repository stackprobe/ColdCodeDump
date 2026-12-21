using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class SoundEffects
	{
		public static ASoundEffect Dummy = new ASoundEffect(@"General\muon1s.wav");

		public static ASoundEffect EnemyDamaged = new ASoundEffect(@"Freebie\小森平\打撃攻撃\damage5.mp3");
		public static ASoundEffect EnemyKilled = new ASoundEffect(@"Freebie\小森平\兵器爆発\game_explosion6.mp3");
	}
}
