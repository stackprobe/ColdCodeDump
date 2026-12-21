using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;
using HLTStudio.Games.Gameplays.Weapons;

namespace HLTStudio.Games.Gameplays.Enemies
{
	/// <summary>
	/// 敵
	/// </summary>
	public abstract class EnemyBase
	{
		// memo:
		// プレイヤーに撃破されない(自弾に当たらない)敵を作る場合 HP == 0 にすること。
		// -- アイテム・敵弾など
		// プレイヤーに当たらない敵を作る場合 E_Draw において Crash を設定しないこと。
		// -- アイテム・イベントなど
		// -- プレイヤーによるアイテムの取得(プレイヤーとアイテムの当たり判定)はアイテム側が自力で行うこと。

		// フィールド上の座標
		// -- 描画する際はカメラ位置を引くこと。
		//
		public double X;
		public double Y;

		/// <summary>
		/// 体力
		/// 0 == 無敵
		/// 1～ == 残り体力
		/// ※この敵キャラクタが死亡した場合は DeadFlag == true , HP == 1 にする。
		/// </summary>
		public int HP;

		/// <summary>
		/// 攻撃力
		/// 0 == 当たり判定を設置しない奴
		/// 1～ == 攻撃力
		/// </summary>
		public int AttackPoint;

		/// <summary>
		/// 自機に当たると消滅する。
		/// -- 敵弾を想定する。
		/// </summary>
		public bool 自機に当たると消滅する;

		// 実装ヒント：
		// 敵
		// -- HP：1～, 当たり判定を設置する, 描画する
		// 敵弾
		// -- HP：0, 当たり判定を設置する, 描画する
		// アイテム
		// -- HP：0, 当たり判定を設置しない, 描画する
		// イベント
		// -- HP：0, 当たり判定を設置しない, 描画しない

		protected EnemyBase(double x, double y, int hp, int attackPoint, bool 自機に当たると消滅する)
		{
			this.X = x;
			this.Y = y;
			this.HP = hp;
			this.AttackPoint = attackPoint;
			this.自機に当たると消滅する = 自機に当たると消滅する;
		}

		/// <summary>
		/// この敵を消滅させるか
		/// 撃破された場合などこの敵を消滅させたい場合 true をセットすること。
		/// これにより「フレームの最後に」敵リストから除去される。
		/// </summary>
		public bool DeadFlag = false;

		/// <summary>
		/// 現在のフレームにおける当たり判定を保持する。
		/// -- 描画(E_Draw)によって設置される。
		/// </summary>
		public ACrash Crash = ACrash.CreateNone();

		/// <summary>
		/// プレイヤーの描画より先に呼び出される。
		/// プレイヤーより向こう側に表示しなければならない場合にのみ使用すること。
		/// </summary>
		public virtual void DrawBehindPlayer()
		{ }

		/// <summary>
		/// 撃破時に得られるGemの数。0ならGemを落とさない。
		/// </summary>
		public virtual int GetGemValue()
		{
			return 0;
		}

		private Func<bool> _draw = null;

		public void Draw()
		{
			if (_draw == null)
				_draw = SCommon.Supplier(this.E_Draw());

			if (!_draw())
				this.DeadFlag = true;
		}

		/// <summary>
		/// 現在のフレームにおける描画を行う。
		/// するべきこと：
		/// -- 行動・移動
		/// -- 描画
		/// -- 当たり判定を設定する。-- プレイヤーに当たらないなら設定しない。
		/// -- 必要に応じて敵を追加する。== Game.I.Enemies.Add(shot);
		/// -- 必要に応じて敵(自分自身)を削除する。== this.DeadFlag = true; または this.Kill(); または yield return false;
		/// ---- 敵(自分以外)を削除するには anotherEnemy.DeadFlag = true; または anotherEnemy.Kill();
		/// </summary>
		/// <returns>タスク：この敵は生存しているか</returns>
		protected abstract IEnumerable<bool> E_Draw();

		/// <summary>
		/// 被弾した。
		/// 体力の減少などは呼び出し側でやっている。
		/// -- 自弾の攻撃力は既に引かれていることに注意！
		/// </summary>
		/// <param name="shot">この敵が被弾したプレイヤーの弾</param>
		/// <param name="damagePoint">削られた体力</param>
		public void Damaged(WeaponBase shot, int damagePoint)
		{
			this.P_Damaged(shot, damagePoint);
		}

		/// <summary>
		/// この敵の固有の被弾イベント
		/// </summary>
		/// <param name="shot">この敵が被弾したプレイヤーの弾</param>
		/// <param name="damagePoint">削られた体力</param>
		protected virtual void P_Damaged(WeaponBase shot, int damagePoint)
		{
			EnemyCommon.Damaged(this, shot, damagePoint);
		}

		/// <summary>
		/// この敵を消滅させる。
		/// Killed 複数回実行回避のため DeadFlag をチェックして Killed を実行する。
		/// 注意：HP を減らして -1 になったとき Kill を呼んでも(DeadFlag == true になるため) Killed は実行されない！
		/// -- HP == -1 になる可能性がある場合は HP = 1; を忘れずに！
		/// </summary>
		/// <param name="destroyed">プレイヤー等(の攻撃行動)によって撃破されたか</param>
		public void Kill(bool destroyed)
		{
			if (!this.DeadFlag)
			{
				this.DeadFlag = true;
				this.Killed(destroyed);
			}
		}

		/// <summary>
		/// 撃破されて消滅した。
		/// フィールドから離れすぎて消された場合・シナリオ的に消された場合などでは呼び出されない。
		/// </summary>
		/// <param name="destroyed">プレイヤー等(の攻撃行動)によって撃破されたか</param>
		private void Killed(bool destroyed)
		{
			this.P_Killed(destroyed);
		}

		/// <summary>
		/// この敵の固有の消滅イベント
		/// </summary>
		/// <param name="destroyed">プレイヤー等(の攻撃行動)によって撃破されたか</param>
		protected virtual void P_Killed(bool destroyed)
		{
			EnemyCommon.Killed(this, destroyed);
		}
	}
}
