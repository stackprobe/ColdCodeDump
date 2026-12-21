using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;

namespace HLTStudio.Games.Adventures
{
	/// <summary>
	/// 試作品の /話者・本文・!コマンドによるページ形式を使うシナリオ。
	/// シナリオは Storage/Scenarios の CP932 テキストから読み込む。
	/// </summary>
	public class AdventureScenario
	{
		public const int LINE_LENGTH = 40;
		public const int LINE_COUNT = 3;
		public readonly List<AdventurePage> Pages = new List<AdventurePage>();
		private readonly Dictionary<string, int> Labels = new Dictionary<string, int>();
		private readonly string Name;

		public AdventureScenario(string name)
			: this(name, Encoding.GetEncoding(932, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)
				.GetString(DD.GetStorageFileData(@"Scenarios\" + CheckName(name) + ".txt").Data.Value))
		{ }

		// ファイル読み込みを伴わない入口。シナリオの検証にも使用できる。
		public AdventureScenario(string name, string text)
		{
			this.Name = CheckName(name);
			AdventurePage page = null;
			string[] lines = text.Replace("\r\n", "\n").Split('\n');
			for (int index = 0; index < lines.Length; index++)
			{
				string line = lines[index].Trim();
				if (line.Length == 0 || line.StartsWith(";"))
					continue;

				if (line.StartsWith("/"))
				{
					page = new AdventurePage { Speaker = line.Substring(1), LineNumber = index + 1 };
					this.Pages.Add(page);
					if (page.Speaker.Length > LINE_LENGTH)
						throw this.Error(index + 1, "話者名が長すぎます。");
				}
				else if (page == null)
					throw this.Error(index + 1, "先頭のページは /話者名 で開始してください。");
				else if (line.StartsWith("!"))
					this.AddCommand(page, line.Substring(1), index + 1);
				else
				{
					while (0 < line.Length)
					{
						int length = Math.Min(LINE_LENGTH, line.Length);
						page.Lines.Add(line.Substring(0, length));
						line = line.Substring(length);
					}
					if (LINE_COUNT < page.Lines.Count)
						throw this.Error(index + 1, "本文が3行を超えます。/話者名 で次のページに分けてください。");
				}
			}
			if (this.Pages.Count == 0)
				throw this.Error(1, "ページがありません。");

			foreach (AdventurePage item in this.Pages)
			{
				if (item.Choices.Count == 1)
					throw this.Error(item.LineNumber, "選択肢は2～4個必要です。");
				if ((item.End ? 1 : 0) + (item.Jump == null ? 0 : 1) + (item.Choices.Count == 0 ? 0 : 1) > 1)
					throw this.Error(item.LineNumber, "choice、goto、end は同じページで併用できません。");
				foreach (string target in item.Choices.Select(v => v.Target).Concat(item.Jump == null ? new string[0] : new[] { item.Jump }))
					if (!this.Labels.ContainsKey(target))
						throw this.Error(item.LineNumber, "分岐先がありません: " + target);
			}
		}

		private static string CheckName(string name)
		{
			if (string.IsNullOrEmpty(name) || name.Any(c => !char.IsLetterOrDigit(c) && c != '_' && c != '-'))
				throw new ArgumentException("シナリオ名には文字、数字、_、- のみ指定できます。", "name");
			return name;
		}

		private void AddCommand(AdventurePage page, string line, int lineNumber)
		{
			string[] tokens = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (tokens.Length == 0)
				throw this.Error(lineNumber, "コマンドが空です。");
			switch (tokens[0])
			{
				case "bgm":
					if (tokens.Length == 2)
					{
						page.Commands.Add(new AdventureCommand { Kind = tokens[0], Music = tokens[1] });
						return;
					}
					break;
				case "background":
					if (tokens.Length == 2)
					{
						page.Commands.Add(new AdventureCommand { Kind = tokens[0], Image = tokens[1] });
						return;
					}
					break;
				case "show":
				case "hide":
					if (tokens.Length == (tokens[0] == "show" ? 3 : 2) &&
						new[] { "left", "center", "right" }.Contains(tokens[1]))
					{
						page.Commands.Add(new AdventureCommand { Kind = tokens[0], Slot = tokens[1], Image = tokens.Length == 3 ? tokens[2] : null });
						return;
					}
					break;
				case "label":
					if (tokens.Length == 2 && !this.Labels.ContainsKey(tokens[1]))
					{
						this.Labels.Add(tokens[1], this.Pages.Count - 1);
						return;
					}
					break;
				case "goto":
					if (tokens.Length == 2 && page.Jump == null)
					{
						page.Jump = tokens[1];
						return;
					}
					break;
				case "end":
					if ((tokens.Length == 1 || tokens.Length == 2) && !page.End)
					{
						page.End = true;
						page.Result = tokens.Length == 2 ? tokens[1] : null;
						return;
					}
					break;
				case "choice":
					// !choice ラベル|表示文（表示文の空白はそのまま保持する）
					string[] choice = line.Substring(tokens[0].Length).Trim().Split('|');
					if (choice.Length == 2 && choice.All(v => !string.IsNullOrWhiteSpace(v)) && page.Choices.Count < 4 && choice[1].Trim().Length <= 32)
					{
						page.Choices.Add(new AdventureChoice { Target = choice[0].Trim(), Text = choice[1].Trim() });
						return;
					}
					break;
			}
			throw this.Error(lineNumber, "不正なコマンドまたは引数です: !" + line);
		}

		public int FindLabel(string label)
		{
			return this.Labels[label];
		}

		private Exception Error(int line, string message)
		{
			return new FormatException(this.Name + ".txt (" + line + "行): " + message);
		}
	}

	public class AdventurePage
	{
		public string Speaker;
		public int LineNumber;
		public readonly List<string> Lines = new List<string>();
		public readonly List<AdventureCommand> Commands = new List<AdventureCommand>();
		public readonly List<AdventureChoice> Choices = new List<AdventureChoice>();
		public string Jump;
		public bool End;
		public string Result;
		public string Text => string.Join("\n", this.Lines);
	}

	public class AdventureCommand
	{
		public string Kind;
		public string Slot;
		public string Image;
		public string Music;
	}

	public class AdventureChoice
	{
		public string Text;
		public string Target;
	}
}
