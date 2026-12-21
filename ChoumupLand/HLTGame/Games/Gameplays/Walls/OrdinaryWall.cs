using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DxLibDLL;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Walls
{
	public class OrdinaryWall : WallBase
	{
		protected override IEnumerable<bool> E_EachFrame()
		{
			for (int frame = 0; ; frame++)
			{
				DD.SetBright(new D3Color(0, 0, 0));
				DD.Draw(Pictures.WhiteBox, new D4Rect(0, 0, BattleField.Screen.W, BattleField.Screen.H));

				using (_3DScreen.Section())
				{
					DX.ClearDrawScreen();

					/*
					DD.SetAlpha(0.9);
					DD.SetBright(new D3Color(0, 0, 0));
					DD.Draw(Pictures.WhiteBox, new D4Rect(0, 0, _3DScreen.W, _3DScreen.H));
					*/

					DrawBackground3D(frame);
				}

				// 縮小して本画面へ描画
				DX.DrawExtendGraph(
					0, 0, _3D_SCREEN_W, _3D_SCREEN_H,
					_3DScreen.GetHandle(),
					DX.FALSE
					);

				yield return true;
			}
		}

		private static int _3D_SCREEN_W => BattleField.Screen.W;
		private static int _3D_SCREEN_H => BattleField.Screen.H;

		private const int _3D_RESOLUTION_SCALE = 2;

		private static VScreen _3DScreen = new VScreen(
			_3D_SCREEN_W * _3D_RESOLUTION_SCALE,
			_3D_SCREEN_H * _3D_RESOLUTION_SCALE
			);

		public static void DrawBackground3D(int frame)
		{
			double scroll = frame * 6.0;

			double sx = scroll;
			double sz = scroll * 0.35; // 右へ進みつつ、少し奥へ進む

			DX.SetUseZBuffer3D(DX.TRUE);
			DX.SetWriteZBuffer3D(DX.TRUE);

			DX.SetCameraNearFar(10.0f, 6000.0f);

			// カメラ：右やや奥を見ている
			DX.SetCameraPositionAndTarget_UpVecY(
				DX.VGet((float)sx, 180.0f, (float)sz - 650.0f),
				DX.VGet((float)sx + 700.0f, -700.0f, (float)sz + 180.0f)
				);

			DB3D_DrawFloorGrid(sx, sz);
			//DB3D_DrawSideLightLines(sx, sz);
		}

		private static void DB3D_DrawFloorGrid(double sx, double sz)
		{
			const int GRID = 120;
			const int RANGE = 24;

			uint gridColor = DX.GetColor(40, 90, 120);
			uint axisColor = DX.GetColor(80, 180, 220);

			int baseX = (int)(sx / GRID);
			int baseZ = (int)(sz / GRID);

			float y = -80.0f;

			for (int i = -RANGE; i <= RANGE; i++)
			{
				float x = (baseX + i) * GRID;
				DX.DrawLine3D(
					DX.VGet(x, y, (baseZ - RANGE) * GRID),
					DX.VGet(x, y, (baseZ + RANGE) * GRID),
					gridColor
					);
			}

			for (int i = -RANGE; i <= RANGE; i++)
			{
				float z = (baseZ + i) * GRID;
				DX.DrawLine3D(
					DX.VGet((baseX - RANGE) * GRID, y, z),
					DX.VGet((baseX + RANGE) * GRID, y, z),
					gridColor
					);
			}

			/*
			// 進行方向を強調する線
			DX.DrawLine3D(
				DX.VGet((float)sx - 800, y + 2, (float)sz),
				DX.VGet((float)sx + 1800, y + 2, (float)sz + 900),
				axisColor
				);
			*/
		}

		/*
		private static void DB3D_DrawSideLightLines(double sx, double sz)
		{
			uint color = DX.GetColor(80, 180, 255);

			for (int i = -6; i <= 6; i++)
			{
				float z = (float)sz + i * 220.0f;
				float y = 40.0f + System.Math.Abs(i) * 18.0f;

				DX.DrawLine3D(
					DX.VGet((float)sx - 500.0f, y, z - 500.0f),
					DX.VGet((float)sx + 1700.0f, y, z + 300.0f),
					color
				);
			}
		}
		*/
	}
}
