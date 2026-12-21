using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio.Games.Gameplays.Enemies.Items
{
	public abstract class ItemBase : EnemyBase
	{
		protected ItemBase(double x, double y)
			: base(x, y, 0, 0, false)
		{ }
	}
}
