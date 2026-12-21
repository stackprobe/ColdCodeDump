using HLTStudio.GameCommons;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays.Supplies
{
	public abstract class SupplyBase
	{
		// セーブデータで使用する固定ID。表示名を変更しても変更しない。
		public abstract string Id { get; }
		public abstract string Name { get; }
		// 表示サイズに合わせたリソースを原寸で描画する。
		public abstract APicture Icon { get; }
		public abstract string UsedMessage { get; }
		public abstract string GetUnusedMessage(GameStatus status);

		/// <summary>
		/// 効果を適用できた場合だけ true を返す。個数の消費は GameStatus が行う。
		/// </summary>
		public abstract bool TryUse(GameStatus status);

		// メニューから結果に応じて一度だけ呼ぶ。状態の変更は TryUse にまとめる。
		public abstract void OnUsed();
		public abstract void OnUnused();
	}
}
