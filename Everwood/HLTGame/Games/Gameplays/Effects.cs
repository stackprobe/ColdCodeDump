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
	public static class Effects
	{
		public static IEnumerable<bool> Explode(double x, double y, double scale)
		{
			foreach (AScene scene in AScene.Create(15))
			{
				DD.SetAlpha(0.45);
				DD.SetBright(new D3Color(1.0, 0.75, 0.5));
				DD.SetZoom(scale * scene.Rate);
				DD.Draw(Pictures.WhiteCircle, new D2Point(x - APGame.I.Camera.X, y - APGame.I.Camera.Y));

				yield return true;
			}
		}
	}
}
