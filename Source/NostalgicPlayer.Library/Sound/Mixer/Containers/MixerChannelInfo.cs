/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Interfaces;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers
{
	/// <summary>
	/// Mixer information for a single channel
	/// </summary>
	internal class MixerChannelInfo
	{
		/// <summary>
		/// True -> the channel is enabled
		/// </summary>
		public bool Enabled { get; set; }

		/// <summary>
		/// True -> sample has to be restarted
		/// </summary>
		public bool Kick { get; set; }

		/// <summary>
		/// True -> sample is playing
		/// </summary>
		public bool Active { get; set; }

		/// <summary>
		/// Special flags for the channel, not the sample
		/// </summary>
		public MixerChannelFlag Flags { get; set; }

		/// <summary>
		/// Information for the current playing sample
		/// </summary>
		public MixerChannelSampleInfo SampleInfo { get; set; }

		/// <summary>
		/// Information for a new sample to use when loop is restarted
		/// </summary>
		public MixerChannelSampleInfo NewSampleInfo { get; set; }

		/// <summary>
		/// New position to use immediately
		/// </summary>
		public int NewPosition { get; set; }

		/// <summary>
		/// Indicate if the new position is relative or absolute
		/// </summary>
		public bool RelativePosition { get; set; }

		/// <summary>
		/// Current frequency
		/// </summary>
		public uint Frequency { get; set; }

		/// <summary>
		/// Current volume
		/// </summary>
		public int Volume { get; set; }

		/// <summary>
		/// Current panning position
		/// </summary>
		public int Panning { get; set; }

		/// <summary>
		/// 
		/// </summary>
		public int RampVolume { get; set; }

		/// <summary>
		/// Volume factor in range 0-255
		/// </summary>
		public int[] PanningVolume { get; set; }

		/// <summary>
		/// 
		/// </summary>
		public int[] OldPanningVolume { get; set; }

		/// <summary>
		/// Current index in the sample
		/// </summary>
		public long Current { get; set; }

		/// <summary>
		/// Increment value
		/// </summary>
		public long Increment { get; set; }

		/// <summary>
		/// Sum of the squared sample values mixed since the last tick
		/// </summary>
		public long LevelSum { get; set; }

		/// <summary>
		/// Number of values in LevelSum
		/// </summary>
		public int LevelFrames { get; set; }

		/// <summary>
		/// 
		/// </summary>
		public IModuleChannel.InterruptHandler Interrupt { get; set; }
	}
}
