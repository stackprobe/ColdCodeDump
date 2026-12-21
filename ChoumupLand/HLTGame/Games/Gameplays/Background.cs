using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays
{
	public class Background
	{
		public void Draw()
		{
			DD.SetBright(new D3Color(0, 0, 0.5));
			DD.Draw(Pictures.WhiteBox, new D4Rect(0.0, 0.0, GameConfig.ScreenSize.W, GameConfig.ScreenSize.H));
		}
	}
}
