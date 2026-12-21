using System;
using System.Collections.Generic;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Adventures
{
	public class Adventure_House
	{
		private static readonly APicture MenuPicture = new APicture(@"Adventure\HouseMenu.png");
		private static readonly APicture SleepPicture = new APicture(@"Adventure\HouseSleep.png");
		private static readonly string[] MenuItems = { "師匠と話す", "今日はもう休む", "おでかけする" };
		private int SelectedIndex;

		public void Run()
		{
			// 特別画面の画像も、画面と同じサイズのリソースを等倍で描画する。
			if (MenuPicture.W != 960 || MenuPicture.H != 540 || SleepPicture.W != 960 || SleepPicture.H != 540)
				throw new InvalidOperationException("自宅の全画面画像は960×540で用意してください。");

			AdventureScenario scenario = new AdventureScenario("House");
			AdventureEngine engine = new AdventureEngine(
				new Dictionary<string, APicture>
				{
					{ "house", Pictures.AdventureHouseRoom },
				},
				new Dictionary<string, APicture>
				{
					{ "milfistella", Pictures.AdventureMilfistella },
					{ "master", Pictures.AdventureCatMaster },
				});

			engine.Run(scenario);

			for (; ; )
			{
				int selectedIndex = this.ShowMenu();
				Common.画面の切り替わり_暗転();
				switch (selectedIndex)
				{
					case 0:
						engine.Run(scenario, "chat_" + SCommon.CRandom.GetInt(3));
						break;
					case 1:
						engine.Run(scenario, "rest");
						this.ShowSleep();
						GameStatus.I.HP = GameStatus.I.HPMax;
						Common.画面の切り替わり_暗転();
						Musics.Waltz_of_the_Familiar.Play();
						engine.Run(scenario, "wake");
						break;
					default:
						engine.Run(scenario, "out");
						// 会話の暗転後、そのままフィールドへ復帰する。
						return;
				}
			}
		}

		private int ShowMenu()
		{
			this.SelectedIndex = 0;
			bool inputReady = false;
			for (; ; )
			{
				bool decide = false;
				if (!inputReady)
					inputReady = InputReleased();
				else
				{
					if (Inputs.DIR_8.IsPound())
						this.SelectedIndex = (this.SelectedIndex + MenuItems.Length - 1) % MenuItems.Length;
					if (Inputs.DIR_2.IsPound())
						this.SelectedIndex = (this.SelectedIndex + 1) % MenuItems.Length;
					decide = Inputs.A.GetInput() == 1;
					if (Inputs.B.GetInput() == 1)
					{
						decide = this.SelectedIndex == MenuItems.Length - 1;
						this.SelectedIndex = MenuItems.Length - 1;
					}
				}

				DD.Draw(MenuPicture, new D2Point(480, 270));
				DD.SetAlpha(0.8);
				DD.SetBright(new I3Color(22, 18, 35).ToD3Color());
				DD.Draw(Pictures.WhiteBox, new D4Rect(592, 20, 344, 60));
				Print(620, 38, "HP : " + GameStatus.I.HP + " / " + GameStatus.I.HPMax, 24, new I3Color(248, 241, 231));
				DD.SetAlpha(0.8);
				DD.SetBright(new I3Color(22, 18, 35).ToD3Color());
				DD.Draw(Pictures.WhiteBox, new D4Rect(592, 140, 344, 298));
				Print(620, 170, "自宅", 28, new I3Color(247, 211, 146));
				for (int index = 0; index < MenuItems.Length; index++)
				{
					bool selected = index == this.SelectedIndex;
					Print(620, 238 + index * 54, (selected ? "[>] " : "[ ] ") + MenuItems[index], 24,
						selected ? new I3Color(247, 211, 146) : new I3Color(248, 241, 231));
				}
				DD.EachFrame();
				if (decide)
				{
					DD.FreezeGameUntil(InputReleased);
					return this.SelectedIndex;
				}
			}
		}

		private void ShowSleep()
		{
			Musics.Sanctuary_of_Soft_Light.Play();
			bool inputReady = false;
			for (int frame = 0; ; frame++)
			{
				// 1.5秒後に案内を表示する。それ以前の入力や押しっぱなしでは終了しない。
				bool promptVisible = 90 <= frame;
				bool finish = promptVisible && inputReady && Inputs.A.GetInput() == 1;
				if (promptVisible && Inputs.A.GetInput() == 0)
					inputReady = true;

				DD.Draw(SleepPicture, new D2Point(480, 270));
				if (promptVisible)
					Print(744, 502, "PRESS A BUTTON", 22, new I3Color(248, 241, 231));
				DD.EachFrame();
				if (finish)
					break;
			}
			DD.FreezeGameUntil(InputReleased);
		}

		private static bool InputReleased()
		{
			return Inputs.A.GetInput() == 0 && Inputs.B.GetInput() == 0 &&
				Inputs.DIR_8.GetInput() == 0 && Inputs.DIR_2.GetInput() == 0;
		}

		private static void Print(int x, int y, string text, int size, I3Color color)
		{
			DD.SetPrint(x, y, 0, "木漏れ日ゴシック", size);
			DD.SetPrintColor(color);
			DD.Print(text);
		}
	}
}
