using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies.Inventories
{
	public abstract class InventoryBase : EnemyBase
	{
		protected InventoryBase(double x, double y)
			: base(x, y, 0, 0, false)
		{ }

		/// <summary>
		/// 名称を返す。
		/// </summary>
		/// <returns>名称</returns>
		protected abstract string GetTitle();

		/// <summary>
		/// 画像を返す。
		/// </summary>
		/// <returns>画像</returns>
		protected abstract APicture GetPicture();

		/// <summary>
		/// 取得したイベント
		/// </summary>
		protected abstract void Obtained();

		/// <summary>
		/// 既に取得しているか判定する。
		/// </summary>
		/// <returns>既に取得しているか</returns>
		protected abstract bool HasObtained();

		protected override IEnumerable<bool> E_Draw()
		{
			if (this.HasObtained()) // ? このアイテムは取得済み -> 即消滅
				yield break;

			Func<bool> f_backgroundEffect = SCommon.Supplier(this.E_BackgroundEffect());

			for (; ; )
			{
				if (DD.GetDistance(new D2Point(APGame.I.Player.X, APGame.I.Player.Y), new D2Point(this.X, this.Y)) < 30.0) // 当たり判定
				{
					SoundEffects.InventoryObtained.Play();
					AMusic.FadeOut(1); // 音楽即停止
					DD.TL.Clear(); // エフェクト全消去

					using (DD.FreeScreen.Section())
					{
						DD.Draw(DD.LastMainScreen.GetPicture(), new D2Point(GameConfig.ScreenSize.W / 2.0, GameConfig.ScreenSize.H / 2.0));
					}
					foreach (AScene scene in AScene.Create(240))
					{
						DD.Draw(DD.FreeScreen.GetPicture(), new D2Point(GameConfig.ScreenSize.W / 2.0, GameConfig.ScreenSize.H / 2.0));

						DD.SetPrint(GameConfig.ScreenSize.W / 2, 60, 0, "木漏れ日ゴシック", 120, DD.Alignment_e.CENTER);
						DD.SetPrintBorder(new I3Color(0, 0, 0), 3);
						DD.Print(this.GetTitle());

						DD.SetPrint(GameConfig.ScreenSize.W, 180, 0, "木漏れ日ゴシック", 40, DD.Alignment_e.RIGHT);
						DD.SetPrintColor(new I3Color(255, 222, 0));
						DD.SetPrintBorder(new I3Color(0, 0, 0), 3);
						DD.Print("を手に入れた！");

						DD.EachFrame();
					}
					DD.Draw(DD.FreeScreen.GetPicture(), new D2Point(GameConfig.ScreenSize.W / 2.0, GameConfig.ScreenSize.H / 2.0)); // チラつき防止
					MusicCatalog.I.GetMusic(APGame.I.Field.MusicProperty).Play(); // 音楽再開

					this.Obtained(); // アイテムを取得したことによる内部状態の変更
					break;
				}

				f_backgroundEffect();

				DD.Draw(this.GetPicture(), new D2Point(this.X, this.Y) - APGame.I.Camera.ToD2Point());

				yield return true;
			}
		}

		private IEnumerable<bool> E_BackgroundEffect()
		{
			for (; ; )
			{
				DD.SetZoom(Math.Sin(DD.ProcFrame / 30.0) * 0.05 + 0.7);
				DD.Draw(Pictures.InventoryEffect, new D2Point(this.X, this.Y) - APGame.I.Camera.ToD2Point());

				yield return true;
			}
		}
	}
}
