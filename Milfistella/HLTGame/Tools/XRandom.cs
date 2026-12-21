using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;

namespace HLTStudio.Tools
{
	public class XRandom
	{
		private SCommon.XORShift Inner;

		public XRandom()
		{
			this.Inner = new SCommon.XORShift();
		}

		public XRandom(uint seed)
		{
			this.Inner = new SCommon.XORShift(seed);
		}

		private const ulong MIN_PRIME_OVER_32BIT = 4294967311L;

		public uint Next()
		{
			return (uint)((this.Inner.Next() % MIN_PRIME_OVER_32BIT) & 0xffff_ffffL);
		}

		public double GetRate()
		{
			return this.Next() / (double)uint.MaxValue;
		}
	}
}
