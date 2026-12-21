using System;
using DxLibDLL;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays
{
	/// <summary>
	/// アクションパートのステータス表示。
	/// 文字と縁取りを含めた表示全体に、まとめて不透明度を適用する。
	/// </summary>
	public static class PlayerStatusDisplay
	{
		private const int LEFT = 1;
		private const int TOP = 1;
		private const int HP_METER_LEFT = 1;
		private const int HP_METER_TOP = 1;
		private const int HP_METER_WIDTH = 96;
		private const int TEXT_TOP = 1;
		private const int TEXT_LEFT = HP_METER_LEFT + HP_METER_WIDTH + 8;
		private const double SCOPE_ALPHA = 0.5;

		// VScreen は不透明なので、背景を透過できる描画先を APicture の寿命管理に載せる。
		private static APicture Screen = new APicture(CreateScreen);

		private static APicture.PictureDataInfo CreateScreen()
		{
			int height = DX.GetFontSize() + 2; // デフォルトフォントの高さと上下の縁取り。
			int width = GameConfig.ScreenSize.W - LEFT;
			int handle = DX.MakeScreen(width, height, 1);
			if (handle == -1)
				throw new Exception("MakeScreen failed");

			return new APicture.PictureDataInfo() { Handle = handle, W = width, H = height };
		}

		public static void Draw(bool scopeAdjusted)
		{
			GameStatus status = GameStatus.I;
			int hp = Math.Max(0, status.HP); // 死亡時の内部値 -1 は 0 と表示する。
			double hpRate = status.HPMax <= 0 ? 0.0 : Math.Max(0.0, Math.Min(1.0, (double)hp / status.HPMax));
			int homeDrawScreen = DX.GetDrawScreen();
			int homeBlendMode;
			int homeBlendParam;
			DX.GetDrawBlendMode(out homeBlendMode, out homeBlendParam);

			try
			{
				if (DX.SetDrawScreen(Screen.GetHandle()) != 0)
					throw new Exception("SetDrawScreen failed");

				DX.ClearDrawScreen();
				DX.SetDrawBlendMode(DX.DX_BLENDMODE_ALPHA, 255);

				int meterHeight = DX.GetFontSize();
				Box(HP_METER_LEFT - 1, HP_METER_TOP - 1, HP_METER_WIDTH + 2, meterHeight + 2, new I3Color(232, 255, 240));
				Box(HP_METER_LEFT, HP_METER_TOP, HP_METER_WIDTH, meterHeight, new I3Color(58, 45, 61));
				int filledWidth = (int)Math.Round(HP_METER_WIDTH * hpRate);
				if (0 < filledWidth)
					Box(HP_METER_LEFT, HP_METER_TOP, filledWidth, meterHeight, new I3Color(105, 204, 157));

				string weaponName = WeaponCatalog.I.GetNames()[(int)status.CurrentWeapon];
				status.UpdateDisplayedMagicGem();
				string statusText = $"HP : {hp} / {status.HPMax}  武器 : {weaponName}  Gem : {status.DisplayedMagicGem}";
				DD.SetPrint(TEXT_LEFT, TEXT_TOP, 0);
				DD.SetPrintBorder(new I3Color(8, 24, 16), 1);
				DD.Print(statusText);

				if (DX.SetDrawScreen(homeDrawScreen) != 0)
					throw new Exception("SetDrawScreen failed");

				// 透過画面への描画結果は乗算済みアルファとして原寸で合成する。
				DX.SetDrawBlendMode(DX.DX_BLENDMODE_PMA_ALPHA, scopeAdjusted ? DD.RateToByte(SCOPE_ALPHA) : 255);
				DX.DrawGraph(LEFT, TOP, Screen.GetHandle(), 1);
			}
			finally
			{
				DX.SetDrawScreen(homeDrawScreen);
				DX.SetDrawBlendMode(homeBlendMode, homeBlendParam);
			}
		}

		private static void Box(int x, int y, int w, int h, I3Color color)
		{
			DX.DrawBox(x, y, x + w - 1, y + h - 1, DD.ToDXColor(color), 1);
		}
	}
}
