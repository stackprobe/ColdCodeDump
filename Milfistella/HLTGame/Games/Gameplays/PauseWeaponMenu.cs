using System;
using System.Collections.Generic;
using System.Linq;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays
{
	public class PauseWeaponMenu
	{
		// 10種類とリセット・決定・キャンセルを表示。増えた場合はスクロールする。
		private const string FONT_NAME = "木漏れ日ゴシック";
		private const int FONT_SIZE = 22;
		private const int TITLE_FONT_SIZE = 28;
		private const int TITLE_TOP = 24;
		private const int HEADER_TOP = 72;
		private const int MENU_LEFT = 40;
		private const int LIST_LEFT = 520;
		private const int ROW_TOP = 112;
		private const int ROW_STEP = 28;
		private const int VISIBLE_MAGIC_COUNT = 10;
		private const int VISIBLE_MENU_COUNT = VISIBLE_MAGIC_COUNT + 3;
		private const int FOOTER_TOP = 490;
		private const int CONFIRM_LEFT = 180;
		private const int CONFIRM_TOP = 200;
		private const int CONFIRM_WIDTH = 600;
		private const int CONFIRM_HEIGHT = 160;
		private const int CONFIRM_MARGIN = 24;
		private const int CONFIRM_CHOICE_STEP = 240;
		private static readonly I3Color TextColor = new I3Color(248, 241, 231);
		private static readonly I3Color FocusColor = new I3Color(247, 211, 146);
		private static readonly I3Color DisabledColor = new I3Color(112, 112, 128);

		public static void Run(Action drawBack)
		{
			new PauseWeaponMenu().RunMenu(drawBack);
		}

		private WeaponCatalog.Shot_e[] Weapons;
		private List<WeaponCatalog.Shot_e> Selected;
		private int Index;
		private int Scroll;
		// 決定時だけ確認を表示する。
		private bool Confirmation;
		private bool Yes;

		private void RunMenu(Action drawBack)
		{
			GameStatus status = GameStatus.I;
			this.Weapons = status.OwnedWeapons.Distinct().ToArray();
			this.Selected = status.SelectableWeapons.ToList();
			int decideIndex = this.Weapons.Length + 1;
			int cancelIndex = this.Weapons.Length + 2;
			bool inputReady = false;
			for (; ; )
			{
				bool finish = false;
				if (!inputReady)
					inputReady = InputReleased();
				else if (this.Confirmation)
				{
					if (Inputs.DIR_8.IsPound() || Inputs.DIR_2.IsPound() || Inputs.DIR_4.IsPound() || Inputs.DIR_6.IsPound())
						this.Yes = !this.Yes;
					bool decide = Inputs.A.GetInput() == 1;
					if (Inputs.B.GetInput() == 1 || Inputs.START.GetInput() == 1)
					{
						decide = !this.Yes;
						this.Yes = false;
						inputReady = false;
					}
					if (decide)
					{
						if (this.Yes)
						{
							WeaponCatalog.Shot_e current = status.CurrentWeapon;
							status.SelectableWeapons = this.Selected.ToArray();
							status.EquippedWeapon = Math.Max(0, Array.IndexOf(status.SelectableWeapons, current));
							finish = true;
						}
						this.Confirmation = false;
						inputReady = false;
					}
				}
				else
				{
					if (Inputs.DIR_8.IsPound())
						this.Index = (this.Index + cancelIndex) % (cancelIndex + 1);
					if (Inputs.DIR_2.IsPound())
						this.Index = (this.Index + 1) % (cancelIndex + 1);
					if (Inputs.B.GetInput() == 1 || Inputs.START.GetInput() == 1)
					{
						finish = this.Index == cancelIndex;
						this.Index = cancelIndex;
						inputReady = false;
					}
					else if (Inputs.A.GetInput() == 1)
					{
						if (this.Index == 0)
						{
							this.Selected.Clear();
							SoundEffects.Load.Play();
						}
						else if (this.Index < decideIndex)
						{
							WeaponCatalog.Shot_e weapon = this.Weapons[this.Index - 1];
							if (!this.Selected.Contains(weapon))
							{
								this.Selected.Add(weapon);
								SoundEffects.Buy.Play();
							}
						}
						else if (this.Index == cancelIndex)
							finish = true;
						else if (this.Selected.Count > 0)
							this.Confirmation = true;
					}
					if (this.Confirmation)
					{
						this.Yes = true;
						inputReady = false;
					}
				}
				this.Scroll = Math.Max(0, Math.Min(this.Scroll, this.Index));
				this.Scroll = Math.Max(this.Scroll, this.Index - VISIBLE_MENU_COUNT + 1);
				drawBack();
				this.Draw();
				DD.EachFrame();
				if (finish)
				{
					DD.FreezeGameUntil(InputReleased);
					return;
				}
			}
		}

		private void Draw()
		{
			Panel(0, 0, GameConfig.ScreenSize.W, GameConfig.ScreenSize.H, 0.92);
			Print(MENU_LEFT, TITLE_TOP, "使用可能魔法を選択", TITLE_FONT_SIZE, FocusColor);
			Print(MENU_LEFT, HEADER_TOP, "メニュー", FONT_SIZE, TextColor);
			Print(LIST_LEFT, HEADER_TOP, "選択された魔法（切り替え順）", FONT_SIZE, TextColor);
			int decideIndex = this.Weapons.Length + 1;
			int cancelIndex = this.Weapons.Length + 2;
			for (int row = this.Scroll; row <= cancelIndex && row < this.Scroll + VISIBLE_MENU_COUNT; row++)
			{
				bool enabled = true;
				string text;
				if (row == 0)
					text = "リセット";
				else if (row == decideIndex)
				{
					text = "決定";
					enabled = this.Selected.Count > 0;
				}
				else if (row == cancelIndex)
					text = "キャンセル";
				else
				{
					enabled = !this.Selected.Contains(this.Weapons[row - 1]);
					text = GetName(this.Weapons[row - 1]) + (enabled ? "" : "（選択済み）");
				}
				Print(MENU_LEFT, ROW_TOP + (row - this.Scroll) * ROW_STEP,
					(row == this.Index ? "[>] " : "[ ] ") + text, FONT_SIZE,
					!enabled ? DisabledColor : row == this.Index ? FocusColor : TextColor);
			}
			// 表示件数を超えた場合は、末尾に追加した魔法が見えるようにする。
			int start = Math.Max(0, this.Selected.Count - VISIBLE_MAGIC_COUNT);
			for (int row = start; row < this.Selected.Count; row++)
				Print(LIST_LEFT, ROW_TOP + (row - start) * ROW_STEP,
					(row + 1) + ". " + GetName(this.Selected[row]), FONT_SIZE, TextColor);
			if (this.Selected.Count == 0)
				Print(LIST_LEFT, ROW_TOP, "未選択", FONT_SIZE, DisabledColor);
			if (cancelIndex + 1 > VISIBLE_MENU_COUNT)
				Print(MENU_LEFT, FOOTER_TOP, (this.Scroll + 1) + "～" + Math.Min(this.Scroll + VISIBLE_MENU_COUNT, cancelIndex + 1) + " / " + (cancelIndex + 1), FONT_SIZE, TextColor);
			if (start > 0)
				Print(LIST_LEFT, FOOTER_TOP, (start + 1) + "～" + this.Selected.Count + " / " + this.Selected.Count, FONT_SIZE, TextColor);
			if (this.Confirmation)
			{
				Panel(CONFIRM_LEFT, CONFIRM_TOP, CONFIRM_WIDTH, CONFIRM_HEIGHT, 1.0);
				Print(CONFIRM_LEFT + CONFIRM_MARGIN, CONFIRM_TOP + CONFIRM_MARGIN,
					"このリストで決定しますか？", FONT_SIZE, TextColor);
				Print(CONFIRM_LEFT + CONFIRM_MARGIN, CONFIRM_TOP + CONFIRM_MARGIN + ROW_STEP * 2,
					(this.Yes ? "[>] " : "[ ] ") + "はい", FONT_SIZE, this.Yes ? FocusColor : TextColor);
				Print(CONFIRM_LEFT + CONFIRM_MARGIN + CONFIRM_CHOICE_STEP, CONFIRM_TOP + CONFIRM_MARGIN + ROW_STEP * 2,
					(!this.Yes ? "[>] " : "[ ] ") + "いいえ", FONT_SIZE, !this.Yes ? FocusColor : TextColor);
			}
		}

		private static bool InputReleased()
		{
			return Inputs.A.GetInput() == 0 && Inputs.B.GetInput() == 0 && Inputs.START.GetInput() == 0 &&
				Inputs.DIR_8.GetInput() == 0 && Inputs.DIR_2.GetInput() == 0 &&
				Inputs.DIR_4.GetInput() == 0 && Inputs.DIR_6.GetInput() == 0;
		}

		private static void Panel(int x, int y, int width, int height, double alpha)
		{
			DD.SetAlpha(alpha);
			DD.SetBright(new I3Color(22, 18, 35).ToD3Color());
			DD.Draw(Pictures.WhiteBox, new D4Rect(x, y, width, height));
		}

		private static void Print(int x, int y, string text, int size, I3Color color)
		{
			DD.SetPrint(x, y, 0, FONT_NAME, size);
			DD.SetPrintColor(color);
			DD.Print(text);
		}

		private static string GetName(WeaponCatalog.Shot_e weapon)
		{
			return WeaponCatalog.I.GetNames()[(int)weapon];
		}
	}
}
