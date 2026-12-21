using System;
using System.Collections.Generic;
using System.Linq;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.FrontEnds;
using HLTStudio.Games.Gameplays.Supplies;

namespace HLTStudio.Games.Adventures
{
	public class Adventure_MagicShop
	{
		public sealed class Product
		{
			public readonly string SupplyId;
			public readonly long Price;

			public Product(string supplyId, long price)
			{
				if (price <= 0)
					throw new ArgumentOutOfRangeException(nameof(price));

				this.SupplyId = supplyId;
				this.Price = price;
			}

			public SupplyBase Supply => SupplyCatalog.I.GetSupply(this.SupplyId);

			public int GetOwnedCount(GameStatus status)
			{
				return status.OwnedSupplies.SingleOrDefault(v => v.SupplyId == this.SupplyId)?.Count ?? 0;
			}

			public int GetMaxQuantity(GameStatus status)
			{
				return (int)Math.Min(status.MagicGem / this.Price, int.MaxValue - this.GetOwnedCount(status));
			}

			public bool TryPurchase(GameStatus status, int quantity)
			{
				if (quantity <= 0 || this.GetMaxQuantity(status) < quantity)
					return false;

				status.AddSupply(this.SupplyId, quantity);
				status.MagicGem -= this.Price * quantity;
				return true;
			}
		}

		public sealed class Shop
		{
			public readonly string Name;
			public readonly string ScenarioName;
			public readonly APicture Exterior;
			public readonly APicture Room;
			public readonly APicture Menu;
			public readonly IDictionary<string, APicture> Characters;
			public readonly AMusic Music;
			public readonly string[] ChatLabels;
			public readonly Product[] Products;

			public Shop(string name, string scenarioName, APicture exterior, APicture room, APicture menu,
				IDictionary<string, APicture> characters, AMusic music, string[] chatLabels, Product[] products)
			{
				this.Name = name;
				this.ScenarioName = scenarioName;
				this.Exterior = exterior;
				this.Room = room;
				this.Menu = menu;
				this.Characters = characters;
				this.Music = music;
				this.ChatLabels = chatLabels;
				this.Products = products;
			}
		}

		private static readonly APicture OldTownExterior = new APicture(@"Adventure\MagicShop_OldTownExterior.png");
		private static readonly APicture OldTownRoom = new APicture(@"Adventure\MagicShop_OldTownRoom.png");
		private static readonly APicture OldTownMenu = new APicture(@"Adventure\MagicShop_OldTownMenu.png");
		private static readonly APicture OldTownKeeper = new APicture(@"Adventure\MagicShop_OldTownKeeper.png");
		private static readonly AMusic OldTownMusic = new AMusic(@"Adventure\BGM\MagicShop_OldTown.wav");
		public static readonly Shop OldTown = new Shop(
			"星灯りの魔法具屋", "MagicShop_OldTown", OldTownExterior, OldTownRoom, OldTownMenu,
			new Dictionary<string, APicture>
			{
				{ "milfistella", Pictures.AdventureMilfistella },
				{ "keeper", OldTownKeeper },
			},
			OldTownMusic, new[] { "chat_bottles", "chat_sign", "chat_lamp" },
			new[] { new Product(Supply_HealingPotion.ID, 100) });

		private const int VISIBLE_PRODUCTS = 6;
		private static readonly I3Color TextColor = new I3Color(248, 241, 231);
		private static readonly I3Color SelectedColor = new I3Color(247, 211, 146);
		private readonly Shop Store;

		public Adventure_MagicShop(Shop store)
		{
			this.Store = store;
		}

		public void Run()
		{
			if (this.Store.Menu.W != 960 || this.Store.Menu.H != 540)
				throw new InvalidOperationException("魔法具屋のメニュー画像は960×540で用意してください。");

			AdventureScenario scenario = new AdventureScenario(this.Store.ScenarioName);
			AdventureEngine engine = new AdventureEngine(
				new Dictionary<string, APicture> { { "shop", this.Store.Room } }, this.Store.Characters);

			this.Store.Music.Play();
			engine.Run(scenario);

			string[] menu = this.Store.ChatLabels.Length == 0
				? new[] { "買う", "店を出る" }
				: new[] { "買う", "店主と話す", "店を出る" };

			for (; ; )
			{
				int selected = this.Choose(this.Store.Name, menu);
				if (selected == 0)
				{
					this.ShowProducts();
					continue;
				}

				Common.画面の切り替わり_暗転();
				if (selected == menu.Length - 1)
				{
					engine.Run(scenario, "out");
					return;
				}

				engine.Run(scenario, this.Store.ChatLabels[SCommon.CRandom.GetInt(this.Store.ChatLabels.Length)]);
			}
		}

		private void ShowProducts()
		{
			GameStatus status = GameStatus.I;
			Product[] products = this.Store.Products;
			int selected = 0;
			for (; ; )
			{
				string[] options = products.Select(product =>
					$"{product.Supply.Name}\n{product.Price} Gem  /  所持 {product.GetOwnedCount(status)}")
					.Concat(new[] { "戻る" }).ToArray();
				selected = this.Choose("商品を選ぶ", options, selected);
				if (selected == products.Length)
					return;

				Product productToBuy = products[selected];
				int maxQuantity = productToBuy.GetMaxQuantity(status);
				if (maxQuantity == 0)
				{
					this.ShowMessage(status.MagicGem < productToBuy.Price
						? "Gemが足りません。" : "これ以上持てません。");
					continue;
				}

				int quantity = this.ChooseQuantity(productToBuy, maxQuantity);
				if (quantity == 0)
					continue;

				if (productToBuy.TryPurchase(status, quantity))
				{
					SoundEffects.Buy.Play();
					this.ShowMessage($"{productToBuy.Supply.Name}を {quantity} 個購入しました。");
				}
				else
					this.ShowMessage("購入できませんでした。");
			}
		}

		private int Choose(string title, string[] options, int selected = 0)
		{
			int first = Math.Max(0, selected - VISIBLE_PRODUCTS + 1);
			for (; ; )
			{
				if (Inputs.DIR_8.IsPound())
					selected = (selected + options.Length - 1) % options.Length;
				if (Inputs.DIR_2.IsPound())
					selected = (selected + 1) % options.Length;

				bool decide = Inputs.A.GetInput() == 1;
				if (Inputs.B.GetInput() == 1)
				{
					decide = selected == options.Length - 1;
					selected = options.Length - 1;
				}

				first = Math.Min(Math.Max(first, selected - VISIBLE_PRODUCTS + 1), selected);
				this.DrawPanel(title);
				for (int index = first; index < options.Length && index < first + VISIBLE_PRODUCTS; index++)
				{
					int top = 158 + (index - first) * 46;
					string[] lines = options[index].Split('\n');
					Print(552, top, (index == selected ? "[>] " : "[ ] ") + lines[0],
						21, index == selected ? SelectedColor : TextColor);
					if (lines.Length == 2)
						Print(594, top + 23, lines[1], 16, TextColor);
				}
				if (options.Length > VISIBLE_PRODUCTS)
					Print(552, 450, $"{selected + 1} / {options.Length}", 18, TextColor);

				DD.EachFrame();
				if (decide)
				{
					DD.FreezeGameUntil(InputReleased);
					return selected;
				}
			}
		}

		private int ChooseQuantity(Product product, int maxQuantity)
		{
			int quantity = 1;
			for (; ; )
			{
				int step = 0;
				if (Inputs.DIR_4.IsPound()) step--;
				if (Inputs.DIR_6.IsPound()) step++;
				if (Inputs.DIR_8.IsPound()) step += 10;
				if (Inputs.DIR_2.IsPound()) step -= 10;
				quantity = (int)Math.Min(maxQuantity, Math.Max(1L, (long)quantity + step));

				bool cancel = Inputs.B.GetInput() == 1;
				bool confirm = Inputs.A.GetInput() == 1;

				this.DrawPanel("購入個数を選ぶ");
				DD.Draw(product.Supply.Icon, new D2Point(576, 183));
				Print(612, 171, product.Supply.Name, 24, TextColor);
				Print(552, 226, $"単価 {product.Price} Gem", 21, TextColor);
				Print(552, 266, $"個数  < {quantity} >", 23, SelectedColor);
				Print(552, 297, $"最大 {maxQuantity} 個", 18, TextColor);
				Print(552, 337, $"合計 {product.Price * quantity} Gem", 23, SelectedColor);
				Print(552, 386, "左右 ±1 ／ 上下 ±10", 19, TextColor);
				Print(552, 426, "A 購入する    B 戻る", 19, TextColor);

				DD.EachFrame();
				if (cancel || confirm)
				{
					DD.FreezeGameUntil(InputReleased);
					return cancel ? 0 : quantity;
				}
			}
		}

		private void ShowMessage(string message)
		{
			for (; ; )
			{
				bool close = Inputs.A.GetInput() == 1 || Inputs.B.GetInput() == 1;
				this.DrawPanel(this.Store.Name);
				Print(552, 168, message, 20, TextColor);
				Print(552, 222, "[>] 商品一覧へ戻る", 21, SelectedColor);
				DD.EachFrame();
				if (close)
				{
					DD.FreezeGameUntil(InputReleased);
					return;
				}
			}
		}

		private void DrawPanel(string title)
		{
			DD.Draw(this.Store.Menu, new D2Point(480, 270));
			DD.SetAlpha(0.86);
			DD.SetBright(new I3Color(22, 18, 35).ToD3Color());
			DD.Draw(Pictures.WhiteBox, new D4Rect(528, 22, 410, 52));
			Print(552, 37, $"Gem : {GameStatus.I.MagicGem}", 23, TextColor);
			DD.SetAlpha(0.86);
			DD.SetBright(new I3Color(22, 18, 35).ToD3Color());
			DD.Draw(Pictures.WhiteBox, new D4Rect(528, 95, 410, 397));
			Print(552, 111, title, 27, SelectedColor);
		}

		private static bool InputReleased()
		{
			return Inputs.A.GetInput() == 0 && Inputs.B.GetInput() == 0 &&
				Inputs.DIR_8.GetInput() == 0 && Inputs.DIR_2.GetInput() == 0 &&
				Inputs.DIR_4.GetInput() == 0 && Inputs.DIR_6.GetInput() == 0;
		}

		private static void Print(int x, int y, string text, int size, I3Color color)
		{
			DD.SetPrint(x, y, 0, "木漏れ日ゴシック", size);
			DD.SetPrintColor(color);
			DD.Print(text);
		}
	}
}
