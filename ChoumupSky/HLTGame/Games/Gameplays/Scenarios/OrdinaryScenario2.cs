using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HLTStudio.Commons;
using HLTStudio.Games.Gameplays.Enemies;
using HLTStudio.Games.Gameplays.Enemies.KEnemies;

namespace HLTStudio.Games.Gameplays.Scenarios
{
	public class OrdinaryScenario2 : ScenarioBase
	{
		protected override IEnumerable<int> E_EachFrame()
		{
			GEMain.I.EnemyController.Add(new KEnemy_Ordinary(BattleField.Screen.W * 0.25, -30.0));
			GEMain.I.EnemyController.Add(new KEnemy_Ordinary(BattleField.Screen.W * 0.50, -30.0));
			GEMain.I.EnemyController.Add(new KEnemy_Ordinary(BattleField.Screen.W * 0.75, -30.0));

			yield return 90;

			GEMain.I.EnemyController.Add(new OrdinaryEnemy());
			GEMain.I.EnemyController.Add(new OrdinaryEnemy());

			yield return 30;

			GEMain.I.EnemyController.Add(new OrdinaryEnemy2());

			yield return 600;
		}
	}
}
