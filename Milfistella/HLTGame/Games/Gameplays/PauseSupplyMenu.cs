using System;
using System.Linq;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;
using HLTStudio.Games.Gameplays.Supplies;

namespace HLTStudio.Games.Gameplays
{
	public class PauseSupplyMenu
	{
		private const int VISIBLE_ROW_COUNT = 6;
		private const int COLUMN_COUNT = 2;
		private const string FONT_NAME = "木漏れ日ゴシック";
		private const int FONT_SIZE = 22;
		private const int TITLE_FONT_SIZE = 28;
		private const int LEFT = 32;
		private const int TITLE_TOP = 24;
		private const int HP_LEFT = 620;
		private const int LIST_TOP = 88;
		private const int LIST_HEIGHT = 360;
		private const int ICON_SIZE = 48;
		private const int FOOTER_TOP = 478;
		private const int MESSAGE_TOP = 462;
		private static readonly I3Color TextColor = new I3Color(248, 241, 231);
		private static readonly I3Color FocusColor = new I3Color(247, 211, 146);
		private int Index;
		private int ScrollRow;
		private SupplyBase Confirmation;
		private bool Yes;
		private string Message;

		public static void Run(Action drawBack)
		{
			new PauseSupplyMenu().RunMenu(drawBack);
		}

		private void RunMenu(Action drawBack)
		{
			bool inputReady = false;
			for (; ; )
			{
				OwnedSupply[] supplies = GameStatus.I.OwnedSupplies.ToArray();
				this.Index = Math.Max(0, Math.Min(this.Index, supplies.Length - 1));
				bool finish = false;
				if (!inputReady)
					inputReady = InputReleased();
				else if (this.Message != null)
				{
					if (Inputs.A.GetInput() == 1 || Inputs.B.GetInput() == 1 || Inputs.START.GetInput() == 1)
					{
						this.Message = null;
						inputReady = false;
					}
				}
				else if (this.Confirmation != null)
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
							SupplyBase supply = this.Confirmation;
							bool used = GameStatus.I.UseSupply(supply.Id);
							if (used)
								supply.OnUsed();
							else
								supply.OnUnused();
							this.Message = used ? supply.UsedMessage : supply.GetUnusedMessage(GameStatus.I);
						}
						this.Confirmation = null;
						inputReady = false;
					}
				}
				else
				{
					if (supplies.Length > 0)
					{
						if (Inputs.DIR_8.IsPound())
							this.Move(0, -1, supplies.Length);
						if (Inputs.DIR_2.IsPound())
							this.Move(0, 1, supplies.Length);
						if (Inputs.DIR_4.IsPound())
							this.Move(-1, 0, supplies.Length);
						if (Inputs.DIR_6.IsPound())
							this.Move(1, 0, supplies.Length);
						if (Inputs.A.GetInput() == 1)
						{
							this.Confirmation = SupplyCatalog.I.GetSupply(supplies[this.Index].SupplyId);
							this.Yes = true;
							inputReady = false;
						}
					}
					finish = Inputs.B.GetInput() == 1 || Inputs.START.GetInput() == 1;
				}
				// 使用後に0個の行が消えた場合も、カーソルと表示範囲を整える。
				supplies = GameStatus.I.OwnedSupplies.ToArray();
				this.Index = Math.Max(0, Math.Min(this.Index, supplies.Length - 1));
				this.ScrollRow = Math.Max(0, Math.Min(this.ScrollRow, this.Index / COLUMN_COUNT));
				this.ScrollRow = Math.Max(this.ScrollRow, this.Index / COLUMN_COUNT - VISIBLE_ROW_COUNT + 1);
				drawBack();
				this.Draw(supplies);
				DD.EachFrame();
				if (finish)
				{
					DD.FreezeGameUntil(InputReleased);
					return;
				}
			}
		}

		private void Move(int dx, int dy, int count)
		{
			int column = this.Index % COLUMN_COUNT;
			int row = this.Index / COLUMN_COUNT;
			int nextColumn = column + dx;
			int nextRow = row + dy;
			if (nextColumn < 0 || nextColumn >= COLUMN_COUNT || nextRow < 0 || nextRow > (count - 1) / COLUMN_COUNT)
				return;
			int next = nextRow * COLUMN_COUNT + nextColumn;
			if (next < count || dy != 0)
				this.Index = Math.Min(next, count - 1);
		}

		private void Draw(OwnedSupply[] supplies)
		{
			Panel(0, 0, GameConfig.ScreenSize.W, GameConfig.ScreenSize.H, 0.92);
			Print(LEFT, TITLE_TOP, "アイテム", TITLE_FONT_SIZE, FocusColor);
			Print(HP_LEFT, TITLE_TOP, "HP : " + GameStatus.I.HP + " / " + GameStatus.I.HPMax, FONT_SIZE, TextColor);
			int rowStep = LIST_HEIGHT / VISIBLE_ROW_COUNT;
			int columnStep = (GameConfig.ScreenSize.W - LEFT * 2) / COLUMN_COUNT;
			int start = this.ScrollRow * COLUMN_COUNT;
			int end = Math.Min(supplies.Length, start + VISIBLE_ROW_COUNT * COLUMN_COUNT);
			for (int index = start; index < end; index++)
			{
				int x = LEFT + index % COLUMN_COUNT * columnStep;
				int y = LIST_TOP + (index / COLUMN_COUNT - this.ScrollRow) * rowStep;
				SupplyBase supply = SupplyCatalog.I.GetSupply(supplies[index].SupplyId);
				I3Color color = index == this.Index ? FocusColor : TextColor;
				Print(x, y + 12, index == this.Index ? "[>]" : "[ ]", FONT_SIZE, color);
				DD.Draw(supply.Icon, new D2Point(x + 48 + ICON_SIZE / 2, y + ICON_SIZE / 2));
				Print(x + 108, y + 12, supply.Name, FONT_SIZE, color);
				Print(x + columnStep - 100, y + 12, "× " + supplies[index].Count, FONT_SIZE, color);
			}
			if (supplies.Length == 0)
				Print(LEFT, LIST_TOP, "アイテムを持っていません", FONT_SIZE, TextColor);
			if (this.Message != null)
			{
				Panel(LEFT, MESSAGE_TOP - 8, GameConfig.ScreenSize.W - LEFT * 2, 72, 1.0);
				Print(LEFT + 16, MESSAGE_TOP, this.Message, FONT_SIZE, TextColor);
			}
			else if (this.Confirmation != null)
			{
				Panel(160, 196, 640, 152, 1.0);
				Print(184, 220, this.Confirmation.Name + "を使いますか？", FONT_SIZE, TextColor);
				Print(216, 288, (this.Yes ? "[>] " : "[ ] ") + "はい", FONT_SIZE, this.Yes ? FocusColor : TextColor);
				Print(504, 288, (!this.Yes ? "[>] " : "[ ] ") + "いいえ", FONT_SIZE, !this.Yes ? FocusColor : TextColor);
			}
			else if (supplies.Length > VISIBLE_ROW_COUNT * COLUMN_COUNT)
				Print(LEFT, FOOTER_TOP, (start + 1) + "～" + end + " / " + supplies.Length, FONT_SIZE, TextColor);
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
	}
}
