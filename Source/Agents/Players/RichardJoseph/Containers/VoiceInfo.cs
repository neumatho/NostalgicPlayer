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

		public bool Enabled { get; set; }

		public byte[] PositionList { get; set; }
		public int PositionListIndex { get; set; }

		public byte TrackNumber { get; set; }
		public byte[] Track { get; set; }
		public int TrackIndex { get; set; }

		public byte Speed { get; set; }
		public byte SpeedCounter { get; set; }
		public byte NoteLengthInRows { get; set; }
		public byte RowCounter { get; set; }

		public bool SetDma { get; set; }
		public bool SetLoop { get; set; }
		public byte SampleNumber { get; set; }
		public Sample Sample { get; set; }
		public uint SampleStart { get; set; }
		public ushort LoopStart { get; set; }
		public ushort LoopLength { get; set; }

		public ushort BasicPeriod { get; set; }
		public ushort CurrentPeriod { get; set; }

		public short ChannelVolume { get; set; }
		public short WorkVolume { get; set; }

		public Envelope Envelope { get; set; }
		public sbyte EnvelopeState { get; set; }
		public sbyte EnvelopeDelta { get; set; }
		public byte EnvelopeCounter { get; set; }
		public byte EnvelopeDuration { get; set; }
		public byte EnvelopeDestination { get; set; }
		public byte CurrentEnvelopeValue { get; set; }

		public uint VibratoStart { get; set; }
		public ushort VibratoLoopStart { get; set; }
		public uint VibratoEndPosition { get; set; }
		public uint VibratoPosition { get; set; }

		public uint TremoloStart { get; set; }
		public ushort TremoloLoopStart { get; set; }
		public uint TremoloEndPosition { get; set; }
		public uint TremoloPosition { get; set; }

		public bool PortamentoSet { get; set; }
		public byte PortamentoCounter { get; set; }
		public int PortamentoDelta { get; set; }
		public int PortamentoAccumulator { get; set;}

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
