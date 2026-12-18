/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers
{
	/// <summary>
	/// Holds playing information for a single voice
	/// </summary>
	internal class VoiceInfo : IDeepCloneable<VoiceInfo>
	{
		public struct StackInfo
		{
			public byte[] Track { get; set; }
			public int TrackPosition { get; set; }
		}

		public enum EnvelopeState
		{
			Attack,
			Decay,
			Sustain
		}

		public int ChannelNumber { get; set; }
		public TimeSpan? RestartTime { get; set; }

		public bool Enabled { get; set; }

		public byte[] Track { get; set; }
		public int TrackPosition { get; set; }
		public Stack<StackInfo> Stack { get; set; } = new Stack<StackInfo>();
		public byte LoopCounter { get; set; }
		public int LoopStartPosition { get; set; }

		public byte SampleNumber { get; set; }
		public byte SampleFlags { get; set; }
		public Sample Sample { get; set; }
		public bool PendingLoop { get; set; }

		public byte FixedNoteDuration { get; set; }
		public byte NoteTickCounter { get; set; }
		public bool IgnoreTranspose { get; set; }
		public sbyte Transpose { get; set; }
		public byte Note { get; set; }
		public ushort Period { get; set; }

		public byte PwmSpeed { get; set; }
		public byte PwmSpeedCounter { get; set; }
		public byte PwmPosition { get; set; }
		public bool PwmDirection { get; set; }

		public bool EnvelopeEnabled { get; set; }
		public EnvelopeState EnvelopeStartPhase { get; set; }
		public byte EnvelopeStartVolume { get; set; }
		public EnvelopeState EnvelopePhase { get; set; }
		public byte EnvelopeCounter { get; set; }
		public byte EnvelopeVolume { get; set; }
		public byte EnvelopeStepValue { get; set; }
		public byte AttackSpeed { get; set; }
		public byte DecaySpeed { get; set; }
		public byte SustainLevel { get; set; }

		public bool VibratoStartDirection { get; set; }
		public byte VibratoSpeed { get; set; }
		public byte VibratoSpeedCounter { get; set; }
		public byte VibratoDepth { get; set; }
		public bool VibratoTrillDirection { get; set; }
		public byte VibratoHalfPeriodSpeed { get; set; }
		public byte VibratoHalfPeriodSpeedCounter { get; set; }
		
		public byte TrillSpeed1 { get; set; }
		public byte TrillSpeed2 { get; set; }
		public byte TrillSpeedCounter { get; set; }
		public byte TrillStepValue { get; set; }

		public byte PortamentoSpeed { get; set; }
		public byte PortamentoTargetNote { get; set; }

		/********************************************************************/
		/// <summary>
		/// Make a deep copy of the current object
		/// </summary>
		/********************************************************************/
		public VoiceInfo MakeDeepClone()
		{
			VoiceInfo clone = (VoiceInfo)MemberwiseClone();

			// Make sure the cloned stack has the elements in same order as the original stack
			clone.Stack = new Stack<StackInfo>(Stack.Reverse());

			return clone;
		}
	}
}
