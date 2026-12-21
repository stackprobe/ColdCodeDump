using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;

namespace HLTStudio.Tools
{
	public static class IntArrayTools
	{
		public static string Serialize(int[] arr)
		{
			return SCommon.Serializer.I.Join(arr
				.Select(value => value.ToString())
				.ToArray());
		}

		public static int[] Deserialize(string str)
		{
			return SCommon.Serializer.I.Split(str)
				.Select(token => int.Parse(token))
				.ToArray();
		}
	}
}
