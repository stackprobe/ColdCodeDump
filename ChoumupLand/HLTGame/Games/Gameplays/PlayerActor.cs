using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays
{
	public class PlayerActor
	{
		/// <summary>
		/// カメラ上の位置(X)
		/// </summary>
		public double X = 0.0;

		/// <summary>
		/// カメラ上の位置(Y)
		/// </summary>
		public double Y = 0.0;

		/// <summary>
		/// 当たり判定
		/// </summary>
		public ACrash Crash;

		/// <summary>
		/// 前回のフレームで敵・敵弾に当たったか
		/// </summary>
		public bool Crashed;

		/// <summary>
		/// 攻撃中か
		/// 1～：攻撃継続フレーム数
		/// 0：攻撃していない
		/// </summary>
		public int AttackingFrame = 0;

		/// <summary>
		/// 移動速度
		/// </summary>
		public double MOVE_SPEED = 6.0;

		/// <summary>
		/// 移動速度(低速)
		/// </summary>
		public double MOVE_SPEED_SLOW = 2.0;

		public void EachFrame()
		{
			double speed = MOVE_SPEED;

			if (Inputs.SLOW.GetInput() >= 1)
				speed = MOVE_SPEED_SLOW;

			if (Inputs.DIR_4.GetInput() >= 1)
			{
				this.X -= speed;
			}
			else if (Inputs.DIR_6.GetInput() >= 1)
			{
				this.X += speed;
			}
			if (Inputs.DIR_8.GetInput() >= 1)
			{
				this.Y -= speed;
			}
			else if (Inputs.DIR_2.GetInput() >= 1)
			{
				this.Y += speed;
			}

			this.X = SCommon.ToRange(this.X, 0.0, BattleField.Screen.W);
			this.Y = SCommon.ToRange(this.Y, 0.0, BattleField.Screen.H);

			if (Inputs.ATTACK.GetInput() >= 1)
			{
				this.AttackingFrame++;
				this.Attack();
			}
			else
			{
				this.AttackingFrame = 0;
			}

			DD.Draw(Pictures.Player_自機, new D2Point(this.X, this.Y - 7.0));

			this.Crash = ACrash.CreatePoint(new D2Point(this.X, this.Y));
		}

		private void Attack()
		{
			GEMain.I.WeaponController.Add(new OrdinaryWeapon());
		}
	}
}
