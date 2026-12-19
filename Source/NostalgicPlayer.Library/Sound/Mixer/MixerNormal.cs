/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.ObjectModel;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;
using Polycode.NostalgicPlayer.Library.Utility;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer
{
	/// <summary>
	/// Normal mixer implementation
	/// </summary>
	internal class MixerNormal : MixerBase
	{
		private const int FracBits = 11;
		private const int FracMask = ((1 << FracBits) - 1);

		private const int ClickShift = 6;
		private const int ClickBuffer = 1 << ClickShift;

		// The sum of the squared sample values the mixing methods have mixed
		private long levelSum;

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Will initialize mixer stuff
		/// </summary>
		/********************************************************************/
		protected override void InitMixer()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will cleanup mixer stuff
		/// </summary>
		/********************************************************************/
		protected override void CleanupMixer()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Returns the click constant value
		/// </summary>
		/********************************************************************/
		public override int GetClickConstant()
		{
			return ClickBuffer;
		}



		/********************************************************************/
		/// <summary>
		/// This is the main mixer method
		/// </summary>
		/********************************************************************/
		public override void Mixing(MixerInfo currentMixerInfo, int[][][] channelMap, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			// Loop through all the channels and mix the samples into the buffer
			for (int t = 0; t < virtualChannelCount; t++)
			{
				MixerChannelInfo channelInfo = mixerChannelInfo[t];
				MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

				if (channelInfo.Kick)
				{
					channelInfo.Current = ((long)channelSampleInfo.Sample.Start) << FracBits;
					channelInfo.Kick = false;
					channelInfo.Active = true;
				}

				if (channelInfo.Frequency == 0)
					channelInfo.Active = false;

				if (channelInfo.Active)
				{
					channelInfo.Increment = ((long)channelInfo.Frequency << FracBits) / mixerFrequency;

					if ((channelSampleInfo.Flags & SampleFlag.Reverse) != 0)
						channelInfo.Increment = -channelInfo.Increment;

					if ((channelInfo.Flags & MixerChannelFlag.ChangePosition) != 0)
					{
						long newPosition;

						if (channelInfo.RelativePosition)
							newPosition = (channelInfo.Current >> FracBits) + channelInfo.NewPosition;
						else
							newPosition = channelInfo.NewPosition;

						if ((newPosition >= 0) && (newPosition < (channelSampleInfo.Loop != null ? (channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) : (channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length))))
							channelInfo.Current = newPosition << FracBits;

						channelInfo.Flags &= ~MixerChannelFlag.ChangePosition;
					}

					int vol = channelInfo.Enabled ? channelInfo.Volume : 0;

					Array.Copy(channelInfo.PanningVolume, channelInfo.OldPanningVolume, channelInfo.PanningVolume.Length);

					int frontLeftSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontLeft];
					int frontRightSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontRight];

					if (channelInfo.Panning != (int)ChannelPanningType.Surround)
					{
						// Stereo, calculate the volume with panning
						int pan = (((channelInfo.Panning - 128) * stereoSeparation) / 128) + 128;

						channelInfo.PanningVolume[frontLeftSpeaker] = (vol * ((int)ChannelPanningType.Right - pan)) >> 8;
						channelInfo.PanningVolume[frontRightSpeaker] = (vol * pan) >> 8;
					}
					else
					{
						// Surround
						vol /= 2;

						if (currentMixerInfo.SurroundMode == SurroundMode.DolbyProLogic)
							channelInfo.PanningVolume[frontLeftSpeaker] = channelInfo.PanningVolume[frontRightSpeaker] = vol;
						else
						{
							channelInfo.PanningVolume[frontLeftSpeaker] = 0;
							channelInfo.PanningVolume[frontRightSpeaker] = 0;

							if (playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackCenter, out int backCenterSpeaker))
							{
								channelInfo.PanningVolume[backCenterSpeaker] = vol;
							}
							else if (playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackLeft, out int backLeftSpeaker) && playerSpeakerToChannelMap.TryGetValue(SpeakerFlag.BackRight, out int backRightSpeaker))
							{
								channelInfo.PanningVolume[backLeftSpeaker] = vol;
								channelInfo.PanningVolume[backRightSpeaker] = vol;
							}
							else
							{
								channelInfo.PanningVolume[frontLeftSpeaker] = vol;
								channelInfo.PanningVolume[frontRightSpeaker] = vol;
							}
						}
					}

					AddChannel(currentMixerInfo, channelInfo, channelMap[t], offsetInFrames, todoInFrames, playerSpeakerToChannelMap);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Convert the mixing buffers to 32 bit
		/// </summary>
		/********************************************************************/
		public override void ConvertMixedData(int[] buffer, int todoInFrames)
		{
			MixConvertTo32(buffer, todoInFrames);
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Mix a channel into the buffer
		/// </summary>
		/********************************************************************/
		private void AddChannel(MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, int[][] mixingBuffers, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			// todoInFrames at this point is actually the same as todoInSamples, since it works on the
			// sample to be mixed into the buf[] and the sample is in mono

			MixerChannelSampleInfo channelSampleInfo = channelInfo.SampleInfo;

			Array sampleData = channelSampleInfo.Sample.SampleData;

			if (sampleData == null)
			{
				channelInfo.Current = 0;
				channelInfo.Active = false;
				return;
			}

			// The current size of the playing sample in fixed point
			long idxEnd = channelSampleInfo.Sample.Length != 0 ? ((long)(channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length) << FracBits) - 1 : 0;

			long idxLoopStart = 0, idxLoopEnd = 0;

			if (channelSampleInfo.Loop != null)
			{
				// The loop start position in fixed point
				idxLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;

				// The loop end position in fixed point
				idxLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;
			}

			// Update the 'current' index so the sample loops, or
			// stops playing if it reached the end of the sample
			while (todoInFrames > 0)
			{
				if ((channelSampleInfo.Flags & SampleFlag.Reverse) != 0)
				{
					// The sampling is playing in reverse
					if ((channelSampleInfo.Loop != null) && (channelInfo.Current < idxLoopStart))
					{
						// The sample is looping, and has reached the loop start index
						if ((channelSampleInfo.Flags & SampleFlag.Bidi) != 0)
						{
							// Sample is doing bidirectional loops, so 'bounce'
							// the current index against the idxLoopStart
							channelInfo.Current = idxLoopStart + (idxLoopStart - channelInfo.Current);
							channelInfo.Increment = -channelInfo.Increment;
							channelSampleInfo.Flags &= ~SampleFlag.Reverse;
						}
						else
						{
							// Normal backwards looping, so set the
							// current position to loopEnd index
							channelInfo.Current = idxLoopEnd - (idxLoopStart - channelInfo.Current);
						}
					}
					else
					{
						// The sample is not looping, so check if it reached index 0
						if (channelInfo.Current < 0)
						{
							// Playing index reached 0, so stop playing this sample
							channelInfo.Current = 0;
							channelInfo.Active = false;
							break;
						}
					}
				}
				else
				{
					void SetNewSample()
					{
						channelInfo.SampleInfo = channelInfo.NewSampleInfo;
						channelInfo.NewSampleInfo = null;

						channelSampleInfo = channelInfo.SampleInfo;
						channelInfo.Current = (long)channelSampleInfo.Sample.Start << FracBits;
						idxEnd = channelSampleInfo.Sample.Length != 0 ? ((long)(channelSampleInfo.Sample.Start + channelSampleInfo.Sample.Length) << FracBits) - 1 : 0;

						if (channelSampleInfo.Loop != null)
						{
							idxLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;
							idxLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;
						}
						else
						{
							idxLoopStart = 0;
							idxLoopEnd = 0;
						}

						sampleData = channelSampleInfo.Sample.SampleData;
					}

					bool HandleInterrupt()
					{
						if (channelInfo.Interrupt == null)
							return false;

						InterruptResult result = channelInfo.Interrupt();
						if (result != null)
						{
							channelSampleInfo.Sample.SampleData = result.NewSampleAddress;
							channelSampleInfo.Sample.Start = result.StartOffset;
							channelSampleInfo.Sample.Length = result.Length;

							sampleData = result.NewSampleAddress;
							channelInfo.Current = (long)result.StartOffset << FracBits;
							idxEnd = result.Length != 0 ? ((long)(result.StartOffset + result.Length) << FracBits) - 1 : 0;

							long maxIdx = ((long)sampleData.Length << FracBits) - 1;
							if (idxEnd > maxIdx)
								idxEnd = maxIdx;

							idxLoopStart = channelInfo.Current;
							idxLoopEnd = idxEnd;
						}
						else
						{
							// Stop playing this sample
							channelInfo.Current = 0;
							channelInfo.Active = false;
						}

						return true;
					}

					// The sample is playing forward
					if (channelSampleInfo.Loop != null)
					{
						if (channelInfo.Current >= idxLoopEnd)
						{
							if (channelInfo.NewSampleInfo != null)
								SetNewSample();
							else if (!HandleInterrupt())
							{
								// Loop sample
								//
								// Copy the loop address
								sampleData = channelSampleInfo.Loop.SampleData;

								// Recalculate loop indexes
								long idxNewLoopStart = (long)channelSampleInfo.Loop.Start << FracBits;
								long idxNewLoopEnd = channelSampleInfo.Loop.Length != 0 ? ((long)(channelSampleInfo.Loop.Start + channelSampleInfo.Loop.Length) << FracBits) - 1 : 0;

								// The sample is looping, so check if it reached the loopEnd index
								if ((channelInfo.SampleInfo.Flags & SampleFlag.Bidi) != 0)
								{
									// Sample is doing bidirectional loops, so 'bounce'
									// the current index against the idxLoopEnd
									channelInfo.Current = idxNewLoopEnd - (channelInfo.Current - idxLoopEnd);
									channelInfo.Increment = -channelInfo.Increment;
									channelSampleInfo.Flags |= SampleFlag.Reverse;
								}
								else
								{
									// Normal looping, so set the
									// current position to loopEnd index
									channelInfo.Current = idxNewLoopStart + (channelInfo.Current - idxLoopEnd);
								}

								idxLoopStart = idxNewLoopStart;
								idxLoopEnd = idxNewLoopEnd;
							}
						}
					}
					else
					{
						// Sample is not looping, so check if it reached the last position
						if (channelInfo.Current >= idxEnd)
						{
							if (channelInfo.NewSampleInfo != null)
								SetNewSample();
							else if (!HandleInterrupt())
							{
								// Stop playing this sample
								channelInfo.Current = 0;
								channelInfo.Active = false;
								break;
							}
						}
					}
				}

				long end = (channelSampleInfo.Flags & SampleFlag.Reverse) != 0 ? channelSampleInfo.Loop != null ? idxLoopStart : 0 :
							channelSampleInfo.Loop != null ? idxLoopEnd : idxEnd;

				// If the sample is not blocked
				int done;

				if (((channelInfo.Increment > 0) && (channelInfo.Current >= end)) || ((channelInfo.Increment < 0) && (channelInfo.Current <= end)) || (channelInfo.Increment == 0))
					done = 0;
				else
				{
					done = Math.Min((int)(((end - channelInfo.Current) / channelInfo.Increment) + 1), todoInFrames);
					if (done < 0)
						done = 0;
				}

				if (done == 0)
				{
					channelInfo.Active = false;
					break;
				}

				long endPos = channelInfo.Current + (done * channelInfo.Increment);

				if (channelInfo.Volume != 0)
				{
					long newCurrent = endPos;
					int rampVolume = channelInfo.RampVolume;

					levelSum = 0;

					int frontLeftSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontLeft];
					int frontRightSpeaker = playerSpeakerToChannelMap[SpeakerFlag.FrontRight];

					if ((channelSampleInfo.Flags & SampleFlag.Stereo) != 0)
					{
						// Left channel
						if (channelInfo.PanningVolume[frontLeftSpeaker] != 0)
							newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 2, channelInfo.PanningVolume[frontLeftSpeaker], channelInfo.OldPanningVolume[frontLeftSpeaker], ref rampVolume, mixingBuffers[frontLeftSpeaker], offsetInFrames, done);

						// Right channel
						if (channelInfo.PanningVolume[frontRightSpeaker] != 0)
						{
							rampVolume = channelInfo.RampVolume;
							newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 1, 2, channelInfo.PanningVolume[frontRightSpeaker], channelInfo.OldPanningVolume[frontRightSpeaker], ref rampVolume, mixingBuffers[frontRightSpeaker], offsetInFrames, done);
						}
					}
					else
					{
						if ((channelInfo.Panning == (int)ChannelPanningType.Surround) && (currentMixerInfo.SurroundMode == SurroundMode.DolbyProLogic))
						{
							// Mix the same sample into both front channels, but with negative volume on right channel
							// to encode it as Dolby Pro Logic surround
							for (int i = 0; i < mixingBuffers.Length; i++)
							{
								if (channelInfo.PanningVolume[i] != 0)
								{
									rampVolume = channelInfo.RampVolume;

									if (i == frontRightSpeaker)
										newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, -channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done);
									else
										newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done);
								}
							}
						}
						else
						{
							for (int i = 0; i < mixingBuffers.Length; i++)
							{
								if (channelInfo.PanningVolume[i] != 0)
								{
									rampVolume = channelInfo.RampVolume;
									newCurrent = MixSample(currentMixerInfo, channelInfo, sampleData, 0, 1, channelInfo.PanningVolume[i], channelInfo.OldPanningVolume[i], ref rampVolume, mixingBuffers[i], offsetInFrames, done);
								}
							}
						}
					}

					channelInfo.RampVolume = rampVolume;
					channelInfo.Current = newCurrent;
					channelInfo.LevelSum += levelSum;
				}
				else
				{
					// Update the sample position
					channelInfo.Current = endPos;
				}

				todoInFrames -= done;
				offsetInFrames += done;
			}
		}
		#endregion

		#region Real mixing methods
		/********************************************************************/
		/// <summary>
		/// Mix the given sample into the output buffers
		/// </summary>
		/********************************************************************/
		private long MixSample(MixerInfo currentMixerInfo, MixerChannelInfo channelInfo, Array sampleData, uint sampleStartOffset, int sampleStep, int volume, int oldVolume, ref int rampVolume, int[] mixingBuffer, int offsetInFrames, int todoInFrames)
		{
			channelInfo.LevelFrames += todoInFrames;

			// Check to see if we need to make interpolation on the mixing
			if (currentMixerInfo.InterpolationMode == InterpolationMode.Always)
			{
				if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
				{
					Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

					return Mix16Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume);
				}
				else
				{
					// 8 bit input sample to be mixed
					Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

					return Mix8Interpolation(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume, oldVolume, ref rampVolume);
				}
			}

			// No interpolation
			if ((channelInfo.SampleInfo.Flags & SampleFlag._16Bits) != 0)
			{
				// 16 bit input sample to be mixed
				Span<short> source = SampleHelper.ConvertSampleTypeTo16Bit(sampleData, sampleStartOffset);

				return Mix16Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume);
			}
			else
			{
				// 8 bit input sample to be mixed
				Span<sbyte> source = SampleHelper.ConvertSampleTypeTo8Bit(sampleData, sampleStartOffset);

				return Mix8Normal(source, sampleStep, mixingBuffer, offsetInFrames, channelInfo.Current, channelInfo.Increment, todoInFrames, volume);
			}
		}

		#region 8 bit sample
		/********************************************************************/
		/// <summary>
		/// Mixes an 8 bit sample into the output buffer
		/// </summary>
		/********************************************************************/
		private long Mix8Normal(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume)
		{
			int len = source.Length;

			while (todoInFrames-- != 0)
			{
				long idx = (index >> FracBits) * sampleStep;
				if (idx >= len)
					break;

				int sample = source[(int)idx] << 8;
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}



		/********************************************************************/
		/// <summary>
		/// Mixes an 8 bit sample into the output buffer with interpolation
		/// </summary>
		/********************************************************************/
		private long Mix8Interpolation(Span<sbyte> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume)
		{
			int len = source.Length;

			if (rampVolume != 0)
			{
				oldVolume -= volume;

				while (todoInFrames-- != 0)
				{
					int idx = (int)((index >> FracBits) * sampleStep);
					if (idx >= len)
						break;

					long a = (long)source[idx] << 8;
					long b = idx + sampleStep >= source.Length ? a : (long)source[idx + sampleStep] << 8;

					int sample = (int)(a + ((b - a) * (index & FracMask) >> FracBits));
					index += increment;

					dest[offsetInFrames++] += ((volume << ClickShift) + oldVolume * rampVolume) * sample >> ClickShift;
					levelSum += sample * sample;

					if (--rampVolume == 0)
						break;
				}

				if (todoInFrames < 0)
					return index;
			}

			while (todoInFrames-- != 0)
			{
				int idx = (int)((index >> FracBits) * sampleStep);
				if (idx >= len)
					break;

				long a = (long)source[idx] << 8;
				long b = idx + sampleStep >= source.Length ? a : (long)source[idx + sampleStep] << 8;

				int sample = (int)(a + ((b - a) * (index & FracMask) >> FracBits));
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}
		#endregion

		#region 16 bit sample
		/********************************************************************/
		/// <summary>
		/// Mixes a 16 bit sample into the output buffer
		/// </summary>
		/********************************************************************/
		private long Mix16Normal(Span<short> source, int sampleStep, int[] dest, int offsetInFrames, long index, long increment, int todoInFrames, int volume)
		{
			int len = source.Length;

			while (todoInFrames-- != 0)
			{
				long idx = (index >> FracBits) * sampleStep;
				if (idx >= len)
					break;

				int sample = source[(int)idx];
				index += increment;

				dest[offsetInFrames++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}



		/********************************************************************/
		/// <summary>
		/// Mixes a 16 bit sample into the output buffer with interpolation
		/// </summary>
		/********************************************************************/
		private long Mix16Interpolation(Span<short> source, int sampleStep, int[] dest, int offsetInSamples, long index, long increment, int todoInFrames, int volume, int oldVolume, ref int rampVolume)
		{
			int len = source.Length;

			if (rampVolume != 0)
			{
				oldVolume -= volume;

				while (todoInFrames-- != 0)
				{
					int idx = (int)((index >> FracBits) * sampleStep);
					if (idx >= len)
						break;

					long a = source[idx];
					long b = idx + sampleStep >= len ? a : source[idx + sampleStep];

					int sample = (int)(a + ((b - a) * (index & FracMask) >> FracBits));
					index += increment;

					dest[offsetInSamples++] += ((volume << ClickShift) + oldVolume * rampVolume) * sample >> ClickShift;
					levelSum += sample * sample;

					if (--rampVolume == 0)
						break;
				}

				if (todoInFrames < 0)
					return index;
			}

			while (todoInFrames-- != 0)
			{
				int idx = (int)((index >> FracBits) * sampleStep);
				if (idx >= len)
					break;

				long a = source[idx];
				long b = idx + sampleStep >= len ? a : source[idx + sampleStep];

				int sample = (int)(a + ((b - a) * (index & FracMask) >> FracBits));
				index += increment;

				dest[offsetInSamples++] += volume * sample;
				levelSum += sample * sample;
			}

			return index;
		}
		#endregion

		#endregion

		#region Conversion methods
		private const int MixBitShift = 7;

		/********************************************************************/
		/// <summary>
		/// Converts the mixed data to 32 bit in same buffer
		/// </summary>
		/********************************************************************/
		private void MixConvertTo32(int[] buffer, int todoInFrames)
		{
			long x1, x2, x3, x4;

			int offset = 0;
			int remain = todoInFrames & 3;

			for (todoInFrames >>= 2; todoInFrames != 0; todoInFrames--)
			{
				x1 = (long)buffer[offset] << MixBitShift;
				x2 = (long)buffer[offset + 1] << MixBitShift;
				x3 = (long)buffer[offset + 2] << MixBitShift;
				x4 = (long)buffer[offset + 3] << MixBitShift;

				x1 = (x1 >= 2147483647) ? 2147483647 - 1 : (x1 < -2147483647) ? -2147483647 : x1;
				x2 = (x2 >= 2147483647) ? 2147483647 - 1 : (x2 < -2147483647) ? -2147483647 : x2;
				x3 = (x3 >= 2147483647) ? 2147483647 - 1 : (x3 < -2147483647) ? -2147483647 : x3;
				x4 = (x4 >= 2147483647) ? 2147483647 - 1 : (x4 < -2147483647) ? -2147483647 : x4;

				buffer[offset] = (int)x1;
				buffer[offset + 1] = (int)x2;
				buffer[offset + 2] = (int)x3;
				buffer[offset + 3] = (int)x4;

				offset += 4;
			}

			while (remain-- != 0)
			{
				x1 = (long)buffer[offset] << MixBitShift;
				x1 = (x1 >= 2147483647) ? 2147483647 - 1 : (x1 < -2147483647) ? -2147483647 : x1;
				buffer[offset++] = (int)x1;
			}
		}
		#endregion
	}
}
