using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DxLibDLL;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Enemies;
using HLTStudio.Games.Gameplays.Scenarios;
using HLTStudio.Games.Gameplays.Walls;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays
{
	public class GEMain
	{
		public static GEMain I = null;

		public static void Run()
		{
			I = new GEMain();
			try
			{
				I.Run2();
			}
			finally
			{
				I = null;
			}
		}

		private GEMain()
		{ }

		public ScenarioBase Scenario = new OrdinaryScenario(); // TODO
		public WallBase GroundDrawer = new OrdinaryWall(); // TODO
		public Background Background = new Background();
		public BattleField BattleField = new BattleField();
		public PlayerActor PlayerActor = new PlayerActor();
		public EnemyController EnemyController = new EnemyController();
		public WeaponController WeaponController = new WeaponController();

		private void Run2()
		{
			Musics.BattleField.Play();

			this.PlayerActor.X = BattleField.Screen.W * 0.1;
			this.PlayerActor.Y = BattleField.Screen.H * 0.5;

			for (; ; )
			{
				if (AKeyboard.GetInput(DX.KEY_INPUT_F11) == 1) // デバッグ用_処理落ち
				{
					DD.HeavyDelayForDebug ^= true;
				}

				this.Background.Draw();

				using (BattleField.Screen.Section())
				{
					this.ClearCollisions();
					this.Scenario.EachFrame();
					this.GroundDrawer.EachFrame();
					this.PlayerActor.EachFrame();
					this.EnemyController.EachFrame();
					this.WeaponController.EachFrame();
					this.DetectCollisions();
					this.DrawAllCrash();
				}

				this.BattleField.DrawToMainScreen();

				DD.EachFrame();

				if (this.PlayerActor.Crashed)
					this.PlayerCrashed();
			}
		}

		private void PlayerCrashed()
		{
			DD.TL.Add(DD.Keep(30, () =>
			{
				DD.SetPrint(0, 0, 0);
				DD.Print("MISS!");
			}
			));
		}

		private void ClearCollisions()
		{
			foreach (EnemyBase enemy in this.EnemyController.Iterate())
				enemy.Crash = ACrash.CreateNone(); // reset

			foreach (WeaponBase weapon in this.WeaponController.Iterate())
				weapon.Crash = ACrash.CreateNone(); // reset

			this.PlayerActor.Crash = ACrash.CreateNone(); // reset
		}

		private void DetectCollisions()
		{
			foreach (EnemyBase enemy in this.EnemyController.Iterate())
				enemy.Crashed = false; // reset

			foreach (WeaponBase weapon in this.WeaponController.Iterate())
				weapon.Crashed = false; // reset

			this.PlayerActor.Crashed = false; // reset

			foreach (EnemyBase enemy in this.EnemyController.Iterate())
			{
				foreach (WeaponBase weapon in this.WeaponController.Iterate())
				{
					if (ACrash.IsCrashed(enemy.Crash, weapon.Crash))
					{
						int damagePoint = Math.Min(enemy.HP, weapon.AttackPoint);

						if (1 <= damagePoint)
						{
							enemy.HP -= damagePoint;
							weapon.AttackPoint -= damagePoint;

							enemy.Crashed = true;
							weapon.Crashed = true;

							SoundEffects.EnemyDamaged.Play();
						}
					}
				}

				if (ACrash.IsCrashed(enemy.Crash, this.PlayerActor.Crash))
					this.PlayerActor.Crashed = true;
			}
		}

		private bool DrawAllCrashEnabled = false;

		private void DrawAllCrash()
		{
			if (AKeyboard.GetInput(DX.KEY_INPUT_F12) == 1)
				this.DrawAllCrashEnabled ^= true;

			if (!this.DrawAllCrashEnabled)
				return;

			// ====

			DD.DrawCurtain(-0.6);

			const double A = 0.6;

			foreach (EnemyBase enemy in this.EnemyController.Iterate())
				enemy.Crash.Draw(new D4Color(1.0, 1.0, 0.0, A), new D2Point(0.0, 0.0));

			foreach (WeaponBase weapon in this.WeaponController.Iterate())
				weapon.Crash.Draw(new D4Color(0.0, 1.0, 1.0, A), new D2Point(0.0, 0.0));

			this.PlayerActor.Crash.Draw(new D4Color(1.0, 0.0, 1.0, A), new D2Point(0.0, 0.0));
		}
	}
}
