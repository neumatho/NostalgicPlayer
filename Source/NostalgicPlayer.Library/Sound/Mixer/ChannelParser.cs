/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// Helper class for the mixer to parse the channel information given
	/// by the player
	/// </summary>
	internal class ChannelParser : ModuleChannel
	{
		// A 16 bit sample value with the highest volume
		private const double MaxLevel = 32768.0 * 256.0;

		private bool levelReported;

		/********************************************************************/
		/// <summary>
		/// Will parse the channel info and store the result in the channel
		/// info object given
		/// </summary>
		/********************************************************************/
		public ChannelChanged ParseInfo(MixerChannelInfo channelInfo, int clickBuffer, bool channelEnabled, bool bufferMode)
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

			channelInfo.Interrupt = Interrupt;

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

					if (!bufferMode)
					{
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

			return bufferMode || (((retFlags & ~ChannelFlag.Active) == ChannelFlag.None) && !reportLevel) ? null : new ChannelChanged(channelEnabled, ccMuted, ccNoteKicked, currentSampleNumber, currentOctave, currentNote, channelInfo.SampleInfo.Sample.Length, ccLooping, ccSamplePositionRelative, ccSamplePosition, ccVolume, ccFrequency, ccLevel);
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
	}
}
