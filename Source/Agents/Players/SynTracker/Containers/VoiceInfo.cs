/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Net.Http;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers
{
	/// <summary>
	/// Holds playing information for a single voice
	/// </summary>
	internal class VoiceInfo : IDeepCloneable<VoiceInfo>
	{
		public int ChannelNumber { get; set; }

		public byte TrackNumber { get; set; }

		public ushort ActiveNote { get; set; }
		public byte OldInstrumentNumber { get; set; }

		public ushort ArpeggioSpeed { get; set; }
		public ushort ArpeggioCount { get; set; }
		public ushort ArpeggioStep { get; set; }
		public ushort OldArpeggio { get; set;}
		public ushort ArpeggioPeriod1 { get; set;}
		public ushort ArpeggioPeriod2 { get; set;}
		public ushort ArpeggioPeriod3 { get; set;}

		public short SlidePeriod { get; set; }

		public ushort ActivePortamento { get; set; }

		public Memory<sbyte> VibratoWaveform { get; set; }
		public ushort VibratoOffset { get; set; }
		public ushort VibratoPercent { get; set; }
		public ushort VibratoSpeed { get; set; }

		public ushort SubVolume { get; set; }

		public bool SynthMode { get; set; }
		public Instrument Instrument { get; set; }

		public VolumeEnvelope[] VolumeEnvelope { get; set; }
		public ushort VolumeEnvelopeStep { get; set; }
		public ushort VolumeEnvelopeCount { get; set; }
		public ushort VolumeEnvelopePercent { get; set; }

		public ushort SmoothStep { get; set; }
		public ushort SmoothCount { get; set; }

		public ushort MixSpeed { get; set; }
		public ushort MixCount { get; set; }
		public short MixDirection { get; set; }
		public ushort MixOffset { get; set; }

		public ushort MaxVolume { get; set; }
		public ushort CurrentVolume { get; set; }

		public bool RetrigSample { get; set; }
		public Memory<sbyte> SampleData { get; set; }
		public ushort SampleStart { get; set; }
		public ushort SampleLength { get; set; }
		public ushort LoopStart { get; set; }
		public ushort LoopLength { get; set; }

		public sbyte[] WaveBuffer { get; set; }
		public sbyte[] RealWave { get; set; }

		/********************************************************************/
		/// <summary>
		/// Make a deep copy of the current object
		/// </summary>
		/********************************************************************/
		public VoiceInfo MakeDeepClone()
		{
			VoiceInfo clone = (VoiceInfo)MemberwiseClone();

			clone.WaveBuffer = ArrayHelper.CloneArray(WaveBuffer);
			clone.RealWave = ArrayHelper.CloneArray(RealWave);

			return clone;
		}
	}
}
