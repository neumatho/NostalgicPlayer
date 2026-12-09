/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.C;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidPlayFp
{
	/// <summary>
	/// This interface is used to get values from SidTune objects.
	///
	/// You must read (i.e. activate) sub-song specific information
	/// via:
	///	        const SidTuneInfo* tuneInfo = SidTune.getInfo();
	///	        const SidTuneInfo* tuneInfo = SidTune.getInfo(songNumber);
	/// </summary>
	public abstract class SidTuneInfo
	{
		/// <summary>
		/// Different clock types
		/// </summary>
		public enum clock_t
		{
			/// <summary></summary>
			CLOCK_UNKNOWN,
			/// <summary></summary>
			CLOCK_PAL,
			/// <summary></summary>
			CLOCK_NTSC,
			/// <summary></summary>
			CLOCK_ANY
		}

		/// <summary>
		/// Different SID models
		/// </summary>
		public enum model_t
		{
			/// <summary></summary>
			SIDMODEL_UNKNOWN,
			/// <summary></summary>
			SIDMODEL_6581,
			/// <summary></summary>
			SIDMODEL_8580,
			/// <summary></summary>
			SIDMODEL_ANY
		}

		/// <summary>
		/// Compatibility modes
		/// </summary>
		public enum compatibility_t
		{
			/// <summary>
			/// File is C64 compatible
			/// </summary>
			COMPATIBILITY_C64,

			/// <summary>
			/// File is PSID specific
			/// </summary>
			COMPATIBILITY_PSID,

			/// <summary>
			/// File is Real C64 only
			/// </summary>
			COMPATIBILITY_R64,

			/// <summary>
			/// File requires C64 Basic
			/// </summary>
			COMPATIBILITY_BASIC
		}

		/// <summary>
		/// 
		/// </summary>
		public enum pan_t
		{
			/// <summary>
			/// Output to both left and right channel
			/// </summary>
			PAN_CENTER,

			/// <summary>
			/// Output to the left channel
			/// </summary>
			PAN_LEFT,

			/// <summary>
			/// Output to the right channel
			/// </summary>
			PAN_RIGHT
		}

		/// <summary>
		/// 
		/// </summary>
		public enum panlayout_t
		{
			/// <summary>
			/// One SID centered, else alternate left and right
			/// </summary>
			PANLAYOUT_STANDARD,

			/// <summary>
			/// One SID centered, else alternate left, center and right
			/// </summary>
			PANLAYOUT_LCR,

			/// <summary>
			/// Centered SIDs first, the rest alternates left and right
			/// </summary>
			PANLAYOUT_CENTERFIRST,

			/// <summary>
			/// All SIDs centered
			/// </summary>
			PANLAYOUT_CENTERED
		}

		/// <summary>
		/// 
		/// </summary>
		public enum panmode_t
		{
			/// <summary>
			/// Use the layout unchanged
			/// </summary>
			PANMODE_DIRECT,

			/// <summary>
			/// Mirror the layout from left to right
			/// </summary>
			PANMODE_REVERSE,

			/// <summary>
			/// Group consecutive assignments
			/// </summary>
			PANMODE_GROUP,

			/// <summary>
			/// Distribute the SIDs across the panning positions
			/// </summary>
			PANMODE_SPREAD
		}

		/// <summary>
		/// Vertical-Blanking-Interrupt
		/// </summary>
		public const int SPEED_VBI = 0;

		/// <summary>
		/// CIA 1 Timer A
		/// </summary>
		public const int SPEED_CIA_1A = 60;

		/********************************************************************/
		/// <summary>
		/// Load address
		/// </summary>
		/********************************************************************/
		public uint_least16_t LoadAddr()
		{
			return GetLoadAddr();
		}



		/********************************************************************/
		/// <summary>
		/// Init address
		/// </summary>
		/********************************************************************/
		public uint_least16_t InitAddr()
		{
			return GetInitAddr();
		}



		/********************************************************************/
		/// <summary>
		/// Play address
		/// </summary>
		/********************************************************************/
		public uint_least16_t PlayAddr()
		{
			return GetPlayAddr();
		}



		/********************************************************************/
		/// <summary>
		/// The number of songs
		/// </summary>
		/********************************************************************/
		public uint Songs()
		{
			return GetSongs();
		}



		/********************************************************************/
		/// <summary>
		/// The default starting song
		/// </summary>
		/********************************************************************/
		public uint StartSong()
		{
			return GetStartSong();
		}



		/********************************************************************/
		/// <summary>
		/// The tune that has been initialized
		/// </summary>
		/********************************************************************/
		public uint CurrentSong()
		{
			return GetCurrentSong();
		}



		/********************************************************************/
		/// <summary>
		/// The SID chip base address(es) used by the sid tune
		/// - 0xD400 for the 1st SID
		/// - 0 if the nth SID is not required
		/// </summary>
		/********************************************************************/
		public uint_least16_t SidChipBase(uint i)
		{
			return GetSidChipBase(i);
		}



		/********************************************************************/
		/// <summary>
		/// The number of SID chips required by the tune
		/// </summary>
		/********************************************************************/
		public int SidChips()
		{
			return GetSidChips();
		}



		/********************************************************************/
		/// <summary>
		/// Intended speed
		/// </summary>
		/********************************************************************/
		public int SongSpeed()
		{
			return GetSongSpeed();
		}



		/********************************************************************/
		/// <summary>
		/// First available page for relocation
		/// </summary>
		/********************************************************************/
		public uint_least8_t RelocStartPage()
		{
			return GetRelocStartPage();
		}



		/********************************************************************/
		/// <summary>
		/// Number of pages available for relocation
		/// </summary>
		/********************************************************************/
		public uint_least8_t RelocPages()
		{
			return GetRelocPages();
		}



		/********************************************************************/
		/// <summary>
		/// The SID chip model(s) requested by the sid tune
		/// </summary>
		/********************************************************************/
		public model_t SidModel(uint i)
		{
			return GetSidModel(i);
		}



		/********************************************************************/
		/// <summary>
		/// Compatibility requirements
		/// </summary>
		/********************************************************************/
		public compatibility_t Compatibility()
		{
			return GetCompatibility();
		}



		/********************************************************************/
		/// <summary>
		/// The number of available text info lines
		/// </summary>
		/********************************************************************/
		public uint NumberOfInfoStrings()
		{
			return GetNumberOfInfoStrings();
		}



		/********************************************************************/
		/// <summary>
		/// Text info from the format headers etc.
		///
		/// - 0 = Title
		/// - 1 = Author
		/// - 2 = Released
		/// - ....
		/// </summary>
		/********************************************************************/
		public string InfoString(uint i)
		{
			return EncoderCollection.Amiga.GetString(GetInfoString(i).AsSpan());
		}



		/********************************************************************/
		/// <summary>
		/// The number of available comment lines
		/// </summary>
		/********************************************************************/
		public uint NumberOfCommentStrings()
		{
			return GetNumberOfCommentStrings();
		}



		/********************************************************************/
		/// <summary>
		/// Comments
		/// </summary>
		/********************************************************************/
		public string CommentString(uint i)
		{
			return GetCommentString(i);
		}



		/********************************************************************/
		/// <summary>
		/// The number of available lyrics lines
		/// </summary>
		/********************************************************************/
		public uint NumberOfLyricsStrings()
		{
			return GetNumberOfLyricsStrings();
		}



		/********************************************************************/
		/// <summary>
		/// Lyrics
		/// </summary>
		/********************************************************************/
		public string LyricsString(uint i)
		{
			return GetLyricsString(i);
		}



		/********************************************************************/
		/// <summary>
		/// Length of single-file sid tune file
		/// </summary>
		/********************************************************************/
		public uint_least32_t DataFileLen()
		{
			return GetDataFileLen();
		}



		/********************************************************************/
		/// <summary>
		/// Length of raw C64 data without load address
		/// </summary>
		/********************************************************************/
		public uint_least32_t C64DataLen()
		{
			return GetC64DataLen();
		}



		/********************************************************************/
		/// <summary>
		/// The tune clock speed
		/// </summary>
		/********************************************************************/
		public clock_t ClockSpeed()
		{
			return GetClockSpeed();
		}



		/********************************************************************/
		/// <summary>
		/// The name of the identified file format
		/// </summary>
		/********************************************************************/
		public string FormatString()
		{
			return GetFormatString();
		}



		/********************************************************************/
		/// <summary>
		/// Whether load address might be duplicate
		/// </summary>
		/********************************************************************/
		public bool FixLoad()
		{
			return GetFixLoad();
		}



		/********************************************************************/
		/// <summary>
		/// Length of a song embedded in the file, in milliseconds
		/// </summary>
		/********************************************************************/
		public uint_least32_t SongLength(c_uint song)
		{
			return GetSongLength(song);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public bool HasPanning()
		{
			return GetHasPanning();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public panlayout_t PanLayout()
		{
			return GetPanLayout();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public panmode_t PanMode()
		{
			return GetPanMode();
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public pan_t SidPanning(c_uint i)
		{
			return GetSidPanning(i);
		}



		/********************************************************************/
		/// <summary>
		/// Whether the tune requires an FM OPL chip
		/// (SFX Sound Expander or FM YAM compatible) in the $DF00-$DFFF
		/// range
		/// </summary>
		/********************************************************************/
		public bool FmOpl()
		{
			return GetFmOpl();
		}



		/********************************************************************/
		/// <summary>
		/// Tells if the current tune is in MUS format
		/// </summary>
		/********************************************************************/
		public bool IsMusFormat()
		{
			return GetIsMusFormat();
		}

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Load address
		/// </summary>
		/********************************************************************/
		protected abstract uint_least16_t GetLoadAddr();



		/********************************************************************/
		/// <summary>
		/// Init address
		/// </summary>
		/********************************************************************/
		protected abstract uint_least16_t GetInitAddr();



		/********************************************************************/
		/// <summary>
		/// Play address
		/// </summary>
		/********************************************************************/
		protected abstract uint_least16_t GetPlayAddr();



		/********************************************************************/
		/// <summary>
		/// The number of songs
		/// </summary>
		/********************************************************************/
		protected abstract uint GetSongs();



		/********************************************************************/
		/// <summary>
		/// The default starting song
		/// </summary>
		/********************************************************************/
		protected abstract uint GetStartSong();



		/********************************************************************/
		/// <summary>
		/// The tune that has been initialized
		/// </summary>
		/********************************************************************/
		protected abstract uint GetCurrentSong();



		/********************************************************************/
		/// <summary>
		/// The SID chip base address(es) used by the sid tune
		/// - 0xD400 for the 1st SID
		/// - 0 if the nth SID is not required
		/// </summary>
		/********************************************************************/
		protected abstract uint_least16_t GetSidChipBase(uint i);



		/********************************************************************/
		/// <summary>
		/// The number of SID chips required by the tune
		/// </summary>
		/********************************************************************/
		protected abstract int GetSidChips();



		/********************************************************************/
		/// <summary>
		/// Intended speed
		/// </summary>
		/********************************************************************/
		protected abstract int GetSongSpeed();



		/********************************************************************/
		/// <summary>
		/// First available page for relocation
		/// </summary>
		/********************************************************************/
		protected abstract uint_least8_t GetRelocStartPage();



		/********************************************************************/
		/// <summary>
		/// Number of pages available for relocation
		/// </summary>
		/********************************************************************/
		protected abstract uint_least8_t GetRelocPages();



		/********************************************************************/
		/// <summary>
		/// The SID chip model(s) requested by the sid tune
		/// </summary>
		/********************************************************************/
		protected abstract model_t GetSidModel(uint i);



		/********************************************************************/
		/// <summary>
		/// Compatibility requirements
		/// </summary>
		/********************************************************************/
		protected abstract compatibility_t GetCompatibility();



		/********************************************************************/
		/// <summary>
		/// The number of available text info lines
		/// </summary>
		/********************************************************************/
		protected abstract uint GetNumberOfInfoStrings();



		/********************************************************************/
		/// <summary>
		/// Text info from the format headers etc.
		///
		/// - 0 = Title
		/// - 1 = Author
		/// - 2 = Released
		/// - ....
		/// </summary>
		/********************************************************************/
		protected abstract CPointer<uint8_t> GetInfoString(uint i);



		/********************************************************************/
		/// <summary>
		/// The number of available comment lines
		/// </summary>
		/********************************************************************/
		protected abstract uint GetNumberOfCommentStrings();



		/********************************************************************/
		/// <summary>
		/// Comments
		/// </summary>
		/********************************************************************/
		protected abstract string GetCommentString(uint i);



		/********************************************************************/
		/// <summary>
		/// The number of available lyrics lines
		/// </summary>
		/********************************************************************/
		protected abstract uint GetNumberOfLyricsStrings();



		/********************************************************************/
		/// <summary>
		/// Lyrics
		/// </summary>
		/********************************************************************/
		protected abstract string GetLyricsString(uint i);



		/********************************************************************/
		/// <summary>
		/// Length of single-file sid tune file
		/// </summary>
		/********************************************************************/
		protected abstract uint_least32_t GetDataFileLen();



		/********************************************************************/
		/// <summary>
		/// Length of raw C64 data without load address
		/// </summary>
		/********************************************************************/
		protected abstract uint_least32_t GetC64DataLen();



		/********************************************************************/
		/// <summary>
		/// The tune clock speed
		/// </summary>
		/********************************************************************/
		protected abstract clock_t GetClockSpeed();



		/********************************************************************/
		/// <summary>
		/// The name of the identified file format
		/// </summary>
		/********************************************************************/
		protected abstract string GetFormatString();



		/********************************************************************/
		/// <summary>
		/// Whether load address might be duplicate
		/// </summary>
		/********************************************************************/
		protected abstract bool GetFixLoad();



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract uint_least32_t GetSongLength(c_uint song);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract bool GetHasPanning();



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract panlayout_t GetPanLayout();



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract panmode_t GetPanMode();



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract pan_t GetSidPanning(c_uint i);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected abstract bool GetFmOpl();



		/********************************************************************/
		/// <summary>
		/// Tells if the current tune is in MUS format
		/// </summary>
		/********************************************************************/
		protected abstract bool GetIsMusFormat();
		#endregion
	}
}
