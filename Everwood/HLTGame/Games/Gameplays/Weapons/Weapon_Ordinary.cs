using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays.Weapons
{
	public class Weapon_Ordinary : WeaponBase
	{
		private int Direction; // この自弾の進行方向(8方向_テンキー方式)

		public Weapon_Ordinary(double x, double y, int direction)
			: base(x, y, 3, false)
		{
			this.Direction = direction;
		}

		private const double BULLET_R = 20.0;

		protected override IEnumerable<bool> E_Draw()
		{
			D2Point speed = APCommon.GetDirectionSpeed(this.Direction, 20.0);

			for (int frame = 0; ; frame++)
			{
				this.X += speed.X;
				this.Y += speed.Y;

				if (APCommon.IsOutOfCamera(new D2Point(this.X, this.Y))) // カメラの外に出たら(画面から見えなくなったら)消滅する。
					break;

				if (APGame.I.BattleField.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y))).IsWall()) // 壁に当たったら自滅する。
				{
					this.Kill();
					break;
				}

				DD.SetAlpha(0.5);
				DD.SetBright(new D3Color(0.0, 1.0, 0.5));
				DD.Draw(Pictures.WhiteCircle, D4Rect.XYWH(
					this.X - APGame.I.Camera.X,
					this.Y - APGame.I.Camera.Y,
					BULLET_R * 2,
					BULLET_R * 2
					));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), BULLET_R);

				yield return true;
			}
		}
	}
}
