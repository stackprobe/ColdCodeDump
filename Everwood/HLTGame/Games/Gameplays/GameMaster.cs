using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays
{
	public class GameMaster
	{
		public static GameMaster I = null;

		public static void Run(string fieldName)
		{
			I = new GameMaster();
			try
			{
				I.Run2(fieldName);
			}
			finally
			{
				I = null;
			}
		}

		private GameMaster()
		{ }

		/// <summary>
		/// フィールドに侵入した方向
		/// 値：
		/// -- 4 == 左から入った。
		/// -- 6 == 右から入った。
		/// -- 8 == 上から入った。
		/// -- 2 == 下から入った。
		/// -- 5 == フィールド固有のスタート地点 (ゲームのスタート地点 or ロード地点)
		/// </summary>
		public int IntoDirection = 5;

		/// <summary>
		/// 最後にフィールドを出たときに向いていた方向(8方向_テンキー方式)
		/// </summary>
		public int LastFaceDirection = 2;

		private void Run2(string fieldName)
		{
			for (; ; )
			{
				int exitDirection = APGame.Run(fieldName, out int faceDirection);

				switch (exitDirection)
				{
					case 4:
					case 6:
					case 8:
					case 2:
						fieldName = APWorld.I.GetNextFieldName(fieldName, exitDirection);
						IntoDirection = 10 - exitDirection;
						LastFaceDirection = faceDirection;
						break;

					default:
						return;
				}
			}
		}
	}
}
