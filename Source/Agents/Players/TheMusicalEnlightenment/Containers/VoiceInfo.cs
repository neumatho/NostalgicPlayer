/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers
{
	/// <summary>
	/// Holds playing information for a single voice
	/// </summary>
	internal class VoiceInfo : IDeepCloneable<VoiceInfo>
	{
		public struct FxData
		{
			public ushort Source { get; set; }
			public ushort Destination { get; set; }
			public byte ToLevel { get; set; }
			public byte Level { get; set; } 
			public byte ToSpeed { get; set; }
			public byte Speed { get; set; }
			public int Pointer { get; set; }
			public ushort LevelCount { get; set; }
			public ushort SpeedCount { get; set; }
			public sbyte[] Lfo { get; set; }
		}

		public bool EnableDma { get; set; }

		public byte TrackNumber { get; set; }
		public Track Track { get; set; }
		public int TrackPosition { get; set; }

		public sbyte SampleTranspose { get; set; }
		public sbyte NoteTranspose { get; set; }

		public short SampleNumber { get; set; }
		public Sample Sample { get; set; }

		public bool NoUse { get; set; }

		public short BaseVolume { get; set; }
		public ushort EgPhase { get; set; }
		public short EgVolume { get; set; }
		public ushort EgToVolume { get; set; }
		public int EgCount { get; set; }

		public byte BaseArpNote { get; set; }
		public byte DoArpeggio { get; set; }
		public byte ArpOnce { get; set; }
		public bool ArpBlow { get; set; }
		public sbyte ArpCount { get; set; }
		public byte ArpSpeed { get; set; }
		public ushort ArpAt { get; set; }
		public ushort ArpLength { get; set; }
		public sbyte[] Arpeggio { get; set; }

		public FxData Vibrato = new FxData();
		public FxData Tremolo = new FxData();
		public FxData Special = new FxData();

		public short SimpleGlideAdd { get; set; }
		public int GlideCount { get; set; }
		public ushort ToPeriod { get; set; }

		public bool WaitForFx { get; set; }
		public short FxCount { get; set; }
		public FxLine[] Fx { get; set; }
		public int FxPosition { get; set; }

		public ushort SamplePhase { get; set; }
		public sbyte[] SampleData { get; set; }
		public uint SampleStart { get; set; }
		public ushort SampleLength { get; set; }
		public ushort Period { get; set; }
		public ushort Volume { get; set; }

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
