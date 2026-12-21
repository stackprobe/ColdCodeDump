using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.Commons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Enemies.Ordinaries
{
	public class Enemy_ノコノコ : EnemyBase
	{
		private bool 端から落ちない;
		private bool FacingLeft;
		private double Rot;

		public Enemy_ノコノコ(double x, double y, bool 端から落ちない, bool facingLeft)
			: base(x, y, 10, 1, false)
		{
			this.端から落ちない = 端から落ちない;
			this.FacingLeft = facingLeft;
			this.Rot = SCommon.CRandom.GetRate() * Math.PI * 2.0;
		}

		public override int GetGemValue()
		{
			return 300;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			const double CHARA_R = 32.0;

			double ySpeed = 0.0;

			for (; ; )
			{
				if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X - CHARA_R, this.Y))).IsWall()) // ? 左側面接触
					this.FacingLeft = false;

				if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X + CHARA_R, this.Y))).IsWall()) // ? 右側面接触
					this.FacingLeft = true;

				if (this.端から落ちない)
				{
					const double 判定_X = 10.0;
					const double 判定_Y = CHARA_R + 1.0;

					if (!APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X - 判定_X, this.Y + 判定_Y))).IsWall()) // ? 左下足場無し -> 引き返す。
						this.FacingLeft = false;

					if (!APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X + 判定_X, this.Y + 判定_Y))).IsWall()) // ? 右下足場なし -> 引き返す。
						this.FacingLeft = true;
				}

				const double SPEED_X = 1.0;
				const double GRAVITY = 0.5;
				const double SPEED_Y_MAX = 10.0;

				this.X += SPEED_X * (this.FacingLeft ? -1 : 1);
				this.Y += ySpeed;

				ySpeed += GRAVITY;
				ySpeed = Math.Min(ySpeed, SPEED_Y_MAX);

				if (APCommon.壁処理(ref this.X, ref this.Y, new D2Point(0.0, CHARA_R)))
					ySpeed = 0.0;

				this.Rot += 0.05 * (this.FacingLeft ? -1 : 1);

				DD.SetRotate(this.Rot);
				DD.Draw(this.端から落ちない ? Pictures.Enemy_ノコノコ赤 : Pictures.Enemy_ノコノコ青, new D2Point(this.X, this.Y) - APGame.I.Camera.ToD2Point());

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), CHARA_R);

				yield return true;
			}
		}
	}
}
