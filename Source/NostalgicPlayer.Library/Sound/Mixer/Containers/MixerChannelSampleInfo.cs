/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers
{
	/// <summary>
	/// Holds standard information about a sample
	/// </summary>
	internal class MixerChannelSampleInfo
	{
		public SampleFlag Flags { get; set; }
		public MixerChannelSample Sample { get; } = new MixerChannelSample();
		public MixerChannelSample Loop { get; set; }
	}
}
