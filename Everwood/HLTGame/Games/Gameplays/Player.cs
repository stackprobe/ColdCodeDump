using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;

namespace HLTStudio.Games.Gameplays
{
	/// <summary>
	/// プレイヤーに関する情報と機能
	/// </summary>
	public class Player
	{
		// 48×64 の歩行チップの足元をフィールド上の位置に合わせる。
		internal const double WalkPictureYOffset = 12.0;

		private static readonly APicture[,] LumiWalk = new APicture[,]
		{
			{
				new APicture(@"ルミ\thv8_cirno2_0000.png"),
				new APicture(@"ルミ\thv8_cirno2_0001.png"),
				new APicture(@"ルミ\thv8_cirno2_0002.png"),
				new APicture(@"ルミ\thv8_cirno2_0003.png"),
			},
			{
				new APicture(@"ルミ\thv8_cirno2_0100.png"),
				new APicture(@"ルミ\thv8_cirno2_0101.png"),
				new APicture(@"ルミ\thv8_cirno2_0102.png"),
				new APicture(@"ルミ\thv8_cirno2_0103.png"),
			},
			{
				new APicture(@"ルミ\thv8_cirno2_0200.png"),
				new APicture(@"ルミ\thv8_cirno2_0201.png"),
				new APicture(@"ルミ\thv8_cirno2_0202.png"),
				new APicture(@"ルミ\thv8_cirno2_0203.png"),
			},
			{
				new APicture(@"ルミ\thv8_cirno2_0300.png"),
				new APicture(@"ルミ\thv8_cirno2_0301.png"),
				new APicture(@"ルミ\thv8_cirno2_0302.png"),
				new APicture(@"ルミ\thv8_cirno2_0303.png"),
			},
			{
				new APicture(@"ルミ\thv8_cirno2_0400.png"),
				new APicture(@"ルミ\thv8_cirno2_0401.png"),
				new APicture(@"ルミ\thv8_cirno2_0402.png"),
				new APicture(@"ルミ\thv8_cirno2_0403.png"),
			},
			{
				new APicture(@"ルミ\thv8_cirno2_0500.png"),
				new APicture(@"ルミ\thv8_cirno2_0501.png"),
				new APicture(@"ルミ\thv8_cirno2_0502.png"),
				new APicture(@"ルミ\thv8_cirno2_0503.png"),
			},
		};

		internal APicture GetWalkPicture(int frame)
		{
			return APCommon.GetWalkPicture(LumiWalk, this.FaceDirection, frame);
		}

		public double X = 300.0;
		public double Y = 300.0;
		public int FaceDirection = 2; // プレイヤーが向いている方向(8方向_テンキー方式)
		public ACrash Crash;
		public int MoveFrame;
		public int AttackFrame;
		public int DamageFrame; // 0 == 無効, 1～ == ダメージ中
		public int InvincibilityFrame; // 0 == 無効, 1～ == 無敵時間中

		/// <summary>
		/// プレイヤー描画の代替タスクリスト
		/// </summary>
		public List<Func<bool>> Draw_TL = new List<Func<bool>>();

		public void Draw()
		{
			if (DD.ExecuteTasks(this.Draw_TL))
				return;

			APicture picture;
			bool drawFrontFlag = false; // 敵より前面に描画するか
			bool hantoumeiFlag = false;

			{
				int koma = 1;

				if (1 <= this.MoveFrame)
				{
					koma = (APGame.I.Frame / 5) % 4;

					if (koma == 3)
						koma = 1;
				}
				picture = this.GetWalkPicture(koma);
			}

			if (1 <= this.DamageFrame || 1 <= this.InvincibilityFrame)
			{
				drawFrontFlag = true;
				hantoumeiFlag = true;
			}

			Action routine = () =>
			{
				DD.SetAlpha(hantoumeiFlag ? 0.5 : 1.0);
				DD.SetMosaic();
				// DD.SetZoom(2.0);
				DD.Draw(
					picture,
					new D2Point(
						this.X - APGame.I.Camera.X,
						this.Y - APGame.I.Camera.Y - WalkPictureYOffset
						)
					);
			};

			if (drawFrontFlag)
			{
				DD.TL.Add(DD.Once(routine));
			}
			else
			{
				routine();
			}
		}
	}
}
