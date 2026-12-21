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
		public static AInput ATTACK = new AInput(7, new int[] { DX.KEY_INPUT_Z }, "攻撃");
		public static AInput SLOW = new AInput(4, new int[] { DX.KEY_INPUT_LSHIFT }, "低速移動");

		public static AInput DECIDE => ATTACK;
		public static AInput CANCEL => SLOW;
	}
}
