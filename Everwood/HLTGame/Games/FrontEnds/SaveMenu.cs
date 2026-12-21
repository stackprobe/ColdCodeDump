using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using DxLibDLL;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays;

namespace HLTStudio.Games.FrontEnds
{
	/// <summary>
	/// セーブ画面
	/// ゲームプレイ中に(つまり他の名前空間から)呼び出される想定
	/// </summary>
	public static class SaveMenu
	{
		public static int THUMBNAIL_W => 210;
		public static int THUMBNAIL_H => 120;
		public static int THUMBNAIL_DISP_L => GameConfig.ScreenSize.W - THUMBNAIL_W - 20;
		public static int THUMBNAIL_DISP_T => 10;
		public static int THUMBNAIL_MARGIN => 5;

		public static void Run()
		{
			const double BLUR_RATE = 0.5;

			// Interlude
			{
				using (DD.FreeScreen.Section())
				{
					DD.Draw(DD.LastMainScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
				}

				foreach (AScene scene in AScene.Create(30))
				{
					DD.Draw(DD.FreeScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
					DD.Blur(scene.Rate * BLUR_RATE);

					DD.EachFrame();
				}
			}

			string[] items = GameSetting.SaveDataSlots.Select(slot => slot.SerializedString == "" ?
				"----" :
				"[" + slot.SavedDateTime + "]　" + slot.Description).Concat(new string[] { "(キャンセル)" }).ToArray();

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

			SimpleMenu menu = new SimpleMenu(20, 40, 20, GameConfig.ScreenSize.W, "セーブするスロットを選択して下さい。", items, selectedIndex =>
			{
				var thumbnail = selectedIndex < thumbnails.Length ? thumbnails[selectedIndex] : null;
				if (thumbnail != null)
				{
					DD.SetBright(new D3Color(0.5, 1.0, 0.0));
					DD.Draw(Pictures.WhiteBox, new D4Rect(
						THUMBNAIL_DISP_L,
						THUMBNAIL_DISP_T,
						thumbnail.W + THUMBNAIL_MARGIN * 2,
						thumbnail.H + THUMBNAIL_MARGIN * 2
						));

					DX.DrawRectGraph(
						THUMBNAIL_DISP_L + THUMBNAIL_MARGIN,
						THUMBNAIL_DISP_T + THUMBNAIL_MARGIN,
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
				DD.Draw(DD.FreeScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
				DD.Blur(BLUR_RATE);

				if (menu.Draw())
					break;

				DD.EachFrame();
			}

			// Unload thumbnails
			{
				foreach (var thumbnail in thumbnails)
					if (thumbnail != null)
						DX.DeleteGraph(thumbnail.Handle);

				thumbnails = null;
			}

			if (menu.SelectedIndex < GameSetting.SAVE_DATA_SLOT_NUM)
			{
				GameStatus.I.LastSavedFieldName = APGame.I.BattleField.Name;

				byte[] thumbnailPng = DD.FreeScreen.GetImageData();
				thumbnailPng = ResizePngImageData(thumbnailPng, THUMBNAIL_W, THUMBNAIL_H);

				GameSetting.SaveDataSlot slot = GameSetting.SaveDataSlots[menu.SelectedIndex];

				slot.SavedDateTime = SimpleDateTime.Now;
				slot.Description = APGame.I.BattleField.Description;
				slot.SerializedString = GameStatus.I.Serialize();
				slot.ThumbnailPng = thumbnailPng;

				SoundEffects.Save.Play();
			}
			else
			{
				// none
			}

			// Interlude
			{
				foreach (AScene scene in AScene.Create(30))
				{
					DD.Draw(DD.FreeScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
					DD.Blur((1.0 - scene.Rate) * BLUR_RATE);

					DD.EachFrame();
				}

				using (DD.MainScreen.Section()) // ゲームメインに戻ったフレームの描画を補填する。
				{
					DD.Draw(DD.FreeScreen.GetPicture(), new I2Point(GameConfig.ScreenSize.W / 2, GameConfig.ScreenSize.H / 2).ToD2Point());
				}
			}
		}

		private static byte[] ResizePngImageData(
			byte[] srcPngImageData,
			int targetWidth,
			int targetHeight
			)
		{
			using (var mem = new MemoryStream(srcPngImageData))
			using (var img = Image.FromStream(mem))
			using (var bmp = new Bitmap(targetWidth, targetHeight, PixelFormat.Format32bppArgb))
			{
				bmp.SetResolution(img.HorizontalResolution, img.VerticalResolution);

				using (var g = Graphics.FromImage(bmp))
				{
					g.CompositingMode = CompositingMode.SourceCopy;
					g.CompositingQuality = CompositingQuality.HighQuality;
					g.InterpolationMode = InterpolationMode.HighQualityBicubic;
					g.SmoothingMode = SmoothingMode.HighQuality;
					g.PixelOffsetMode = PixelOffsetMode.HighQuality;

					g.DrawImage(
						img,
						new Rectangle(0, 0, targetWidth, targetHeight),
						new Rectangle(0, 0, img.Width, img.Height),
						GraphicsUnit.Pixel
						);
				}

				using (var mem2 = new MemoryStream())
				{
					bmp.Save(mem2, ImageFormat.Png);

					return mem2.ToArray();
				}
			}
		}
	}
}
