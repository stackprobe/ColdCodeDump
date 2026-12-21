using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HLTStudio.Games.Gameplays.Enemies.Bullets
{
	public abstract class BulletBase : EnemyBase
	{
		protected BulletBase(double x, double y)
			: base(x, y, 0)
		{ }
	}
}
