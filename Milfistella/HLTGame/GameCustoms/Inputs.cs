using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using DxLibDLL;
using HLTStudio.Commons;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class Inputs
	{
		public static AInput DIR_8 = new AInput(3, new int[] { DX.KEY_INPUT_UP }, "上");
		public static AInput DIR_2 = new AInput(0, new int[] { DX.KEY_INPUT_DOWN }, "下");
		public static AInput DIR_4 = new AInput(1, new int[] { DX.KEY_INPUT_LEFT }, "左");
		public static AInput DIR_6 = new AInput(2, new int[] { DX.KEY_INPUT_RIGHT }, "右");
		public static AInput A = new AInput(4, new int[] { DX.KEY_INPUT_Z }, "A - ジャンプ・決定");
		public static AInput B = new AInput(7, new int[] { DX.KEY_INPUT_X }, "B - 攻撃・キャンセル");
		public static AInput C = new AInput(5, new int[] { DX.KEY_INPUT_C }, "C - 武器切り替え(+)");
		public static AInput D = new AInput(8, new int[] { DX.KEY_INPUT_V }, "D - 武器切り替え(-)");
		//public static AInput E = new AInput(6, new int[] { DX.KEY_INPUT_A }, "E");
		//public static AInput F = new AInput(9, new int[] { DX.KEY_INPUT_S }, "F");
		public static AInput L = new AInput(10, new int[] { DX.KEY_INPUT_D }, "L - スコープ調整");
		public static AInput R = new AInput(11, new int[] { DX.KEY_INPUT_F }, "R - 低速移動・会話スキップ");
		public static AInput START = new AInput(13, new int[] { DX.KEY_INPUT_SPACE }, "START - ポーズ");

		public static AInput DECIDE => A;
		public static AInput CANCEL => B;
	}
}
