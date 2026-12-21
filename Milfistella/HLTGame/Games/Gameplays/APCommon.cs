using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays
{
	public static class APCommon
	{
		/// <summary>
		/// フィールド上の座標(ドット単位)からマップ上の座標(テーブルのインデックス)を取得する。
		/// </summary>
		/// <param name="pt">フィールド上の座標(ドット単位)</param>
		/// <returns>マップ上の座標(テーブルのインデックス)</returns>
		public static I2Point ToTablePoint(D2Point pt)
		{
			return new I2Point(
				(int)Math.Floor(pt.X / APConsts.TILE_W),
				(int)Math.Floor(pt.Y / APConsts.TILE_H)
				);
		}

		/// <summary>
		/// マップ上の座標(テーブルのインデックス)からフィールド上の座標(ドット単位)を取得する。
		/// 戻り値はタイルの中心座標である。
		/// </summary>
		/// <param name="pt">マップ上の座標(テーブルのインデックス)</param>
		/// <returnsフィールド上の座標(ドット単位)</returns>
		public static D2Point ToFieldPoint(I2Point pt)
		{
			return new D2Point(
				(double)(pt.X * APConsts.TILE_W + APConsts.TILE_W / 2.0),
				(double)(pt.Y * APConsts.TILE_H + APConsts.TILE_H / 2.0)
				);
		}

		/// <summary>
		/// マップ上のＸ座標(ドット単位)からマップセルの中心Ｘ座標(ドット単位)を取得する。
		/// </summary>
		/// <param name="x">マップ上のＸ座標(ドット単位)</param>
		/// <returns>マップセルの中心Ｘ座標(ドット単位)</returns>
		public static double ToTileCenterX(double x)
		{
			return ToTileCenter(new D2Point(x, 0.0)).X;
		}

		/// <summary>
		/// マップ上のＹ座標(ドット単位)からマップセルの中心Ｙ座標(ドット単位)を取得する。
		/// </summary>
		/// <param name="y">マップ上のＹ座標(ドット単位)</param>
		/// <returns>マップセルの中心Ｙ座標(ドット単位)</returns>
		public static double ToTileCenterY(double y)
		{
			return ToTileCenter(new D2Point(0.0, y)).Y;
		}

		/// <summary>
		/// マップ上の座標(ドット単位)からマップセルの中心座標(ドット単位)を取得する。
		/// </summary>
		/// <param name="pt">マップ上の座標(ドット単位)</param>
		/// <returns>マップセルの中心座標(ドット単位)</returns>
		public static D2Point ToTileCenter(D2Point pt)
		{
			return ToFieldPoint(ToTablePoint(pt));
		}

		public static bool IsOut(D2Point pt, D4Rect rect, double margin = 0.0)
		{
			return !ACrash.IsCrashed_Circle_Rect(pt, margin, rect);
		}

		public static bool IsOutOfCamera(D2Point pt, double margin = 0.0)
		{
			return IsOut(pt, new I4Rect(APGame.I.Camera.X, APGame.I.Camera.Y, GameConfig.ScreenSize.W, GameConfig.ScreenSize.H).ToD4Rect(), margin);
		}

		public static bool 壁処理(ref double x, ref double y, D2Point crashPt)
		{
			D2Point pt = new D2Point(x, y);

			bool ret = 壁処理(ref pt, crashPt);

			x = pt.X;
			y = pt.Y;

			return ret;
		}

		/// <summary>
		/// 壁にめり込んだ物体を空間へ押し出す。
		/// </summary>
		/// <param name="pt">物体の位置</param>
		/// <param name="crashPt">当たり判定(物体の位置からの相対座標)</param>
		/// <returns>押し出したか</returns>
		public static bool 壁処理(ref D2Point pt, D2Point crashPt)
		{
			I2Point tilePt = APCommon.ToTablePoint(pt + crashPt);

			if (APGame.I.Field.GetTile(tilePt).IsWall())
			{
				if (Math.Abs(crashPt.X) < Math.Abs(crashPt.Y)) // ? Y方向に遠い -> Y位置を調整
				{
					if (crashPt.Y < 0.0) // ? 中心より上 -> 下へ動かす。
					{
						MoveNextTileIfWall(ref tilePt, 0, 1);
						pt.Y = (tilePt.Y + 1) * APConsts.TILE_H - crashPt.Y;
					}
					else // ? 中心より下 -> 上へ動かす。
					{
						MoveNextTileIfWall(ref tilePt, 0, -1);
						pt.Y = tilePt.Y * APConsts.TILE_H - crashPt.Y;
					}
				}
				else // ? X方向に遠い -> X位置を調整
				{
					if (crashPt.X < 0.0) // ? 中心より左 -> 右へ動かす。
					{
						MoveNextTileIfWall(ref tilePt, 1, 0);
						pt.X = (tilePt.X + 1) * APConsts.TILE_W - crashPt.X;
					}
					else // ? 中心より右 -> 左へ動かす。
					{
						MoveNextTileIfWall(ref tilePt, -1, 0);
						pt.X = tilePt.X * APConsts.TILE_W - crashPt.X;
					}
				}
				return true;
			}
			return false;
		}

		private static void MoveNextTileIfWall(ref I2Point tilePt, int x, int y)
		{
			I2Point nextTilePt = tilePt + new I2Point(x, y);

			if (APGame.I.Field.GetTile(nextTilePt).IsWall())
				tilePt = nextTilePt;
		}
	}
}
