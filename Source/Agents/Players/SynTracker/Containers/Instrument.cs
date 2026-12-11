/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers
{
	/// <summary>
	/// Extra instrument information
	/// </summary>
	internal class Instrument : Sample
	{
		public VolumeEnvelope[] VolumeEnvelope { get; } = ArrayHelper.InitializeArray<VolumeEnvelope>(4);
		public SmoothEnvelope[] SmoothEnvelope { get; } = ArrayHelper.InitializeArray<SmoothEnvelope>(4);
		public byte Vibrato { get; set; }
		public byte VibratoWaveformIndex { get; set; }

		public byte MixSpeed { get; set; }
		public byte MixStartPosition { get; set; }
		public byte MixEndPosition { get; set; }
		public sbyte MixMode { get; set; }
		public byte MixWaveformIndex { get; set; }
	}
}
