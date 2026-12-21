using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;
using HLTStudio.Games.FrontEnds;

namespace HLTStudio.Games.Gameplays
{
	/// <summary>
	/// プレイヤーに関する情報と機能
	/// </summary>
	public class Milfistella
	{
		public double X = 300.0;
		public double Y = 300.0;
		public double YSpeed;
		public bool FacingLeft;
		public ACrash Crash;
		public int MoveFrame;
		public bool MoveSlow; // ? 低速移動
		public bool JumpLock; // ? ジャンプ・ロック -- ジャンプしたらボタンを離すまでロックする。
		public int JumpFrame;
		public int JumpCount;
		public int AirborneFrame; // 0 == 接地状態, 1～ == 滞空状態
		public int ShagamiFrame; // 0 == 無効, 1～ == しゃがみ中
		public int UwamukiFrame; // 0 == 無効, 1～ == 上向き中
		public int ShitamukiFrame; // 0 == 無効, 1～ == 下向き中
		public int AttackFrame; // 0 == 無効, 1～ == 攻撃中
		public int DamageFrame; // 0 == 無効, 1～ == ダメージ中
		public int InvincibleFrame; // 0 == 無効, 1～ == 無敵時間中

		public bool FacingTop
		{
			get { return 1 <= this.UwamukiFrame; }
		}

		public int 上昇_Frame;
		public int 下降_Frame;
		public int StandFrame = SCommon.IMAX / 2; // 0 == 無効, 1～ == しゃがんでいない(立っている・跳んでいる)

		/// <summary>
		/// プレイヤー描画の代替タスクリスト
		/// </summary>
		public List<Func<bool>> Draw_TL = new List<Func<bool>>();

		private int GlanceBehindFrame = 0;
		private int GlanceBehindFrameStart = 0;
		private int GlanceBehindFrameFreeze = 0;

		private const int GLANCE_BEHIND_FRAME_FREEZE_START = 120;

		private static readonly int[] MoveAnimationFrames = new int[] { 0, 1, 2, 1 };

		/// <summary>
		/// プレイヤーの移動と描画
		/// </summary>
		public void Draw()
		{
			if (DD.ExecuteTasks(this.Draw_TL))
				return;

			APicture picture = this.GlanceBehindFrame == 0 ?
				Pictures.PlayerStands[0, (DD.ProcFrame / 20) % 2] :
				Pictures.PlayerStands[1, this.GlanceBehindFrame < 20 || this.GlanceBehindFrameStart - this.GlanceBehindFrame < 20 ? 0 : 1];
			double xZoom = this.FacingLeft ? -1 : 1;
			bool drawFrontFlag = false; // 敵より前面に描画するか
			bool hantoumeiFlag = false;
			bool idlingFlag = false;

			// 立ち >

			if (1 <= this.AirborneFrame)
			{
				bool 下向きに攻撃中か =
					1 <= this.AttackFrame &&
					1 <= this.ShitamukiFrame;

				picture = Pictures.PlayerJump[!下向きに攻撃中か && 10 < this.AirborneFrame && 0.0 < this.YSpeed ? 1 : 0];
			}
			else if (1 <= this.ShagamiFrame)
			{
				picture = Pictures.PlayerShagami;
			}
			else if (1 <= this.MoveFrame)
			{
				if (this.MoveSlow)
				{
					picture = Pictures.PlayerWalk[MoveAnimationFrames[(DD.ProcFrame / 10) % 4]];
				}
				else
				{
					picture = Pictures.PlayerDash[MoveAnimationFrames[(DD.ProcFrame / 5) % 4]];
				}
			}
			else
			{
				idlingFlag = true;
			}

			if (idlingFlag)
			{
				if (this.GlanceBehindFrameFreeze == 0 && SCommon.CRandom.GetRate() < 0.002) // キョロキョロするか
				{
					int frameStart = SCommon.CRandom.GetRange(60, 120);

					this.GlanceBehindFrame = frameStart;
					this.GlanceBehindFrameStart = frameStart;
					this.GlanceBehindFrameFreeze = frameStart + GLANCE_BEHIND_FRAME_FREEZE_START;
				}

				DD.Countdown(ref this.GlanceBehindFrame);
				DD.Countdown(ref this.GlanceBehindFrameFreeze);
			}
			else
			{
				this.GlanceBehindFrame = 0;
				this.GlanceBehindFrameFreeze = GLANCE_BEHIND_FRAME_FREEZE_START;
			}

			// < 立ち

			// 攻撃中 >

			if (1 <= this.AttackFrame && this.UwamukiFrame == 0 && this.ShitamukiFrame == 0)
			{
				picture = Pictures.PlayerAttack;

				if (1 <= this.AirborneFrame)
				{
					picture = Pictures.PlayerAttackJump;
				}
				else if (1 <= this.ShagamiFrame)
				{
					picture = Pictures.PlayerAttackShagami;
				}
				else if (1 <= this.MoveFrame)
				{
					if (this.MoveSlow)
					{
						picture = Pictures.PlayerAttackWalk[MoveAnimationFrames[(DD.ProcFrame / 10) % 4]];
					}
					else
					{
						picture = Pictures.PlayerAttackDash[MoveAnimationFrames[(DD.ProcFrame / 5) % 4]];
					}
				}
			}

			// < 攻撃中

			if (1 <= this.DamageFrame) // 被弾モーション
			{
				picture = Pictures.PlayerDamage[0];
				xZoom *= -1;
			}
			if (1 <= this.DamageFrame || 1 <= this.InvincibleFrame)
			{
				drawFrontFlag = true;
			}
			if (1 <= this.InvincibleFrame)
			{
				hantoumeiFlag = true;
			}

			Action routine = () =>
			{
				DD.SetAlpha(hantoumeiFlag ? 0.5 : 1.0);
				DD.SetZoom(xZoom, 1.0);
				DD.Draw(
					picture,
					new D2Point(
						this.X - APGame.I.Camera.X,
						this.Y - APGame.I.Camera.Y - 18
						)
					);
			};

			if (drawFrontFlag)
			{
				DD.TL.Add(DD.Once(routine));
			}
			else
			{
				routine();
			}
		}

		public void Shoot()
		{
			const double Y_ADD_SHAGAMI = 8.0;
			const double Y_ADD_STAND = -8.0;

			bool shagami = 1 <= APGame.I.Player.ShagamiFrame;
			bool uwamuki = 1 <= APGame.I.Player.UwamukiFrame;
			bool shitamuki = 1 <= APGame.I.Player.ShitamukiFrame;

			switch (GameStatus.I.CurrentWeapon)
			{
				case WeaponCatalog.Shot_e.NORMAL:
					if (this.AttackFrame % 6 == 1)
					{
						double x = this.X;
						double y = this.Y;

						if (uwamuki)
						{
							y -= 20.0;
						}
						else if (shitamuki)
						{
							y += 20.0;
						}
						else
						{
							x += 0.0 * (this.FacingLeft ? -1 : 1);

							if (shagami)
								y += Y_ADD_SHAGAMI;
							else
								y += Y_ADD_STAND;
						}
						APGame.I.Shots.Add(new Weapon_Normal(x, y, this.FacingLeft, uwamuki, shitamuki));

						SoundEffects.PlayerShot.Play();
					}
					break;

				case WeaponCatalog.Shot_e.RAPID:
					if (this.AttackFrame % 3 == 1)
					{
						double x = this.X;
						double y = this.Y;

						if (uwamuki)
						{
							y -= 20.0;
						}
						else if (shitamuki)
						{
							y += 20.0;
						}
						else
						{
							x += 0.0 * (this.FacingLeft ? -1 : 1);

							if (shagami)
								y += Y_ADD_SHAGAMI;
							else
								y += Y_ADD_STAND;
						}
						APGame.I.Shots.Add(new Weapon_Rapid(x, y, this.FacingLeft, uwamuki, shitamuki));

						SoundEffects.PlayerShot.Play();
					}
					break;

				case WeaponCatalog.Shot_e.FIRE_BALL:
					if (this.AttackFrame % 12 == 1)
					{
						double x = this.X;
						double y = this.Y;

						if (uwamuki)
						{
							y -= 65.0;
						}
						else if (shitamuki)
						{
							y += 50.0;
						}
						else
						{
							x += 50.0 * (this.FacingLeft ? -1 : 1);

							if (shagami)
								y += Y_ADD_SHAGAMI;
							else
								y += Y_ADD_STAND;
						}
						APGame.I.Shots.Add(new Weapon_FireBall(x, y, this.FacingLeft, uwamuki, shitamuki));
					}
					break;

				case WeaponCatalog.Shot_e.LASER:
					if (1 <= this.AttackFrame)
					{
						double x = this.X;
						double y = this.Y;

						if (uwamuki)
						{
							if (this.MoveFrame == 0)
								x -= 4.0 * (this.FacingLeft ? -1 : 1);

							y -= 50.0;
						}
						else if (shitamuki)
						{
							y += 50.0;
						}
						else
						{
							x += 38.0 * (this.FacingLeft ? -1 : 1);

							if (shagami)
								y += Y_ADD_SHAGAMI;
							else
								y += Y_ADD_STAND;
						}
						APGame.I.Shots.Add(new Weapon_Laser(x, y, this.FacingLeft, uwamuki, shitamuki));
					}
					break;

				case WeaponCatalog.Shot_e.WAVE_BEAM:
					if (this.AttackFrame % 12 == 1)
					{
						double x = this.X;
						double y = this.Y;

						if (uwamuki)
						{
							y -= 50.0;
						}
						else if (shitamuki)
						{
							y += 50.0;
						}
						else
						{
							x += 38.0 * (this.FacingLeft ? -1 : 1);

							if (shagami)
								y += Y_ADD_SHAGAMI;
							else
								y += Y_ADD_STAND;
						}
						APGame.I.Shots.Add(new Weapon_WaveBeam(x, y, this.FacingLeft, uwamuki, shitamuki));
					}
					break;

				default:
					throw null; // never
			}
		}
	}
}
