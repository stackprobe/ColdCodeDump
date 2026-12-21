using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.GameCommons;
using HLTStudio.GameCustoms;

namespace HLTStudio.Games.Gameplays
{
	public class MusicCatalog
	{
		private static MusicCatalog _i = null;

		public static MusicCatalog I
		{
			get
			{
				if (_i == null)
					_i = new MusicCatalog();

				return _i;
			}
		}

		private List<string> Names = new List<string>();
		private Dictionary<string, AMusic> Name2Music = SCommon.CreateDictionary<AMusic>();

		private MusicCatalog()
		{
			AddItems();
		}

		private void AddItems()
		{
			AddItem("EverlastingSnow", Musics.EverlastingSnow);
			AddItem("WanderersCity", Musics.WanderersCity);
			AddItem("SilentAvalon", Musics.SilentAvalon);
			AddItem("Waltz_of_the_Familiar", Musics.Waltz_of_the_Familiar);
		}

		private void AddItem(string name, AMusic music)
		{
			this.Names.Add(name);
			this.Name2Music.Add(name, music);
		}

		public IList<string> GetNames()
		{
			return this.Names;
		}

		public AMusic GetMusic(string name)
		{
			if (!this.Name2Music.ContainsKey(name))
				throw new Exception("Bad name: " + name);

			AMusic music = this.Name2Music[name];
			return music;
		}
	}
}
