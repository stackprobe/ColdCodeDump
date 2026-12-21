using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Walls
{
	public abstract class Wall_OnePictureBase : WallBase
	{
		protected abstract APicture GetPicture();

		protected override IEnumerable<bool> E_Draw()
		{
			APicture wallPicture = this.GetPicture();

			double cameraRangeX = (double)(APGame.I.Field.W - GameConfig.ScreenSize.W);
			double cameraRangeY = (double)(APGame.I.Field.H - GameConfig.ScreenSize.H);
			double cameraWallRate = 0.5;

			Func<D2Point, D4Rect> cameraToDrawRect = camera =>
			{
				double x = GameConfig.ScreenSize.W / 2.0 - (camera.X - cameraRangeX / 2.0) * cameraWallRate;
				double y = GameConfig.ScreenSize.H / 2.0 - (camera.Y - cameraRangeY / 2.0) * cameraWallRate;

				return D4Rect.XYWH(x, y, wallPicture.W, wallPicture.H);
			};

			cameraWallRate = P_FindThreshold(0.0, 1.0, 0.0, value =>
			{
				cameraWallRate = value;
				D4Rect rect = cameraToDrawRect(new D2Point(0.0, 0.0));

				return -10.0 < rect.L || -10.0 < rect.T;
			});

			for (; ; )
			{
				DD.Draw(wallPicture, cameraToDrawRect(APGame.I.CameraForCalc));

				yield return true;
			}
		}

		private static double P_FindThreshold(double p1, double p2, double defRet, Func<double, bool> sensor)
		{
			bool v1 = sensor(p1);
			bool v2 = sensor(p2);

			if (v1 == v2)
				return defRet;

			double pm;

			for (int c = 0; ; c++)
			{
				pm = (p1 + p2) / 2.0;

				if (20 < c) // rough limit
					break;

				bool vm = sensor(pm);

				if (v1 == vm)
					p1 = pm;
				else
					p2 = pm;
			}
			return pm;
		}
	}
}
