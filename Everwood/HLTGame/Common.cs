using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio
{
	public static class Common
	{
		/// <summary>
		/// 前の画面 -> 暗転フェードアウト -> 次の画面にフェードイン
		/// という効果を行います。
		/// 30フレームを要します。
		/// DD.FreeScreen を使用します。
		/// </summary>
		public static void 画面の切り替わり_暗転()
		{
			// 徐々に画面を暗くする。
			DD.SetCurtain(-1.0);

			// 現在(前フレーム)の画面を保存する。
			using (DD.FreeScreen.Section())
			{
				DD.Draw(DD.LastMainScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
			}

			// 現在(前フレーム)の画面を 30 フレーム表示し続ける。その間だんだん画面は暗くなる。
			foreach (AScene scene in AScene.Create(30))
			{
				DD.Draw(DD.FreeScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
				DD.EachFrame();
			}

			// ちょうどよい区切りのタイミングなので、ここでリソース解放をしておく。
			DD.Detach();

			// 画面の暗さをもとに戻す。(徐々に戻る)
			DD.SetCurtain(0.0, 10);
		}
	}
}
