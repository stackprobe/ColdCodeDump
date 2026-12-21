using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class Musics
	{
		public static AMusic Dummy = new AMusic(@"General\Muon10s.mp3");

		public static AMusic CrazyHalloweenNight = new AMusic(@"フリー素材\ユーフルカ\Crazy-Halloween-Night_loop\Crazy-Halloween-Night_loop.m4a", 184074, 4141574);
		public static AMusic EverlastingSnow = new AMusic(@"フリー素材\ユーフルカ\Everlasting-Snow_loop\Everlasting-Snow_loop.m4a", 551345, 4961249);
		public static AMusic WanderersCity = new AMusic(@"フリー素材\ユーフルカ\Wanderers-City_loop\Wanderers-City_loop.m4a", 359706, 4498204);
		public static AMusic SilentAvalon = new AMusic(@"フリー素材\ユーフルカ\Silent-Avalon_loop\Silent-Avalon_loop.m4a", 875922, 7883346);

		public static AMusic Waltz_of_the_Familiar = new AMusic(@"Adventure\BGM\Waltz_of_the_Familiar.mp3");
		public static AMusic Sanctuary_of_Soft_Light = new AMusic(@"Adventure\BGM\Sanctuary_of_Soft_Light.mp3");
	}
}
