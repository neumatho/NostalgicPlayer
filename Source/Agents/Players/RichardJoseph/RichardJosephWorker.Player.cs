/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph
{
	internal partial class RichardJosephWorker
	{
		/********************************************************************/
		/// <summary>
		/// This is the main player method
		/// </summary>
		/********************************************************************/
		private void PlayModule()
		{
			byte speedFlag = (byte)(playingInfo.SpeedFlag & 3);

			if (speedFlag == 0)
			{
				playingInfo.HalfSpeed = !playingInfo.HalfSpeed;
				speedFlag = 1;
			}

			playingInfo.ExtraTick = (byte)(speedFlag - 1);

			for (int i = 0; i < 4; i++)
				PlayVoice(voices[i], VirtualChannels.PaulaChannels[i]);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PlayVoice(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			voiceInfo.PortamentoSet = false;

			if (voiceInfo.Enabled)
			{
				SetLoop(voiceInfo, channel);
				EnableDma(voiceInfo, channel);
				ParseNextTrackRow(voiceInfo, channel);
				RunVolumeEffects(voiceInfo, channel);
				RunPeriodEffects(voiceInfo, channel);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Normally, the loop is set at the same time when triggering the
		/// sample. But this player set the loop one tick later, which need
		/// to be simulated, else the Sensible World Of Soccer - Intro
		/// make some click noises
		/// </summary>
		/********************************************************************/
		private void SetLoop(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.SetLoop)
			{
				voiceInfo.SetLoop = false;

				uint start = voiceInfo.SampleStart + (voiceInfo.LoopStart * 2U);

				channel.SetAddress(-1, sampleData, start);
				channel.SetLength(voiceInfo.LoopLength);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void EnableDma(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.SetDma)
			{
				voiceInfo.SetDma = false;
				voiceInfo.SetLoop = true;

				channel.SetDma(true);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ParseNextTrackRow(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			for (int i = playingInfo.ExtraTick; i >= 0; i--)
			{
				if ((voiceInfo.Track == null) || playingInfo.HalfSpeed)
					return;

				voiceInfo.SpeedCounter--;
				if (voiceInfo.SpeedCounter == 0)
				{
					voiceInfo.RowCounter--;
					if (voiceInfo.RowCounter == 0)
					{
						bool oneMore;
						bool hasEndReached = false;

						do
						{
							byte trackValue = voiceInfo.Track[voiceInfo.TrackIndex++];

							if (trackValue >= 0x80)
								oneMore = DoTrackEffect(trackValue, voiceInfo, ref hasEndReached);
							else
							{
								ushort period = Tables.Periods[trackValue];
								SetNote(period, voiceInfo, channel);

								oneMore = false;
							}
						}
						while (oneMore);

						voiceInfo.RowCounter = voiceInfo.NoteLengthInRows;
					}

					voiceInfo.SpeedCounter = voiceInfo.Speed;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetNote(ushort period, VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			Sample sample = voiceInfo.Sample;
			if (sample == null)
				return;

			voiceInfo.BasicPeriod = period;
			voiceInfo.CurrentPeriod = period;

			if (!voiceInfo.PortamentoSet)
			{
				voiceInfo.PortamentoAccumulator = 0;
				voiceInfo.PortamentoCounter = 0;
			}

			Envelope envelope = envelopes[sample.EnvelopeNumber];
			voiceInfo.Envelope = envelope;

			voiceInfo.EnvelopeDestination = envelope.AttackValue;
			voiceInfo.EnvelopeDelta = (sbyte)(envelope.AttackValue - envelope.StartValue);
			voiceInfo.EnvelopeDuration = envelope.AttackDuration;
			voiceInfo.EnvelopeCounter = envelope.AttackDuration;
			voiceInfo.EnvelopeState = 2;

			channel.SetDma(false);

			uint start = voiceInfo.SampleStart + sample.SampleStart;
			ushort length = sample.SampleLength;

			// Some modules try to play samples outside the .ins file. If so, don't play anything
			if ((start < sampleData.Length) && ((start + (length * 2)) <= sampleData.Length))
			{
				// Clear the first 2 bytes of the sample data. The original player
				// do it and we need to do it too, else James Pond 3 make some
				// high pitch sounds
				sampleData[start] = 0;
				sampleData[start + 1] = 0;

				channel.SetAddress(voiceInfo.SampleNumber, sampleData, start);
				channel.SetLength(length);

				voiceInfo.SetDma = true;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private bool DoTrackEffect(byte trackValue, VoiceInfo voiceInfo, ref bool hasReachedEnd)
		{
			switch (trackValue)
			{
				// End of track
				case 0x80:
				{
					voiceInfo.NoteLengthInRows = 1;

					return ParseNextPosition(voiceInfo, ref hasReachedEnd);
				}

				// Key off
				case 0x81:
				{
					KeyOff(voiceInfo);
					return false;
				}

				// Change speed
				case 0x82:
				{
					voiceInfo.Speed = voiceInfo.Track[voiceInfo.TrackIndex++];
					break;
				}

				// Note length
				case 0x83:
				{
					voiceInfo.NoteLengthInRows = voiceInfo.Track[voiceInfo.TrackIndex++];
					break;
				}

				// Switch sample
				case 0x84:
				{
					byte sampleNumber = voiceInfo.Track[voiceInfo.TrackIndex++];
					if (sampleNumber != 0)
						SetSample(sampleNumber, voiceInfo);

					break;
				}

				// Set channel volume
				case 0x85:
				{
					voiceInfo.ChannelVolume = voiceInfo.Track[voiceInfo.TrackIndex++];
					voiceInfo.TrackIndex++;		// Skip extra byte
					break;
				}

				// Portamento
				case 0x86:
				{
					voiceInfo.PortamentoSet = true;
					voiceInfo.PortamentoCounter = voiceInfo.Track[voiceInfo.TrackIndex++];
					voiceInfo.PortamentoDelta = (voiceInfo.Track[voiceInfo.TrackIndex++] << 24) | (voiceInfo.Track[voiceInfo.TrackIndex++] << 16) | (voiceInfo.Track[voiceInfo.TrackIndex++] << 8) | voiceInfo.Track[voiceInfo.TrackIndex++];
					voiceInfo.PortamentoAccumulator = 0;
					break;
				}

				// Wait
				case 0x87:
					return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private bool ParseNextPosition(VoiceInfo voiceInfo, ref bool hasReachedEnd)
		{
			for (;;)
			{
				byte positionValue = voiceInfo.PositionList[voiceInfo.PositionListIndex++];

				if (positionValue == 0)
				{
					byte controlValue = voiceInfo.PositionList[voiceInfo.PositionListIndex];

					if (controlValue == 0)
					{
						OnEndReached(voiceInfo.ChannelNumber);

						voiceInfo.Enabled = false;
						return false;
					}

					if (controlValue >= 0x80)
					{
						byte newPositionListNumber = voiceInfo.PositionList[voiceInfo.PositionListIndex + 1];

						voiceInfo.PositionList = positionLists[newPositionListNumber];
						voiceInfo.PositionListIndex = 0;

						ShowPositionLengths();
					}
					else
					{
						voiceInfo.PositionListIndex -= controlValue;
						OnEndReached(voiceInfo.ChannelNumber);

						// In Crazy Football - Title there is an infinity loop, so check for this
						if (hasReachedEnd)
						{
							voiceInfo.Enabled = false;
							return false;
						}

						hasReachedEnd = true;
					}
				}
				else
				{
					voiceInfo.TrackNumber = positionValue;
					voiceInfo.Track = tracks[positionValue];
					voiceInfo.TrackIndex = 0;

					ShowPositions();
					ShowTracks();

					return true;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void KeyOff(VoiceInfo voiceInfo)
		{
			Envelope envelope = voiceInfo.Envelope;

			if (envelope == null)
				return;

			voiceInfo.EnvelopeDestination = 0;
			voiceInfo.EnvelopeDelta = (sbyte)-voiceInfo.CurrentEnvelopeValue;
			voiceInfo.EnvelopeDuration = envelope.ReleaseDuration;
			voiceInfo.EnvelopeCounter = envelope.ReleaseDuration;
			voiceInfo.EnvelopeState = -1;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetSample(byte sampleNumber, VoiceInfo voiceInfo)
		{
			if (sampleNumber == voiceInfo.SampleNumber)
				return;

			voiceInfo.SampleNumber = sampleNumber;

			if (sampleNumber >= samples.Length)
				sampleNumber = 0;

			Sample sample = samples[sampleNumber];

			voiceInfo.Sample = sample;
			voiceInfo.LoopStart = sample.LoopStart;
			voiceInfo.LoopLength = sample.LoopLength;
			voiceInfo.ChannelVolume = sample.Volume;
			voiceInfo.VibratoLoopStart = sample.VibratoLoopStart;
			voiceInfo.VibratoPosition = 0;
			voiceInfo.VibratoEndPosition = sample.VibratoLength * 2U;
			voiceInfo.TremoloLoopStart = sample.TremoloLoopStart;
			voiceInfo.TremoloPosition = 0;
			voiceInfo.TremoloEndPosition = sample.TremoloLength * 2U;

			voiceInfo.SampleStart = sample.SampleOffset;
			voiceInfo.VibratoStart = sample.VibratoTableOffset;
			voiceInfo.TremoloStart = sample.TremoloTableOffset;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunVolumeEffects(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			RunEnvelope(voiceInfo);
			RunTremolo(voiceInfo);
			SetVolume(voiceInfo, channel);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunEnvelope(VoiceInfo voiceInfo)
		{
			if (voiceInfo.EnvelopeState != 0)
			{
				short delta = voiceInfo.EnvelopeDelta;
				int left = voiceInfo.EnvelopeCounter * delta;

				if (voiceInfo.EnvelopeDuration != 0)
					left /= voiceInfo.EnvelopeDuration;
				else
					left = 0;

				voiceInfo.CurrentEnvelopeValue = (byte)(voiceInfo.EnvelopeDestination - left);

				voiceInfo.EnvelopeCounter--;
				if (voiceInfo.EnvelopeCounter == 0xff)	// -1
				{
					if (voiceInfo.EnvelopeState < 0)
					{
						voiceInfo.EnvelopeState = 0;
						return;
					}

					switch (voiceInfo.EnvelopeState)
					{
						case 1:
						{
							voiceInfo.EnvelopeState = 0;
							break;
						}

						case 2:
						{
							Envelope envelope = voiceInfo.Envelope;
							if (envelope != null)
							{
								voiceInfo.EnvelopeDestination = envelope.DecayValue;
								voiceInfo.EnvelopeDelta = (sbyte)(envelope.DecayValue - envelope.AttackValue);
								voiceInfo.EnvelopeDuration = envelope.DecayDuration;
								voiceInfo.EnvelopeCounter = envelope.DecayDuration;
								voiceInfo.EnvelopeState = 1;
							}

							break;
						}
					}
				}
			}

			voiceInfo.WorkVolume = voiceInfo.CurrentEnvelopeValue;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunTremolo(VoiceInfo voiceInfo)
		{
			if (voiceInfo.TremoloStart != 0)
			{
				short tremoloValue = sampleData[voiceInfo.TremoloStart + voiceInfo.TremoloPosition];
				voiceInfo.WorkVolume = (short)(voiceInfo.WorkVolume + ((tremoloValue * voiceInfo.WorkVolume) >> 7));

				voiceInfo.TremoloPosition++;
				if (voiceInfo.TremoloPosition == voiceInfo.TremoloEndPosition)
					voiceInfo.TremoloPosition = voiceInfo.TremoloLoopStart * 2U;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetVolume(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			voiceInfo.WorkVolume = (short)((voiceInfo.WorkVolume * voiceInfo.ChannelVolume) >> 6);

			short vol = voiceInfo.WorkVolume;
			if (vol > 64)
				vol = 64;
			else if (vol < 0)
				vol = 0;

			channel.SetVolume((ushort)vol);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunPeriodEffects(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			RunVibrato(voiceInfo);
			RunPortamento(voiceInfo);

			ushort period = (ushort)((voiceInfo.PortamentoAccumulator >> 16) + voiceInfo.CurrentPeriod);
			channel.SetPeriod(period);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunVibrato(VoiceInfo voiceInfo)
		{
			if (voiceInfo.VibratoStart != 0)
			{
				short vibratoValue = sampleData[voiceInfo.VibratoStart + voiceInfo.VibratoPosition];

				short accumulator = (short)-((vibratoValue * voiceInfo.BasicPeriod) >> 7);
				if (accumulator < 0)
					accumulator >>= 1;

				voiceInfo.CurrentPeriod = (ushort)(voiceInfo.BasicPeriod + accumulator);

				voiceInfo.VibratoPosition++;
				if (voiceInfo.VibratoPosition == voiceInfo.VibratoEndPosition)
					voiceInfo.VibratoPosition = voiceInfo.VibratoLoopStart * 2U;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void RunPortamento(VoiceInfo voiceInfo)
		{
			if (voiceInfo.PortamentoCounter != 0)
			{
				voiceInfo.PortamentoAccumulator += voiceInfo.PortamentoDelta;
				voiceInfo.PortamentoCounter--;
			}
		}
	}
}
