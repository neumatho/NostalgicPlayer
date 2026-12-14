/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers
{
	/// <summary>
	/// Holds playing information for a single voice
	/// </summary>
	internal class VoiceInfo : IDeepCloneable<VoiceInfo>
	{
		public int ChannelNumber { get; set; }

		public bool Enabled { get; set; }//XX bit 0-3 in global 2c + 5b

		public byte[] PositionList { get; set; }
		public int PositionListIndex { get; set; }//XX 4e

		public byte TrackNumber { get; set; }
		public byte[] Track { get; set; }
		public int TrackIndex { get; set; }//XX 52

		public byte Speed { get; set; }//XX 56
		public byte SpeedCounter { get; set; }//XX 57
		public byte NoteLengthInRows { get; set; }//XX 58
		public byte RowCounter { get; set; }//XX 59

		public bool SetDma { get; set; }//XX 38
		public bool SetLoop { get; set; }//XX 39
		public byte SampleNumber { get; set; }//XX 5a
		public Sample Sample { get; set; }//XX 4a
		public uint SampleStart { get; set; }//XX 4
		public ushort LoopStart { get; set; }//XX 16
		public ushort LoopLength { get; set; }//XX 18

		public ushort BasicPeriod { get; set; }//XX 34
		public ushort CurrentPeriod { get; set; }//XX 36

		public short ChannelVolume { get; set; }//XX 30
		public short WorkVolume { get; set; }//XX 32

		public Envelope Envelope { get; set; }//XX 10
		public sbyte EnvelopeState { get; set; }//XX 3a
		public sbyte EnvelopeDelta { get; set; }//XX 3b
		public byte EnvelopeCounter { get; set; }//XX 3c
		public byte EnvelopeDuration { get; set; }//XX 3d
		public byte EnvelopeDestination { get; set; }//XX 3e
		public byte CurrentEnvelopeValue { get; set; }//XX 3f

		public uint VibratoStart { get; set; }//XX 8
		public ushort VibratoLoopStart { get; set; }//XX 1a
		public uint VibratoEndPosition { get; set; }//XX 1c
		public uint VibratoPosition { get; set; }//XX 20

		public uint TremoloStart { get; set; }//XX 12
		public ushort TremoloLoopStart { get; set; }//XX 24
		public uint TremoloEndPosition { get; set; }//XX 26
		public uint TremoloPosition { get; set; }//XX 2a

		public bool PortamentoSet { get; set; }//XX 41
		public byte PortamentoCounter { get; set; }//XX 40
		public int PortamentoDelta { get; set; }//XX 42
		public int PortamentoAccumulator { get; set;}//XX 46

		/********************************************************************/
		/// <summary>
		/// Make a deep copy of the current object
		/// </summary>
		/********************************************************************/
		public VoiceInfo MakeDeepClone()
		{
			return (VoiceInfo)MemberwiseClone();
		}
	}
}
