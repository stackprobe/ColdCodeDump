using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DxLibDLL;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.FrontEnds
{
	public static class ContinueMenu
	{
		/// <summary>
		/// コンテニュー(ロード)画面
		/// セーブデータ：
		/// -- キャンセルした場合は空文字列("")を返す。
		/// </summary>
		/// <returns>セーブデータ(SerializedString)</returns>
		public static string Run()
		{
			string[] items = GameSetting.SaveDataSlots.Select(v => v.SerializedString == "" ?
				"----" :
				"[" + v.SavedDateTime + "]　" + v.Description).Concat(new string[] { "(戻る)" }).ToArray();

			APicture.PictureDataInfo[] thumbnails;

			// Load thumbnails
			{
				thumbnails = GameSetting.SaveDataSlots.Select(slot =>
				{
					byte[] thumbnailPng = slot.ThumbnailPng;

					if (
						thumbnailPng == null || // 2bs
						thumbnailPng.Length == 0
						)
						return null;

					return DD.GetPictureData(thumbnailPng);
				})
				.ToArray();
			}

			try
			{
				SimpleMenu menu = new SimpleMenu(20, 40, 20, GameConfig.ScreenSize.W, "ロードするスロットを選択して下さい。", items, selectedIndex =>
				{
					var thumbnail = selectedIndex < thumbnails.Length ? thumbnails[selectedIndex] : null;
					if (thumbnail != null)
					{
						DD.SetBright(new D3Color(0.5, 1.0, 0.0));
						DD.Draw(Pictures.WhiteBox, new D4Rect(
							SaveMenu.THUMBNAIL_DISP_L,
							SaveMenu.THUMBNAIL_DISP_T,
							thumbnail.W + SaveMenu.THUMBNAIL_MARGIN * 2,
							thumbnail.H + SaveMenu.THUMBNAIL_MARGIN * 2
							));

						DX.DrawRectGraph(
							SaveMenu.THUMBNAIL_DISP_L + SaveMenu.THUMBNAIL_MARGIN,
							SaveMenu.THUMBNAIL_DISP_T + SaveMenu.THUMBNAIL_MARGIN,
							0,
							0,
							thumbnail.W,
							thumbnail.H,
							thumbnail.Handle,
							0
							);
					}
				});

				for (; ; )
				{
					for (; ; )
					{
						DD.Draw(Pictures.KAZ7842gyftdrhfyg, new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());

						if (menu.Draw())
							break;

						DD.EachFrame();
					}

					if (menu.SelectedIndex == GameSetting.SAVE_DATA_SLOT_NUM)
						break;

					GameSetting.SaveDataSlot slot = GameSetting.SaveDataSlots[menu.SelectedIndex];
					string serializedString = slot.SerializedString;

					if (serializedString != "") // ? セーブデータ有り
						return serializedString;

					//SoundEffects.Cat.Play(); // データが無いよ！音
				}
				return ""; // キャンセル
			}
			finally
			{
				// Unload thumbnails
				{
					foreach (var thumbnail in thumbnails)
						if (thumbnail != null)
							DX.DeleteGraph(thumbnail.Handle);

					thumbnails = null;
				}
			}
		}
	}
}
