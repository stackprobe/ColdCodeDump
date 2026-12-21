using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HLTStudio.Commons;
using HLTStudio.Drawings;
using HLTStudio.GameCommons;

namespace HLTStudio.GameCustoms
{
	public static class GameSetting
	{
		public static I2Size UserScreenSize;
		public static bool FullScreen = false;
		public static bool MouseCursorShow = true;
		public static double MusicVolume;
		public static double SEVolume;

		public const int SAVE_DATA_SLOT_NUM = 10;

		public class SaveDataSlot
		{
			public SimpleDateTime SavedDateTime = SimpleDateTime.FromTimeStamp(19700101000000);
			public string Description = "";
			public string SerializedString = ""; // "" == データ無し
			public byte[] ThumbnailPng = SCommon.EMPTY_BYTES;
		}

		public static SaveDataSlot[] SaveDataSlots = SCommon.Generate(SAVE_DATA_SLOT_NUM, () => new SaveDataSlot()).ToArray();

		public static void Initialize()
		{
			UserScreenSize = GameConfig.ScreenSize;
			MusicVolume = GameConfig.DefaultMusicVolume;
			SEVolume = GameConfig.DefaultSEVolume;
		}

		#region Serialize / Deserialize

		public static byte[] Serialize()
		{
			List<object> dest = new List<object>();

			// ---- 保存データここから ----

			dest.Add(UserScreenSize.W);
			dest.Add(UserScreenSize.H);
			dest.Add(FullScreen);
			dest.Add(MouseCursorShow);
			dest.Add(DD.RateToPPB(MusicVolume));
			dest.Add(DD.RateToPPB(SEVolume));

			foreach (AInput input in DD.GetAllInput(true))
				dest.Add(input.Serialize());

			foreach (SaveDataSlot slot in SaveDataSlots)
			{
				dest.Add(slot.SavedDateTime.ToTimeStamp());
				dest.Add(slot.Description);
				dest.Add(slot.SerializedString);
				dest.Add(SCommon.Base64.I.Encode(slot.ThumbnailPng));
			}

			// ---- 保存データここまで ----

			return SCommon.Serializer.I.BinJoin(dest.Select(v => v.ToString()).ToArray());
		}

		public static void Deserialize(byte[] serializedBytes)
		{
			string[] src = SCommon.Serializer.I.Split(serializedBytes);
			int c = 0;

			// ---- 保存データここから ----

			UserScreenSize.W = SCommon.ToRange(int.Parse(src[c++]), 1, SCommon.IMAX);
			UserScreenSize.H = SCommon.ToRange(int.Parse(src[c++]), 1, SCommon.IMAX);
			FullScreen = bool.Parse(src[c++]);
			MouseCursorShow = bool.Parse(src[c++]);
			MusicVolume = DD.PPBToRate(int.Parse(src[c++]));
			SEVolume = DD.PPBToRate(int.Parse(src[c++]));

			foreach (AInput input in DD.GetAllInput(true))
				input.Deserialize(src[c++]);

			for (int index = 0; index < SAVE_DATA_SLOT_NUM; index++)
			{
				SaveDataSlot slot = SaveDataSlots[index];

				slot.SavedDateTime = SimpleDateTime.FromTimeStamp(long.Parse(src[c++]));
				slot.Description = src[c++];
				slot.SerializedString = src[c++];
				slot.ThumbnailPng = SCommon.Base64.I.Decode(src[c++]);
			}

			// ---- 保存データここまで ----

			src = null;
			c = default;
		}

		#endregion
	}
}
