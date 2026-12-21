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

		public static ASoundEffect Save = new ASoundEffect(@"フリー素材\ユーフルカ\save-01.wav");
		public static ASoundEffect Load = new ASoundEffect(@"フリー素材\ユーフルカ\load.wav");
		public static ASoundEffect Buy = new ASoundEffect(@"フリー素材\ユーフルカ\shop.wav");
		public static ASoundEffect Cat = new ASoundEffect(@"フリー素材\小森平\cat_like1a.mp3");

		public static ASoundEffect PlayerDamaged = new ASoundEffect(@"SoundEffect\PlayerDamaged.wav");
		public static ASoundEffect PlayerKilled = new ASoundEffect(@"SoundEffect\PlayerKilled.wav");
		public static ASoundEffect EnemyDamaged = new ASoundEffect(@"フリー素材\小森平\damage5.mp3");
		public static ASoundEffect EnemyKilled = new ASoundEffect(@"フリー素材\小森平\game_explosion6.mp3");
		public static ASoundEffect PlayerJump = new ASoundEffect(@"フリー素材\小森平\jump12.mp3");

		//public static ASoundEffect PlayerShot = new ASoundEffect(@"Shoot_old_Resource\beetlepancake\shot004.wav");
		public static ASoundEffect PlayerShot = new ASoundEffect(@"Shoot_old_Resource\beetlepancake\shot004_wv_[33].wav");
		//public static ASoundEffect PlayerShot = new ASoundEffect(@"Shoot_old_Resource\beetlepancake\shot004_wv_[5].wav");

		public static ASoundEffect InventoryObtained = new ASoundEffect(@"Jingle\inventory-sparkle.mp3");
	}
}
