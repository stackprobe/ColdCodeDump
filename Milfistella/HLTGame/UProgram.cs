using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using DxLibDLL;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games;
using HLTStudio.Games.Gameplays;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio
{
	public class UProgram
	{
		public void Run()
		{
			if (ProcMain.DEBUG)
			{
				Main3();
			}
			else
			{
				Main4();
			}
		}

		private void Main3()
		{
#if DEBUG
			// -- choose one --

			//Logo.Run();
			//TitleMenu.Run();
			//GameMaster.Run("Debug0303");
			GameMaster.Run("Debug0503");

			// --
#endif
		}

		private void Main4()
		{
			Logo.Run();
		}
	}
}
