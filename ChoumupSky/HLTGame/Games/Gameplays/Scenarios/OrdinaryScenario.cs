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
	public class OrdinaryScenario : ScenarioBase
	{
		protected override IEnumerable<int> E_EachFrame()
		{
			for (int frame = 0; ; frame++)
			{
				if (SCommon.CRandom.GetRate() < 0.01)
				{
					GEMain.I.EnemyController.Add(new OrdinaryEnemy());
				}

				if (SCommon.CRandom.GetRate() < 0.01)
				{
					GEMain.I.EnemyController.Add(new OrdinaryEnemy2());
				}

				if (SCommon.CRandom.GetRate() < 0.01)
				{
					GEMain.I.EnemyController.Add(new KEnemy_Ordinary(
						SCommon.CRandom.GetDoubleRange(10.0, BattleField.Screen.W - 20.0),
						-30.0
						));
				}

				if (frame % 300 == 120)
				{
					GEMain.I.EnemyController.Add(new FigureEightEnemy());
				}

				yield return 1;
			}
		}
	}
}
