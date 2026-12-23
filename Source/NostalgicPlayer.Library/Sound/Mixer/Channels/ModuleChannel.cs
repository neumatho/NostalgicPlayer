/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels
{
	/// <summary>
	/// This class is used to trigger samples when playing modules
	/// </summary>
	internal class ModuleChannel : IModuleChannel
	{
		protected class Sample
		{
			/// <summary>
			/// Sample data
			/// </summary>
			public Array SampleData { get; set; }

			/// <summary>
			/// Start offset or loop offset in the sample in samples, not bytes
			/// </summary>
			public uint Start { get; set; }

			/// <summary>
			/// Length or loop length of the sample in samples, not bytes
			/// </summary>
			public uint Length { get; set; }
		}

		protected class SampleInfo
		{
			/// <summary>
			/// Indicate what has been set/changed
			/// </summary>
			public ChannelSampleFlag Flags { get; set; }

			/// <summary>
			/// Start addresses of the sample
			/// </summary>
			public Sample Sample { get; } = new Sample();

			/// <summary>
			/// Start address of the loop/release sample
			/// </summary>
			public Sample Loop { get; set; }
		}

		/// <summary>
		/// Indicate what has been set/changed
		/// </summary>
		protected ChannelFlag flags;

		/// <summary>
		/// The sample number being played or -1 if unknown
		/// </summary>
		protected short currentSampleNumber;

		/// <summary>
		/// The octave being played or -1 if not set
		/// </summary>
		protected sbyte currentOctave = -1;

		/// <summary>
		/// The note being played or -1 if not set
		/// </summary>
		protected sbyte currentNote = -1;

		/// <summary>
		/// Holds information about the sample to be played
		/// </summary>
		protected SampleInfo sampleInfo = new SampleInfo();

		/// <summary>
		/// Holds information about a sample to use when the current sample stops or loops
		/// </summary>
		protected SampleInfo newSampleInfo;

		/// <summary>
		/// The new sample position to set
		/// </summary>
		protected int samplePosition;

		/// <summary>
		/// The frequency to play with
		/// </summary>
		protected uint frequency;

		/// <summary>
		/// The volume (0-256)
		/// </summary>
		protected ushort volume;

		/// <summary>
		/// The panning (0 = left; 128 = center; 255 = right; 512 = surround)
		/// </summary>
		protected uint panning;

		// A 16 bit sample value with the highest volume
		private const double MaxLevel = 32768.0 * 256.0;

		private bool levelReported;

		#region IChannel implementation
		/********************************************************************/
		/// <summary>
		/// Will start to play the buffer in the channel. Only use this if
		/// your player is running in buffer mode. Note that the length then
		/// have to be the same for each channel
		/// </summary>
		/// <param name="adr">is a pointer to the sample in memory</param>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to be played</param>
		/// <param name="flag">indicate the format of the sample and how to play it</param>
		/********************************************************************/
		public void PlayBuffer(Array adr, uint startOffset, uint length, PlayBufferFlag flag)
		{
			PlaySampleFlag playFlag = PlaySampleFlag.None;

			if ((flag & PlayBufferFlag._16Bit) != 0)
				playFlag |= PlaySampleFlag._16Bit;

			PlaySample(-1, adr, startOffset, length, playFlag);
		}



		/********************************************************************/
		/// <summary>
		/// Will start to play the sample in the channel
		/// </summary>
		/// <param name="sampleNumber">is the sample number being played. If unknown, set it to -1</param>
		/// <param name="adr">is a pointer to the sample in memory</param>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to be played</param>
		/// <param name="flag">indicate the format of the sample and how to play it</param>
		/********************************************************************/
		public void PlaySample(short sampleNumber, Array adr, uint startOffset, uint length, PlaySampleFlag flag)
		{
			if (adr == null)
				throw new ArgumentNullException(nameof(adr));

			if ((adr.GetType() != typeof(sbyte[])) && (adr.GetType() != typeof(short[])) && (adr.GetType() != typeof(byte[])))
				throw new ArgumentException("Type of array must be either sbyte[], short[] or byte[]", nameof(adr));

			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			if (startOffset >= adr.Length)
				throw new ArgumentException("startOffset is bigger than sample array", nameof(startOffset));

			if ((startOffset + length) > adr.Length)
				throw new ArgumentException("startOffset+length is bigger than sample array", nameof(length));

			SetPlaySampleInfo(sampleNumber, adr, startOffset, length, flag);
		}



		/********************************************************************/
		/// <summary>
		/// Will play the sample in the channel, but first when the current
		/// sample stops or loops. No retrigger is made
		/// </summary>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to be played</param>
		/********************************************************************/
		public void SetSample(uint startOffset, uint length)
		{
			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			if (startOffset >= sampleInfo.Sample.SampleData.Length)
				throw new ArgumentException("startOffset is bigger than sample array", nameof(startOffset));

			if ((startOffset + length) > sampleInfo.Sample.SampleData.Length)
				throw new ArgumentException("startOffset+length is bigger than sample array", nameof(length));

			SetNewSampleInfo(sampleInfo.Sample.SampleData, startOffset, length, PlaySampleFlag.None);
			newSampleInfo.Flags = sampleInfo.Flags;
		}



		/********************************************************************/
		/// <summary>
		/// Will play the sample in the channel, but first when the current
		/// sample stops or loops. No retrigger is made
		/// </summary>
		/// <param name="adr">is a pointer to the sample in memory</param>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to be played</param>
		/// <param name="flag">indicate the format of the sample and how to play it</param>
		/********************************************************************/
		public void SetSample(Array adr, uint startOffset, uint length, PlaySampleFlag flag)
		{
			if (adr == null)
				throw new ArgumentNullException(nameof(adr));

			if ((adr.GetType() != typeof(sbyte[])) && (adr.GetType() != typeof(short[])) && (adr.GetType() != typeof(byte[])))
				throw new ArgumentException("Type of array must be either sbyte[], short[] or byte[]", nameof(adr));

			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			if (startOffset >= adr.Length)
				throw new ArgumentException("startOffset is bigger than sample array", nameof(startOffset));

			if ((startOffset + length) > adr.Length)
				throw new ArgumentException("startOffset+length is bigger than sample array", nameof(length));

			SetNewSampleInfo(adr, startOffset, length, flag);
		}



		/********************************************************************/
		/// <summary>
		/// Will set the loop point in the sample
		/// </summary>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to loop</param>
		/// <param name="type">is the type of the loop</param>
		/********************************************************************/
		public void SetLoop(uint startOffset, uint length, ChannelLoopType type)
		{
			SampleInfo sampleInf = newSampleInfo ?? sampleInfo;

			if (startOffset >= sampleInf.Sample.SampleData.Length)
				throw new ArgumentException("Start offset is bigger than previous set length of sample", nameof(startOffset));

			if ((startOffset + length) > sampleInf.Sample.SampleData.Length)
				throw new ArgumentException("Start offset + loop length is bigger than length of sample", nameof(length));

			SetLoopInfo(sampleInf, sampleInf.Sample.SampleData, startOffset, length, type);
		}



		/********************************************************************/
		/// <summary>
		/// Will set the loop point and change the sample
		/// </summary>
		/// <param name="adr">is a pointer to the sample in memory</param>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to loop</param>
		/// <param name="type">is the type of the loop</param>
		/********************************************************************/
		public void SetLoop(Array adr, uint startOffset, uint length, ChannelLoopType type)
		{
			SampleInfo sampleInf = newSampleInfo ?? sampleInfo;

			if (adr == null)
				throw new ArgumentNullException(nameof(adr));

			if ((adr.GetType() != typeof(sbyte[])) && (adr.GetType() != typeof(short[])) && (adr.GetType() != typeof(byte[])))
				throw new ArgumentException("Type of array must be either sbyte[], short[] or byte[]", nameof(adr));

			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			if (startOffset >= adr.Length)
				throw new ArgumentException("Start offset is bigger than length of sample", nameof(startOffset));

			if ((startOffset + length) > adr.Length)
				throw new ArgumentException("Start offset + loop length is bigger than length of sample", nameof(length));

			SetLoopInfo(sampleInf, adr, startOffset, length, type);
		}



		/********************************************************************/
		/// <summary>
		/// Set the current playing position of the sample to the value given
		/// </summary>
		/// <param name="position">The new position in the sample</param>
		/// <param name="relative">Indicate if the given position is relative to the current position or an absolute position. If true, position can be negative as well as position</param>
		/********************************************************************/
		public void SetPosition(int position, bool relative)
		{
			if (!relative && (position < 0))
				throw new ArgumentException("Position may not be negative for absolute positions", nameof(position));

			samplePosition = position;
			flags |= ChannelFlag.ChangePosition;

			if (relative)
				flags |= ChannelFlag.Relative;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the volume
		/// </summary>
		/// <param name="vol">is the new volume (0-256)</param>
		/********************************************************************/
		public void SetVolume(ushort vol)
		{
			if (vol > 256)
				throw new ArgumentException("Volume should be between 0 and 256", nameof(vol));

			volume = vol;
			flags |= ChannelFlag.Volume;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the volume using Amiga range
		/// </summary>
		/// <param name="vol">is the new volume (0-64)</param>
		/********************************************************************/
		public void SetAmigaVolume(ushort vol)
		{
			if (vol > 64)
				throw new ArgumentException("Volume should be between 0 and 64", nameof(vol));

			volume = (ushort)(vol * 4);
			flags |= ChannelFlag.Volume;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the panning
		/// </summary>
		/// <param name="pan">is the new panning</param>
		/********************************************************************/
		public void SetPanning(ushort pan)
		{
			if ((pan > 256) && (pan != (ushort)ChannelPanningType.Surround))
				throw new ArgumentException("Panning should be between 0 and 256 or 512 (Surround)", nameof(pan));

			panning = pan;
			flags |= ChannelFlag.Panning;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the frequency
		/// </summary>
		/// <param name="freq">is the new frequency</param>
		/********************************************************************/
		public void SetFrequency(uint freq)
		{
			frequency = freq;
			flags |= ChannelFlag.Frequency;
		}



		/********************************************************************/
		/// <summary>
		/// Will calculate the period given to a frequency and set it
		/// </summary>
		/// <param name="period">is the new frequency as an Amiga period</param>
		/********************************************************************/
		public void SetAmigaPeriod(uint period)
		{
			if (period != 0)
			{
				// Amiga hardware cannot play periods lower than 113
				if (period < 113)
					period = 113;

				frequency = 3546895 / period;
			}
			else
				frequency = 0;

			flags |= ChannelFlag.Frequency;
		}



		/********************************************************************/
		/// <summary>
		/// Will update the current sample number being used
		/// </summary>
		/// <param name="sampleNumber">is the sample number being played. If unknown, set it to -1</param>
		/********************************************************************/
		public void SetSampleNumber(short sampleNumber)
		{
			currentSampleNumber = sampleNumber;
			flags |= ChannelFlag.VirtualTrig;
		}



		/********************************************************************/
		/// <summary>
		/// Will tell visuals the correct note and octave being played. This
		/// can be used when playing multi-octave samples. If this is not
		/// called, the old behaviour is used by using the frequency the
		/// sample is played with to find the note
		/// </summary>
		/// <param name="octave">is the octave between 0 and 9</param>
		/// <param name="note">is the note in the octave between 0 and 11</param>
		/********************************************************************/
		public void SetNote(byte octave, byte note)
		{
			if (octave > 9)
				throw new ArgumentException("Octave should be between 0 and 9", nameof(octave));

			if (note > 11)
				throw new ArgumentException("Note should be between 0 and 11", nameof(note));

			currentOctave = (sbyte)octave;
			currentNote = (sbyte)note;
		}



		/********************************************************************/
		/// <summary>
		/// Returns true or false depending on the channel is in use
		/// </summary>
		/********************************************************************/
		public bool IsActive => (flags & ChannelFlag.Active) != 0;



		/********************************************************************/
		/// <summary>
		/// Returns true or false depending on the channel is muted or not
		/// </summary>
		/********************************************************************/
		public bool IsMuted => (flags & ChannelFlag.MuteIt) != 0;



		/********************************************************************/
		/// <summary>
		/// Mute the channel
		/// </summary>
		/********************************************************************/
		public void Mute()
		{
			flags |= ChannelFlag.MuteIt;
			flags &= ~ChannelFlag.Active;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the current sample number used on the channel
		/// </summary>
		/********************************************************************/
		public short GetSampleNumber()
		{
			return currentSampleNumber;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the current volume on the channel
		/// </summary>
		/********************************************************************/
		public ushort GetVolume()
		{
			return volume;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the current frequency on the channel
		/// </summary>
		/********************************************************************/
		public uint GetFrequency()
		{
			return frequency;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the length of the sample in samples
		/// </summary>
		/********************************************************************/
		public uint GetSampleLength()
		{
			return sampleInfo.Sample.Length;
		}



		/********************************************************************/
		/// <summary>
		/// Returns new sample position if set
		/// </summary>
		/********************************************************************/
		public int GetSamplePosition()
		{
			return samplePosition;
		}
		#endregion

		/********************************************************************/
		/// <summary>
		/// Will parse the channel info and store the result in the channel
		/// info object given
		/// </summary>
		/********************************************************************/
		public ChannelChanged SetMixerChannel(MixerChannelInfo channelInfo, int clickBuffer)
		{
			// Initialize ChannelChanged properties
			bool ccMuted = false;
			bool ccNoteKicked = false;
			bool ccLooping = false;
			bool ccSamplePositionRelative = false;
			int? ccSamplePosition = null;
			ushort? ccVolume = null;
			uint? ccFrequency = null;

			// The level of the last tick, with the volume it has been mixed
			// with. The visuals are also told when the channel becomes silent
			float ccLevel = channelInfo.LevelFrames != 0 ? (float)((Math.Sqrt((double)channelInfo.LevelSum / channelInfo.LevelFrames) * channelInfo.Volume) / MaxLevel) : 0.0f;
			bool reportLevel = (ccLevel != 0.0f) || levelReported;

			levelReported = ccLevel != 0.0f;
			channelInfo.LevelSum = 0;
			channelInfo.LevelFrames = 0;

			MixerChannelFlag mixerChannelFlags = channelInfo.Flags;
			SampleFlag sampleInfoFlags = channelInfo.SampleInfo.Flags;

			// Change the volume?
			if ((flags & ChannelFlag.Volume) != 0)
			{
				// Protect against clicks if volume variation is too high
				if (Math.Abs(channelInfo.Volume - volume) > 32)
					channelInfo.RampVolume = clickBuffer;

				channelInfo.Volume = volume;
				ccVolume = volume;
			}

			// Change the panning?
			if ((flags & ChannelFlag.Panning) != 0)
			{
				if (panning == (int)ChannelPanningType.Surround)
					channelInfo.Panning = (int)ChannelPanningType.Surround;
				else
				{
					// Protect against clicks if panning variation is too high
					if (Math.Abs(channelInfo.Panning - panning) > 48)
						channelInfo.RampVolume = clickBuffer;

					channelInfo.Panning = (int)panning;
				}
			}

			// Change the frequency?
			if ((flags & ChannelFlag.Frequency) != 0)
			{
				channelInfo.Frequency = frequency;
				ccFrequency = frequency;
			}

			// Mute the channel?
			if ((flags & ChannelFlag.MuteIt) != 0)
			{
				channelInfo.Active = false;
				channelInfo.Kick = false;
				mixerChannelFlags = MixerChannelFlag.None;
				sampleInfoFlags = SampleFlag.None;

				ccMuted = true;
			}
			else
			{
				if ((sampleInfo.Sample.SampleData != null) || (newSampleInfo?.Sample?.SampleData != null))
				{
					if ((newSampleInfo != null) && !IsActive)
					{
						sampleInfo = newSampleInfo;
						flags |= ChannelFlag.TrigIt;

						newSampleInfo = null;
					}

					// Trigger the sample to play from the start?
					if ((flags & ChannelFlag.TrigIt) != 0)
					{
						Sample sample = sampleInfo.Sample;
						MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;
						MixerChannelSample channelSample = channelSampleInfo.Sample;

						mixerChannelFlags = MixerChannelFlag.None;
						sampleInfoFlags = SampleFlag.None;

						channelSample.SampleData = sample.SampleData;
						channelSample.Start = sample.Start;
						channelSample.Length = sample.Length;

						if ((sampleInfo.Flags & ChannelSampleFlag.Backwards) != 0)
						{
							channelSample.Start = sample.Length - sample.Start - 1;
							sampleInfoFlags |= SampleFlag.Reverse;
						}

						channelInfo.NewSampleInfo = null;
						channelInfo.Kick = true;

						if ((sampleInfo.Flags & ChannelSampleFlag._16Bit) != 0)
							sampleInfoFlags |= SampleFlag._16Bits;

						if ((sampleInfo.Flags & ChannelSampleFlag.Stereo) != 0)
							sampleInfoFlags |= SampleFlag.Stereo;

						ccNoteKicked = true;

						// Does sample loops?
						if (sampleInfo.Loop != null)
						{
							Sample loopSample = sampleInfo.Loop;

							if (loopSample.Length > 2)
							{
								MixerChannelSample loopChannelSample = channelSampleInfo.Loop = new MixerChannelSample();

								loopChannelSample.SampleData = loopSample.SampleData;
								loopChannelSample.Start = loopSample.Start;
								loopChannelSample.Length = loopSample.Length;

								if ((sampleInfo.Flags & ChannelSampleFlag.Backwards) != 0)
									loopChannelSample.Start = loopSample.Length - loopSample.Start - 1;

								if ((sampleInfo.Flags & ChannelSampleFlag.PingPong) != 0)
									sampleInfoFlags |= SampleFlag.Bidi;

								ccLooping = true;
							}
							else
								channelSampleInfo.Loop = null;

							sampleInfo.Loop = null;
						}
						else
							channelSampleInfo.Loop = null;
					}

					if ((flags & ChannelFlag.ChangePosition) != 0)
					{
						channelInfo.NewPosition = samplePosition;
						channelInfo.RelativePosition = (flags & ChannelFlag.Relative) != 0;

						mixerChannelFlags |= MixerChannelFlag.ChangePosition;

						ccSamplePositionRelative = channelInfo.RelativePosition;
						ccSamplePosition = samplePosition;
					}

					// Use new sample after current sample has played or looping?
					if (newSampleInfo != null)
					{
						Sample newSample = newSampleInfo.Sample;

						if (newSample.Length > 2)
						{
							MixerChannelSampleInfo newChannelSampleInfo = channelInfo.NewSampleInfo = new MixerChannelSampleInfo();
							MixerChannelSample newChannelSample = newChannelSampleInfo.Sample;

							newChannelSample.SampleData = newSample.SampleData;
							newChannelSample.Start = newSample.Start;
							newChannelSample.Length = newSample.Length;

							if ((newSampleInfo.Flags & ChannelSampleFlag.Backwards) != 0)
							{
								newChannelSample.Start = newSample.Length - newSample.Start - 1;
								newChannelSampleInfo.Flags |= SampleFlag.Reverse;
							}

							if ((newSampleInfo.Flags & ChannelSampleFlag._16Bit) != 0)
								newChannelSampleInfo.Flags |= SampleFlag._16Bits;

							if ((newSampleInfo.Flags & ChannelSampleFlag.Stereo) != 0)
								newChannelSampleInfo.Flags |= SampleFlag.Stereo;

							// Does sample loops?
							if ((newSampleInfo.Loop != null) && (newSampleInfo.Loop.Length > 2))
							{
								Sample loopSample = newSampleInfo.Loop;
								MixerChannelSample loopChannelSample = newChannelSampleInfo.Loop = new MixerChannelSample();

								loopChannelSample.SampleData = loopSample.SampleData;
								loopChannelSample.Start = loopSample.Start;
								loopChannelSample.Length = loopSample.Length;

								if ((newSampleInfo.Flags & ChannelSampleFlag.Backwards) != 0)
									loopChannelSample.Start = loopSample.Length - loopSample.Start - 1;

								if ((newSampleInfo.Flags & ChannelSampleFlag.PingPong) != 0)
									newChannelSampleInfo.Flags |= SampleFlag.Bidi;
							}

							ccLooping = true;
						}

						newSampleInfo = null;
					}
				}

				if ((flags & ChannelFlag.VirtualTrig) != 0)
				{
					ccNoteKicked = true;

					if (sampleInfo.Loop != null)
						ccLooping = true;
				}
			}

			// Store the flags back
			channelInfo.Flags = mixerChannelFlags;
			channelInfo.SampleInfo.Flags = sampleInfoFlags;

			ChannelFlag retFlags = flags;
			flags = ChannelFlag.None;

			return ((retFlags & ~ChannelFlag.Active) == ChannelFlag.None) && !reportLevel ? null : new ChannelChanged(ccMuted, ccNoteKicked, currentSampleNumber, currentOctave, currentNote, channelInfo.SampleInfo.Sample.Length, ccLooping, ccSamplePositionRelative, ccSamplePosition, ccVolume, ccFrequency, ccLevel);
		}



		/********************************************************************/
		/// <summary>
		/// Will set the channel to active or inactive
		/// </summary>
		/********************************************************************/
		public void Active(bool active)
		{
			if (active)
				flags |= ChannelFlag.Active;
			else
				flags &= ~ChannelFlag.Active;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Set the sample information in internal variables
		/// </summary>
		/********************************************************************/
		private void SetPlaySampleInfo(short sampleNumber, Array sampleData, uint startOffset, uint length, PlaySampleFlag playFlag)
		{
			currentSampleNumber = sampleNumber;
			currentOctave = -1;
			currentNote = -1;

			flags |= ChannelFlag.TrigIt;
			flags &= ~ChannelFlag.MuteIt;

			newSampleInfo = null;
			sampleInfo.Loop = null;

			SetSampleInfo(sampleInfo, sampleData, startOffset, length, playFlag);
		}



		/********************************************************************/
		/// <summary>
		/// Set new sample information in internal variables
		/// </summary>
		/********************************************************************/
		private void SetNewSampleInfo(Array sampleData, uint startOffset, uint length, PlaySampleFlag playFlag)
		{
			newSampleInfo = new SampleInfo();

			SetSampleInfo(newSampleInfo, sampleData, startOffset, length, playFlag);
		}



		/********************************************************************/
		/// <summary>
		/// Set the sample information in internal variables
		/// </summary>
		/********************************************************************/
		private void SetSampleInfo(SampleInfo sampleInf, Array sampleData, uint startOffset, uint length, PlaySampleFlag playFlag)
		{
			sampleInf.Sample.SampleData = sampleData;
			sampleInf.Sample.Start = startOffset;
			sampleInf.Sample.Length = length;
			sampleInf.Flags = ChannelSampleFlag.None;

			if ((playFlag & PlaySampleFlag._16Bit) != 0)
				sampleInf.Flags |= ChannelSampleFlag._16Bit;

			if ((playFlag & PlaySampleFlag.Stereo) != 0)
				sampleInf.Flags |= ChannelSampleFlag.Stereo;

			if ((playFlag & PlaySampleFlag.Backwards) != 0)
				sampleInf.Flags |= ChannelSampleFlag.Backwards;
		}



		/********************************************************************/
		/// <summary>
		/// Set the loop information in internal variables
		/// </summary>
		/********************************************************************/
		private void SetLoopInfo(SampleInfo sampleInf, Array sampleData, uint startOffset, uint length, ChannelLoopType type)
		{
			sampleInf.Loop = new Sample
			{
				SampleData = sampleData,
				Start = startOffset,
				Length = length
			};

			if (type == ChannelLoopType.PingPong)
				sampleInf.Flags |= ChannelSampleFlag.PingPong;
		}
		#endregion
	}
}
