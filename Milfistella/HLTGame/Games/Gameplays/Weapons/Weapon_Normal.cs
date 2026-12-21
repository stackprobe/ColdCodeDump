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
	/// <summary>
	/// 通常弾
	/// </summary>
	public class Weapon_Normal : WeaponBase
	{
		private bool FacingLeft;
		private bool UwamukiFlag;
		private bool ShitamukiFlag;

		public Weapon_Normal(double x, double y, bool facingLeft, bool uwamukiFlag, bool shitamukiFlag)
			: base(x, y, 1, false)
		{
			this.FacingLeft = facingLeft;
			this.UwamukiFlag = uwamukiFlag;
			this.ShitamukiFlag = shitamukiFlag;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			if (this.UwamukiFlag)
			{
				this.Y -= 20.0;
			}
			else if (this.ShitamukiFlag)
			{
				this.X += 5.0 * (this.FacingLeft ? -1 : 1);
				this.Y += 20.0;
			}
			else
			{
				this.X += 30.0 * (this.FacingLeft ? -1 : 1);

				// 薄い壁すり抜け防止
				{
					if (WeaponCommon.Is自弾とプレイヤーの間には壁がある(this, true))
						this.X = APGame.I.Player.X;
				}
			}

			for (; ; )
			{
				const double SPEED = 20.0;
				const double CRASH_R = 10.0;

				if (this.UwamukiFlag)
				{
					this.Y -= SPEED;
				}
				else if (this.ShitamukiFlag)
				{
					this.Y += SPEED;
				}
				else
				{
					this.X += SPEED * (this.FacingLeft ? -1 : 1);
				}

				if (APCommon.IsOutOfCamera(new D2Point(this.X, this.Y))) // カメラから出たら消滅する。
					break;

				if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y))).IsWall()) // 壁に当たったら自滅する。
				{
					this.Kill();
					break;
				}

				DD.SetBright(new D3Color(0.0, 1.0, 0.5));
				DD.Draw(Pictures.WhiteCircle, D4Rect.XYWH(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y, 20.0, 20.0));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), CRASH_R);

				yield return true;
			}
		}
	}
}
