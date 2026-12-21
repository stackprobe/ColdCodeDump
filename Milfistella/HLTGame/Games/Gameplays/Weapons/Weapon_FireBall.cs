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
	/// ファイアボール
	/// </summary>
	public class Weapon_FireBall : WeaponBase
	{
		private bool FacingLeft;
		private bool UwamukiFlag;
		private bool ShitamukiFlag;

		public Weapon_FireBall(double x, double y, bool facingLeft, bool uwamukiFlag, bool shitamukiFlag)
			: base(x, y, 2, false)
		{
			this.FacingLeft = facingLeft;
			this.UwamukiFlag = uwamukiFlag;
			this.ShitamukiFlag = shitamukiFlag;
		}

		protected override IEnumerable<bool> E_Draw()
		{
			const double R = 20.0;

			double xAdd;
			double yAdd;

			if (this.UwamukiFlag)
			{
				xAdd = 4.0;
				yAdd = -8.0;
			}
			else if (this.ShitamukiFlag)
			{
				xAdd = 4.0;
				yAdd = 8.0;
			}
			else
			{
				xAdd = 8.0;
				yAdd = 0.0;

			}

			// 薄い壁すり抜け防止
			{
				if (this.UwamukiFlag || this.ShitamukiFlag)
				{
					if (WeaponCommon.Is自弾とプレイヤーの間には壁がある(this, false))
						this.Y = APGame.I.Player.Y;
				}
				else
				{
					if (WeaponCommon.Is自弾とプレイヤーの間には壁がある(this, true))
						this.X = APGame.I.Player.X;
				}
			}

			int bouncedCount = 0;

			for (int frame = 0; ; frame++)
			{
				this.X += xAdd * (this.FacingLeft ? -1 : 1);
				this.Y += yAdd;

				yAdd += 0.8; // += 重力加速度

				yAdd = Math.Min(yAdd, 19.0); // 落下速度制限

				// 跳ね返り
				{
					bool bounced = false;

					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X - R, this.Y))).IsWall())
					{
						this.FacingLeft = false;
						bounced = true;
					}
					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X + R, this.Y))).IsWall())
					{
						this.FacingLeft = true;
						bounced = true;
					}
					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y - R))).IsWall() && yAdd < 0.0)
					{
						yAdd *= -0.98;
						bounced = true;
					}
					if (APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y + R))).IsWall() && 0.0 < yAdd)
					{
						yAdd *= -0.98;
						bounced = true;

						while (
							!APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y))).IsWall() &&
							APGame.I.Field.GetTile(APCommon.ToTablePoint(new D2Point(this.X, this.Y + R))).IsWall()
							)
							this.Y -= 1.0;
					}

					if (bounced)
					{
						bouncedCount++;

						if (20 <= bouncedCount) // ? 跳ね返り回数オーバー
						{
							DD.TL.Add(SCommon.Supplier(Effects.Explode(this.X, this.Y, 2.0)));
							break;
						}
					}
				}

				DD.SetSize(new D2Size(R * 2.0, R * 2.0));
				DD.SetBright(new I3Color(255, 128, 0).ToD3Color());
				DD.Draw(Pictures.WhiteCircle, new D2Point(this.X - APGame.I.Camera.X, this.Y - APGame.I.Camera.Y));

				this.Crash = ACrash.CreateCircle(new D2Point(this.X, this.Y), R);

				yield return !APCommon.IsOutOfCamera(new D2Point(this.X, this.Y)); // カメラから出たら消滅する。
			}
		}
	}
}
