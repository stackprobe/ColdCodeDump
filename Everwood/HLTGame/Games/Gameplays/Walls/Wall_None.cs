using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Walls
{
	public class Wall_None : WallBase
	{
		protected override IEnumerable<bool> E_Draw()
		{
			for (; ; )
			{
				yield return true;
			}
		}
	}
}
