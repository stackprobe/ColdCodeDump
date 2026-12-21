using System;
using System.Collections.Generic;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays;

namespace HLTStudio.Games.Adventures
{
	/// <summary>
	/// ページ・コマンド・文字送り・選択肢を処理する汎用アドベンチャーエンジン。
	/// 画像名は呼び出し側の辞書で解決するため、家以外のシナリオでも使用できる。
	/// 背景は960x350、立ち絵は幅310以下・高さ340以下の原寸画像を使用する。
	/// </summary>
	public class AdventureEngine
	{
		private const int ENTRANCE_FADE_FRAMES = 40;
		private const int VIEW_HEIGHT = 350;
		// 本文の表示完了後、ページ送り・選択肢表示を受け付けるまでのフレーム数。
		private const int NEXT_PAGE_INPUT_INTERVAL = 10;
		// スキップ中の本文表示完了後、ページ送り・選択肢表示までのフレーム数。
		private const int SKIP_PAGE_INPUT_INTERVAL = 5;
		// メッセージウィンドウの話者名の表示位置（画面左上基準）。
		private const int SPEAKER_LEFT = 52;
		private const int SPEAKER_TOP = 368;
		// 本文1行目の表示位置と行間（Y座標の差分）。
		private const int MESSAGE_LEFT = 56;
		private const int MESSAGE_TOP = 405;
		private const int MESSAGE_STEP = 34;
		// 選択肢1つ目の表示位置と行間（Y座標の差分）。
		private const int CHOICE_LEFT = 56;
		private const int CHOICE_TOP = 405;
		private const int CHOICE_STEP = 34;
		// 会話ログ1行目の表示位置と行間（Y座標の差分）。
		private const int LOG_LEFT = 56;
		private const int LOG_TOP = 72;
		private const int LOG_STEP = 30;
		// 会話ログ右下のページ表示位置。
		private const int LOG_PAGE_LEFT = 760;
		private const int LOG_PAGE_TOP = 484;
		private readonly IDictionary<string, APicture> Backgrounds;
		private readonly IDictionary<string, APicture> Characters;
		private readonly Dictionary<string, APicture> VisibleCharacters = new Dictionary<string, APicture>();
		private APicture Background;
		private AdventurePage Page;
		private int VisibleLength;
		private int SelectedIndex;
		private bool ChoicesVisible;
		private readonly List<string> LogLines = new List<string>();

		public AdventureEngine(IDictionary<string, APicture> backgrounds, IDictionary<string, APicture> characters)
		{
			this.Backgrounds = backgrounds;
			this.Characters = characters;
		}

		public string Run(AdventureScenario scenario, string startLabel = null)
		{
			DD.Detach(); // イベント絵など巨大なリソースを読み込むので、念のためリソースを解放する。

			// 分岐先も含めて画像と曲名を先に検証する。
			this.ValidateResources(scenario);
			this.Background = null;
			this.VisibleCharacters.Clear();
			this.LogLines.Clear();
			int pageIndex = startLabel == null ? 0 : scenario.FindLabel(startLabel);
			bool inputReady = false;
			bool entering = true;
			string result = null;
			while (pageIndex < scenario.Pages.Count)
			{
				AdventurePage nextPage = scenario.Pages[pageIndex];
				// 本文のない終了ページは追加の決定入力なしで結果だけを返す。
				if (nextPage.End && nextPage.Text.Length == 0 && nextPage.Commands.Count == 0)
				{
					result = nextPage.Result;
					if (entering)
					{
						this.Page = nextPage;
						this.VisibleLength = 0;
						this.ChoicesVisible = false;
					}
					break;
				}
				this.Page = nextPage;
				this.VisibleLength = 0;
				this.SelectedIndex = 0;
				this.ChoicesVisible = this.Page.Text.Length == 0 && this.Page.Choices.Count != 0;
				foreach (AdventureCommand command in this.Page.Commands)
					this.Invoke(command);

				// 入場時は立ち絵だけをフェードインし、本文表示と入力受付を待つ。
				if (entering)
				{
					for (int entranceFrame = 0; entranceFrame < ENTRANCE_FADE_FRAMES; entranceFrame++)
					{
						this.Draw((entranceFrame + 1.0) / ENTRANCE_FADE_FRAMES, false);
						DD.EachFrame();
					}
					entering = false;
				}

				string text = this.Page.Text;
				int frame = 0;
				int completeFrames = 0;
				for (; ; frame++)
				{
					bool complete = text.Length <= this.VisibleLength;
					if (complete)
						completeFrames++;

					// 入場時の押しっぱなしや、前ページを送った入力の持ち越しを防ぐ。
					bool ready = inputReady && 0 < frame;
					if (!inputReady && this.InputReleased())
						inputReady = true;

					if (ready && Inputs.B.GetInput() == 1)
					{
						this.ShowLog();
						inputReady = false;
						this.Draw();
						DD.EachFrame();
						continue;
					}

					if (ready && this.ChoicesVisible)
					{
						if (Inputs.DIR_8.IsPound())
							this.SelectedIndex = (this.SelectedIndex + this.Page.Choices.Count - 1) % this.Page.Choices.Count;
						if (Inputs.DIR_2.IsPound())
							this.SelectedIndex = (this.SelectedIndex + 1) % this.Page.Choices.Count;
					}

					bool keyDecide = Inputs.A.GetInput() == 1;
					// Rホールドは本文の全文表示・ページ送りだけに使用し、選択肢は確定しない。
					bool skip = ready && 0 < Inputs.R.GetInput() && !this.ChoicesVisible;
					int nextPageInputInterval = skip ? SKIP_PAGE_INPUT_INTERVAL : NEXT_PAGE_INPUT_INTERVAL;
					if (ready && (keyDecide || skip))
					{
						if (!complete)
							this.VisibleLength = text.Length;
						else if (nextPageInputInterval <= completeFrames && this.Page.Choices.Count != 0 && !this.ChoicesVisible)
						{
							// 本文を読んでから決定、またはスキップした時点で選択肢を表示する。
							// 同じ入力で選択肢まで確定しないよう、ボタンを離すまで待つ。
							this.ChoicesVisible = true;
							inputReady = false;
							completeFrames = 0;
						}
						else if (nextPageInputInterval <= completeFrames)
						{
							this.AddLogPage(this.LogLines, text);
							if (this.Page.Choices.Count != 0)
							{
								this.LogLines.Add("選択：" + this.Page.Choices[this.SelectedIndex].Text);
								this.LogLines.Add("");
								pageIndex = scenario.FindLabel(this.Page.Choices[this.SelectedIndex].Target);
							}
							else if (this.Page.End)
							{
								result = this.Page.Result;
								pageIndex = scenario.Pages.Count;
							}
							else if (this.Page.Jump != null)
								pageIndex = scenario.FindLabel(this.Page.Jump);
							else
								pageIndex++;
							inputReady = false;
							break;
						}
					}
					if (frame % 2 == 0)
						this.VisibleLength = Math.Min(text.Length, this.VisibleLength + 1);
					this.Draw();
					DD.EachFrame();
				}
			}
			this.FadeOut();

			DD.Detach(); // イベント絵など巨大なリソースをなるべく解放しておきたい。

			// 次の画面は暗転状態からフェードインする。
			DD.SetCurtain(0.0, 10);
			return result;
		}

		public void FadeOut()
		{
			// 会話の最終画面を描画しながら暗転し、完了後にリソースを解放する。
			DD.SetCurtain(-1.0);
			foreach (AScene scene in AScene.Create(30))
			{
				this.Draw();
				DD.EachFrame();
			}
			DD.FreezeGameUntil(() => this.InputReleased());
		}

		private bool InputReleased()
		{
			return Inputs.A.GetInput() == 0 && Inputs.B.GetInput() == 0 && Inputs.DIR_8.GetInput() == 0 && Inputs.DIR_2.GetInput() == 0;
		}

		/// <summary>
		/// 実際に通ったページと選んだ選択肢のログ。表示途中の本文は読めた部分だけを加える。
		/// ログ表示中は通常の会話ループを止め、文字送りと選択状態を保持する。
		/// </summary>
		private void ShowLog()
		{
			const int ROW_COUNT = 14;
			List<string> lines = new List<string>(this.LogLines);
			this.AddLogPage(lines, this.Page.Text.Substring(0, Math.Min(this.VisibleLength, this.Page.Text.Length)));
			int lastTop = Math.Max(0, lines.Count - ROW_COUNT);
			int top = lastTop;
			bool inputReady = false;
			for (; ; )
			{
				if (!inputReady)
				{
					if (this.InputReleased())
						inputReady = true;
				}
				else
				{
					if (Inputs.A.GetInput() == 1)
						return;
					if (Inputs.DIR_8.IsPound())
						top = Math.Max(0, top - 1);
					if (Inputs.DIR_2.IsPound())
						top = Math.Min(lastTop, top + 1);
				}

				DD.Draw(Pictures.AdventureLogBackground, new D2Point(480, 270));
				Print(100, 24, "会話ログ", 26, new I3Color(247, 211, 146));
				for (int row = 0; row < ROW_COUNT && top + row < lines.Count; row++)
					Print(LOG_LEFT, LOG_TOP + row * LOG_STEP, lines[top + row], 22, new I3Color(248, 241, 231));
				if (lines.Count == 0)
					Print(LOG_LEFT, LOG_TOP, "まだ会話ログはありません。", 22, new I3Color(181, 171, 193));
				Print(LOG_PAGE_LEFT, LOG_PAGE_TOP, (lines.Count == 0 ? 0 : top + 1) + " / " + lines.Count, 16, new I3Color(181, 171, 193));
				DD.EachFrame();
			}
		}

		private void AddLogPage(List<string> lines, string text)
		{
			if (text.Length == 0)
				return;
			if (this.Page.Speaker.Length != 0)
				lines.Add("【" + this.Page.Speaker + "】");
			lines.AddRange(text.Split('\n'));
			lines.Add("");
		}

		private void ValidateResources(AdventureScenario scenario)
		{
			foreach (AdventurePage page in scenario.Pages)
				foreach (AdventureCommand command in page.Commands)
				{
					if (command.Kind == "bgm")
					{
						MusicCatalog.I.GetMusic(command.Music);
						continue;
					}
					if (command.Kind == "hide")
						continue;
					APicture picture;
					bool background = command.Kind == "background";
					if (!(background ? this.Backgrounds : this.Characters).TryGetValue(command.Image, out picture))
						throw new FormatException("画像が登録されていません: " + command.Image + " (ページ開始 " + page.LineNumber + "行)");
					if (background ? picture.W != 960 || picture.H != VIEW_HEIGHT : picture.W > 310 || picture.H > 340)
						throw new FormatException("アドベンチャー画像の原寸サイズが不正です: " + command.Image);
				}
		}

		private void Invoke(AdventureCommand command)
		{
			switch (command.Kind)
			{
				case "bgm": MusicCatalog.I.GetMusic(command.Music).Play(); break;
				case "background": this.Background = this.Backgrounds[command.Image]; break;
				case "show": this.VisibleCharacters[command.Slot] = this.Characters[command.Image]; break;
				case "hide": this.VisibleCharacters.Remove(command.Slot); break;
			}
		}

		private void Draw(double characterAlpha = 1.0, bool showMessage = true)
		{
			Box(0, 0, 960, VIEW_HEIGHT, new I3Color(22, 18, 35));
			if (this.Background != null)
				DD.Draw(this.Background, new D2Point(480, VIEW_HEIGHT / 2));
			// 重ね順は固定。画像はすべて等倍描画する。
			foreach (string slot in new[] { "left", "right", "center" })
			{
				APicture picture;
				if (this.VisibleCharacters.TryGetValue(slot, out picture))
				{
					DD.SetAlpha(characterAlpha);
					DD.Draw(picture, new D2Point(slot == "left" ? 235 : slot == "right" ? 725 : 480, VIEW_HEIGHT - picture.H / 2.0));
				}
			}
			DD.Draw(Pictures.AdventureMessageWindow, new D2Point(480, 445));
			if (!showMessage)
				return;
			if (this.Page.Speaker.Length != 0)
				Print(SPEAKER_LEFT, SPEAKER_TOP, "【" + this.Page.Speaker + "】", 22, new I3Color(247, 211, 146));
			bool choices = this.ChoicesVisible;
			if (choices)
			{
				// 決定操作後は、同じメッセージウィンドウ内に選択肢の一覧を表示する。
				for (int index = 0; index < this.Page.Choices.Count; index++)
				{
					bool selected = index == this.SelectedIndex;
					Print(CHOICE_LEFT, CHOICE_TOP + index * CHOICE_STEP,
						(selected ? "[>] " : "[ ] ") + this.Page.Choices[index].Text, 22,
						selected ? new I3Color(247, 211, 146) : new I3Color(248, 241, 231));
				}
			}
			else
			{
				string[] lines = this.Page.Text.Substring(0, Math.Min(this.VisibleLength, this.Page.Text.Length)).Split('\n');
				for (int row = 0; row < lines.Length; row++)
					for (int col = 0; col < lines[row].Length; col++)
						Print(MESSAGE_LEFT + col * 22, MESSAGE_TOP + row * MESSAGE_STEP, lines[row][col].ToString(), 22, new I3Color(248, 241, 231));

				if (this.Page.Text.Length <= this.VisibleLength && DD.ProcFrame % 60 < 40)
					Print(906, 483, "▼", 18, new I3Color(247, 211, 146));
			}
		}

		private static void Print(int x, int y, string text, int size, I3Color color)
		{
			DD.SetPrint(x, y, 0, "木漏れ日ゴシック", size);
			DD.SetPrintColor(color);
			DD.Print(text);
		}

		private static void Box(int x, int y, int w, int h, I3Color color)
		{
			DD.SetBright(color.ToD3Color());
			DD.Draw(Pictures.WhiteBox, new D4Rect(x, y, w, h));
		}
	}
}
