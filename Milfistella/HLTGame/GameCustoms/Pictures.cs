using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class Pictures
	{
		public static APicture Dummy = new APicture(@"General\Dummy.png");
		public static APicture WhiteBox = new APicture(@"General\WhiteBox.png");
		public static APicture WhiteCircle = new APicture(@"General\WhiteCircle.png");
		public static APicture Transparent = new APicture(@"General\Transparent.png");
		public static APicture Copyright = new APicture(@"Handmade\Copyright.png");

		public static APicture TitleWall = new APicture(@"背景\星月の秘密実験室.png");
		public static APicture MemoryWall = new APicture(@"背景\記憶の魔法書庫.png");

		public static APicture[,] PlayerStands = new APicture[,]
		{
			{
				new APicture(@"ミルフィステラ\Stand_00_00.png"),
				new APicture(@"ミルフィステラ\Stand_00_01.png"),
			},
			{
				new APicture(@"ミルフィステラ\Stand_01_00.png"),
				new APicture(@"ミルフィステラ\Stand_01_01.png"),
			},
		};
		public static APicture[] PlayerAttackDash = new APicture[]
		{
			new APicture(@"ミルフィステラ\AttackDash_00.png"),
			new APicture(@"ミルフィステラ\AttackDash_01.png"),
			new APicture(@"ミルフィステラ\AttackDash_02.png"),
		};
		public static APicture[] PlayerAttackWalk = new APicture[]
		{
			new APicture(@"ミルフィステラ\AttackWalk_00.png"),
			new APicture(@"ミルフィステラ\AttackWalk_01.png"),
			new APicture(@"ミルフィステラ\AttackWalk_02.png"),
		};
		public static APicture[] PlayerDamage = new APicture[]
		{
			new APicture(@"ミルフィステラ\Damage_00.png"),
		};
		public static APicture[] PlayerDash = new APicture[]
		{
			new APicture(@"ミルフィステラ\Dash_00.png"),
			new APicture(@"ミルフィステラ\Dash_01.png"),
			new APicture(@"ミルフィステラ\Dash_02.png"),
		};
		public static APicture[] PlayerJump = new APicture[]
		{
			new APicture(@"ミルフィステラ\Jump_00.png"),
			new APicture(@"ミルフィステラ\Jump_02.png"),
		};
		public static APicture[] PlayerWalk = new APicture[]
		{
			new APicture(@"ミルフィステラ\Walk_00.png"),
			new APicture(@"ミルフィステラ\Walk_01.png"),
			new APicture(@"ミルフィステラ\Walk_02.png"),
		};
		public static APicture PlayerAttack = new APicture(@"ミルフィステラ\Attack.png");
		public static APicture PlayerAttackJump = new APicture(@"ミルフィステラ\AttackJump.png");
		public static APicture PlayerAttackShagami = new APicture(@"ミルフィステラ\AttackShagami.png");
		public static APicture PlayerShagami = new APicture(@"ミルフィステラ\Shagami.png");

		public static APicture 石壁 = new APicture(@"フリー素材\ぴぽや倉庫\石壁.png");
		public static APicture 地中 = new APicture(@"フリー素材\ぴぽや倉庫\地中.png");
		public static APicture 地面 = new APicture(@"フリー素材\ぴぽや倉庫\地面.png");

		public static APicture[] EnemyKilled = new APicture[]
		{
			new APicture(@"フリー素材\ぴぽや倉庫\BattleEffect048\Effect_0001.png"),
			new APicture(@"フリー素材\ぴぽや倉庫\BattleEffect048\Effect_0002.png"),
			new APicture(@"フリー素材\ぴぽや倉庫\BattleEffect048\Effect_0003.png"),
			new APicture(@"フリー素材\ぴぽや倉庫\BattleEffect048\Effect_0004.png"),
			new APicture(@"フリー素材\ぴぽや倉庫\BattleEffect048\Effect_0005.png"),
		};

		public static APicture Wall0001 = new APicture(@"背景\光脈の地底湖.png");
		public static APicture Wall0002 = new APicture(@"背景\月光の珊瑚海岸.png");
		public static APicture Wall0003 = new APicture(@"背景\翠嶺の森と天文台.png");

		public static APicture AdventureHouseRoom = new APicture(@"Adventure\HouseRoom.png");
		public static APicture AdventureMilfistella = new APicture(@"Adventure\Milfistella.png");
		public static APicture AdventureCatMaster = new APicture(@"Adventure\CatMaster.png");
		public static APicture AdventureMessageWindow = new APicture(@"Adventure\MessageWindow.png");
		public static APicture AdventureLogBackground = new APicture(@"Adventure\ConversationLog.png");

		public static APicture House = new APicture(@"構造物\自宅\自宅.png");
		public static APicture HouseEntryBalloon = new APicture(@"効果\HouseEntryBalloon.png");

		public static APicture[] SavePoint = new APicture[]
		{
			new APicture(@"構造物\セーブポイント\SavePoint_01.png"),
			new APicture(@"構造物\セーブポイント\SavePoint_02.png"),
			new APicture(@"構造物\セーブポイント\SavePoint_03.png"),
		};

		public static APicture Inventory_DoubleJump = new APicture(@"Inventories\DoubleJump.png");
		public static APicture Inventory_Rapid = new APicture(@"Inventories\Rapid.png");

		public static APicture InventoryEffect = new APicture(@"フリー素材\ぴぽや倉庫\pipo-hiteffect043.png");

		public static APicture[] Enemy_ジーマ = new APicture[]
		{
			new APicture(@"敵キャラクタ\ジーマ\ジーマ_01.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ_02.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ_03.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ_04.png"),
		};
		public static APicture[] Enemy_ジーマ大型 = new APicture[]
		{
			new APicture(@"敵キャラクタ\ジーマ\ジーマ大_01.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ大_02.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ大_03.png"),
			new APicture(@"敵キャラクタ\ジーマ\ジーマ大_04.png"),
		};

		public static APicture[] Enemy_サイドホッパー = new APicture[]
		{
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_ground_01.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_ground_02.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_jump.png"),
		};

		public static APicture[] Enemy_サイドホッパー強 = new APicture[]
		{
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_green_ground_01.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_green_ground_02.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_green_jump.png"),
		};

		public static APicture[] Enemy_サイドホッパー硬 = new APicture[]
		{
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_purple_ground_01.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_purple_ground_02.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_purple_jump.png"),
		};

		public static APicture[] Enemy_サイドホッパー強硬 = new APicture[]
		{
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_yellow_ground_01.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_yellow_ground_02.png"),
			new APicture(@"敵キャラクタ\サイドホッパー\sidehopper_yellow_jump.png"),
		};

		public static APicture[] Enemy_リオ = new APicture[]
		{
			new APicture(@"敵キャラクタ\リオ\rio_green_koma1.png"),
			new APicture(@"敵キャラクタ\リオ\rio_green_koma2.png"),
		};

		public static APicture[] Enemy_リオ通常色 = new APicture[]
		{
			new APicture(@"敵キャラクタ\リオ\rio_koma1.png"),
			new APicture(@"敵キャラクタ\リオ\rio_koma2.png"),
		};
		public static APicture[] Enemy_リオ黄色 = new APicture[]
		{
			new APicture(@"敵キャラクタ\リオ\rio_yellow_koma1.png"),
			new APicture(@"敵キャラクタ\リオ\rio_yellow_koma2.png"),
		};
		public static APicture[] Enemy_リオ灰色 = new APicture[]
		{
			new APicture(@"敵キャラクタ\リオ\rio_gray_koma1.png"),
			new APicture(@"敵キャラクタ\リオ\rio_gray_koma2.png"),
		};

		public static APicture[] Enemy_スクリー = new APicture[]
		{
			new APicture(@"敵キャラクタ\スクリー\sukurii_koma1.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_koma2.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_koma3.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_koma4.png"),
		};

		public static APicture[] Enemy_スクリー青紫 = new APicture[]
		{
			new APicture(@"敵キャラクタ\スクリー\sukurii_bluepurple_koma1.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_bluepurple_koma2.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_bluepurple_koma3.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_bluepurple_koma4.png"),
		};

		public static APicture[] Enemy_スクリー黄色 = new APicture[]
		{
			new APicture(@"敵キャラクタ\スクリー\sukurii_orangeyellow_koma1.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_orangeyellow_koma2.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_orangeyellow_koma3.png"),
			new APicture(@"敵キャラクタ\スクリー\sukurii_orangeyellow_koma4.png"),
		};

		public static APicture Enemy_ノコノコ青 = new APicture(@"敵キャラクタ\ノコノコ青.png");
		public static APicture Enemy_ノコノコ赤 = new APicture(@"敵キャラクタ\ノコノコ赤.png");
		public static APicture Enemy_Dog = new APicture(@"敵キャラクタ\Dog.png");
		public static APicture Enemy_Frog = new APicture(@"敵キャラクタ\Frog.png");
	}
}
