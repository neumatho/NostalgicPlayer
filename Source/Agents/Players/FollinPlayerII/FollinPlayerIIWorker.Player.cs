/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII
{
	internal partial class FollinPlayerIIWorker
	{
		/********************************************************************/
		/// <summary>
		/// This is the main player method
		/// </summary>
		/********************************************************************/
		private void PlayModule()
		{
			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = voices[i];
				IPaulaChannel channel = VirtualChannels.PaulaChannels[i];

				SetLoop(voiceInfo, channel);
				PlayVoice(voiceInfo, channel);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Set loop on sample if needed
		/// </summary>
		/********************************************************************/
		private void SetLoop(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.PendingLoop)
			{
				voiceInfo.PendingLoop = false;

				byte loopSample = (byte)(voiceInfo.SampleFlags & 0x3f);
				uint sampleOffset = subSongs[currentSong].Samples[loopSample];
				Sample sample = samples[sampleOffset];

				channel.SetAddress(sample.SampleNumber, sample.SampleData, 0);
				channel.SetLength((ushort)(sample.SampleData.Length / 2));
				channel.SetDma(true);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PlayVoice(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.Enabled)
			{
				if (voiceInfo.SampleNumber < 4)
					HandlePulseWaveform(voiceInfo);

				HandleEnvelope(voiceInfo, channel);
				HandlePeriod(voiceInfo, channel);

				voiceInfo.NoteTickCounter--;

				if (voiceInfo.NoteTickCounter == 1)
				{
					if ((voiceInfo.SampleFlags & 0x80) != 0)
						channel.SetDma(false);
				}
				else if (voiceInfo.NoteTickCounter == 0)
					ParseNextTrackRow(voiceInfo, channel);
			}
			else
				OnEndReached(voiceInfo.ChannelNumber);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandlePulseWaveform(VoiceInfo voiceInfo)
		{
			voiceInfo.PwmSpeedCounter--;
			if (voiceInfo.PwmSpeedCounter == 0)
			{
				voiceInfo.PwmSpeedCounter = voiceInfo.PwmSpeed;

				sbyte[] sampleData = voiceInfo.Sample.SampleData;
				byte position = voiceInfo.PwmPosition;

				if (voiceInfo.PwmDirection)
				{
					position--;

					if (position == 4)
						voiceInfo.PwmDirection = false;

					sampleData[position] = 0;
				}
				else
				{
					position++;

					if (position == 30)
						voiceInfo.PwmDirection = true;

					sampleData[position] = -128;
				}

				voiceInfo.PwmPosition = position;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandleEnvelope(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.EnvelopePhase == VoiceInfo.EnvelopeState.Attack)
			{
				voiceInfo.EnvelopeCounter--;
				if (voiceInfo.EnvelopeCounter == 0xff)
				{
					voiceInfo.EnvelopeCounter = voiceInfo.AttackSpeed;

					voiceInfo.EnvelopeVolume += voiceInfo.EnvelopeStepValue;
					if (voiceInfo.EnvelopeVolume >= 0x3f)
					{
						voiceInfo.EnvelopeVolume = 0x3f;	// TNE: Added this and change the above if to >=, so Ghouls 'n' Ghosts Level 1 works

						voiceInfo.EnvelopePhase = VoiceInfo.EnvelopeState.Decay;
						voiceInfo.EnvelopeCounter = voiceInfo.DecaySpeed;
					}
				}
			}
			else if (voiceInfo.EnvelopePhase == VoiceInfo.EnvelopeState.Decay)
			{
				voiceInfo.EnvelopeCounter--;
				if (voiceInfo.EnvelopeCounter == 0xff)
				{
					voiceInfo.EnvelopeCounter = voiceInfo.DecaySpeed;

					if (voiceInfo.EnvelopeVolume == voiceInfo.SustainLevel)
						voiceInfo.EnvelopePhase = VoiceInfo.EnvelopeState.Sustain;
					else
					{
						voiceInfo.EnvelopeVolume -= voiceInfo.EnvelopeStepValue;

						if ((sbyte)voiceInfo.EnvelopeVolume < 0)
						{
							voiceInfo.EnvelopeVolume = 0;	// TNE: Added this, so Sly Spy Tune 3 works
							voiceInfo.EnvelopePhase = VoiceInfo.EnvelopeState.Sustain;
						}
					}
				}
			}

			channel.SetVolume(voiceInfo.EnvelopeVolume);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandlePeriod(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if ((voiceInfo.VibratoSpeed != 0) && ((voiceInfo.VibratoSpeedCounter == 0) || (--voiceInfo.VibratoSpeedCounter == 0)))
				HandleVibrato(voiceInfo, channel);
			else
				HandleTrill(voiceInfo, channel);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandleVibrato(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if (voiceInfo.VibratoTrillDirection)
				voiceInfo.Period += voiceInfo.VibratoDepth;
			else
				voiceInfo.Period -= voiceInfo.VibratoDepth;

			channel.SetPeriod(voiceInfo.Period);

			voiceInfo.VibratoHalfPeriodSpeedCounter--;
			if (voiceInfo.VibratoHalfPeriodSpeedCounter == 0)
			{
				if (voiceInfo.VibratoHalfPeriodSpeed != 0)
				{
					voiceInfo.VibratoHalfPeriodSpeedCounter = (byte)(voiceInfo.VibratoHalfPeriodSpeed * 2);
					voiceInfo.VibratoTrillDirection = !voiceInfo.VibratoTrillDirection;
				}
			}

			HandlePortamento(voiceInfo, channel);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandleTrill(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if ((voiceInfo.TrillSpeedCounter != 0) && (--voiceInfo.TrillSpeedCounter == 0))
			{
				voiceInfo.VibratoTrillDirection = !voiceInfo.VibratoTrillDirection;

				if (voiceInfo.VibratoTrillDirection)
				{
					voiceInfo.Note += voiceInfo.TrillStepValue;
					voiceInfo.TrillSpeedCounter = voiceInfo.TrillSpeed1;
				}
				else
				{
					voiceInfo.Note -= voiceInfo.TrillStepValue;
					voiceInfo.TrillSpeedCounter = voiceInfo.TrillSpeed2;
				}

				voiceInfo.Period = Tables.Periods[voiceInfo.Note];
				channel.SetPeriod(voiceInfo.Period);
			}
			else
				HandlePortamento(voiceInfo, channel);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void HandlePortamento(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			if ((voiceInfo.PortamentoSpeed != 0) && (voiceInfo.Note != voiceInfo.PortamentoTargetNote))
			{
				byte note = voiceInfo.Note;

				if (note < voiceInfo.PortamentoTargetNote)
				{
					note += voiceInfo.PortamentoSpeed;

					if (note > voiceInfo.PortamentoTargetNote)
						note = voiceInfo.PortamentoTargetNote;
				}
				else
				{
					note -= voiceInfo.PortamentoSpeed;

					if (note < voiceInfo.PortamentoTargetNote)
						note = voiceInfo.PortamentoTargetNote;
				}

				voiceInfo.Note = note;

				voiceInfo.Period = Tables.Periods[voiceInfo.Note];
				channel.SetPeriod(voiceInfo.Period);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetSample(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			sbyte[] sampleData = voiceInfo.Sample.SampleData;

			channel.SetAddress(voiceInfo.SampleNumber, sampleData, 0);
			channel.SetLength((ushort)(sampleData.Length / 2));
			channel.SetDma(true);

			if ((voiceInfo.SampleFlags & 0x40) != 0)
				voiceInfo.PendingLoop = true;

			channel.SetPeriod(voiceInfo.Period);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ParseNextTrackRow(VoiceInfo voiceInfo, IPaulaChannel channel)
		{
			bool oneMore;

			do
			{
				if (voiceInfo.Stack.Count == 0)
				{
					TimeSpan? currentTime = GetCurrentTime();
					if (currentTime.HasValue && !trackTimes[currentSong, voiceInfo.ChannelNumber].ContainsKey(voiceInfo.TrackPosition))
						trackTimes[currentSong, voiceInfo.ChannelNumber][voiceInfo.TrackPosition] = currentTime.Value;
				}

				byte trackValue = voiceInfo.Track[voiceInfo.TrackPosition++];

				if ((trackValue == 0) || (trackValue >= 0x80))
				{
					oneMore = true;

					switch (trackValue & 0x7f)
					{
						// NOP
						case 0x00:
							break;

						// Set sample
						case 0x01:
						{
							voiceInfo.SampleNumber = voiceInfo.Track[voiceInfo.TrackPosition++];

							uint sampleOffset = subSongs[currentSong].Samples[voiceInfo.SampleNumber];
							voiceInfo.Sample = samples[sampleOffset];
							break;
						}

						// Gosub
						case 0x02:
						{
							byte arg1 = voiceInfo.Track[voiceInfo.TrackPosition++];

							if (arg1 == 0x88)	// Padding byte
								arg1 = voiceInfo.Track[voiceInfo.TrackPosition++];

							byte arg2 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg3 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg4 = voiceInfo.Track[voiceInfo.TrackPosition++];

							uint offset = (uint)((arg1 << 24) | (arg2 << 16) | (arg3 << 8) | arg4);

							voiceInfo.Stack.Push(new VoiceInfo.StackInfo
							{
								Track = voiceInfo.Track,
								TrackPosition = voiceInfo.TrackPosition
							});

							voiceInfo.Track = tracks[offset];
							voiceInfo.TrackPosition = 0;
							break;
						}

						// Return from gosub
						case 0x03:
						{
							VoiceInfo.StackInfo info = voiceInfo.Stack.Pop();

							voiceInfo.Track = info.Track;
							voiceInfo.TrackPosition = info.TrackPosition;
							break;
						}

						// Start loop
						case 0x04:
						{
							voiceInfo.LoopCounter = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.LoopStartPosition = voiceInfo.TrackPosition;
							break;
						}

						// Loop end
						case 0x05:
						{
							voiceInfo.LoopCounter--;
							if (voiceInfo.LoopCounter != 0)
								voiceInfo.TrackPosition = voiceInfo.LoopStartPosition;

							break;
						}

						// Define envelope
						case 0x06:
						{
							byte arg1 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg2 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg3 = voiceInfo.Track[voiceInfo.TrackPosition++];

							voiceInfo.EnvelopeStartVolume = (byte)((arg1 >> 4) << 2);
							voiceInfo.SustainLevel = (byte)((arg1 & 0x0f) << 2);
							voiceInfo.AttackSpeed = (byte)(arg2 >> 4);
							voiceInfo.DecaySpeed = (byte)(arg2 & 0x0f);
							voiceInfo.EnvelopeStartPhase = (VoiceInfo.EnvelopeState)arg3;
							break;
						}

						// Portamento speed
						case 0x07:
						{
							voiceInfo.PortamentoSpeed = voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Trill
						case 0x08:
						{
							voiceInfo.TrillStepValue = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.TrillSpeed1 = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.TrillSpeed2 = voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Vibrato
						case 0x09:
						{
							voiceInfo.VibratoSpeed = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.VibratoDepth = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.VibratoHalfPeriodSpeed = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.VibratoStartDirection = voiceInfo.Track[voiceInfo.TrackPosition++] != 0;
							break;
						}

						// Transpose
						case 0x0a:
						{
							voiceInfo.Transpose = (sbyte)voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Fixed duration
						case 0x0b:
						{
							voiceInfo.FixedNoteDuration = voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Enable/disable envelope
						case 0x0c:
						{
							voiceInfo.EnvelopeEnabled = voiceInfo.Track[voiceInfo.TrackPosition++] != 0;
							break;
						}

						// Sample flags
						case 0x0d:
						{
							voiceInfo.SampleFlags = voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Pulse waveform speed
						case 0x0e:
						{
							voiceInfo.PwmSpeed = voiceInfo.Track[voiceInfo.TrackPosition++];
							voiceInfo.PwmSpeedCounter = voiceInfo.PwmSpeed;
							voiceInfo.PwmDirection = false;
							voiceInfo.PwmPosition = 7;

							// Here the original player prepare a pulse waveform, but
							// writes in the header instead of the sample data. This
							// is probably a bug, but we will do the same so the sound
							// will be the same as the original. Since we don't have
							// the header (it is not used), we just don't do anything
							break;
						}

						// Stop channel
						case 0x0f:
						{
							voiceInfo.Enabled = false;
							channel.SetDma(false);

							OnEndReached(voiceInfo.ChannelNumber);

							if (HasEndReached)
								RestartSong();

							oneMore = false;
							break;
						}

						// Set envelope step value
						case 0x10:
						{
							voiceInfo.EnvelopeStepValue = voiceInfo.Track[voiceInfo.TrackPosition++];
							break;
						}

						// Ignore transpose
						case 0x11:
						{
							voiceInfo.IgnoreTranspose = true;
							break;
						}

						// Goto
						case 0x12:
						{
							byte arg1 = voiceInfo.Track[voiceInfo.TrackPosition++];

							if (arg1 == 0x88)	// Padding byte
								arg1 = voiceInfo.Track[voiceInfo.TrackPosition++];

							byte arg2 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg3 = voiceInfo.Track[voiceInfo.TrackPosition++];
							byte arg4 = voiceInfo.Track[voiceInfo.TrackPosition++];

							int offset = ((arg1 << 24) | (arg2 << 16) | (arg3 << 8) | arg4);

							if (offset <= 0)
							{
								voiceInfo.TrackPosition = -offset;

								voiceInfo.RestartTime = trackTimes[currentSong, voiceInfo.ChannelNumber][voiceInfo.TrackPosition];

								OnEndReached(voiceInfo.ChannelNumber);

								if (HasEndReached)
									SetRestartTime(voices.Select(x => x.RestartTime).Min()!.Value);
							}
							else
							{
								voiceInfo.Track = tracks[(uint)offset];
								voiceInfo.TrackPosition = 0;
							}

							break;
						}
					}
				}
				else
				{
					oneMore = false;

					sbyte transpose;

					if (voiceInfo.IgnoreTranspose)
					{
						voiceInfo.IgnoreTranspose = false;
						transpose = 0;
					}
					else
						transpose = voiceInfo.Transpose;

					byte note = (byte)(trackValue + transpose);

					if (voiceInfo.PortamentoSpeed != 0)
					{
						voiceInfo.PortamentoTargetNote = note;
						note = voiceInfo.Note;
					}

					voiceInfo.Note = note;
					voiceInfo.Period = Tables.Periods[note];

					SetSample(voiceInfo, channel);

					byte duration = voiceInfo.FixedNoteDuration;
					if (duration == 0)
						duration = voiceInfo.Track[voiceInfo.TrackPosition++];

					voiceInfo.NoteTickCounter = duration;

					voiceInfo.TrillSpeedCounter = voiceInfo.TrillSpeed1;

					if (voiceInfo.VibratoSpeed != 0)
					{
						voiceInfo.VibratoSpeedCounter = voiceInfo.VibratoSpeed;
						voiceInfo.VibratoHalfPeriodSpeedCounter = voiceInfo.VibratoHalfPeriodSpeed;
						voiceInfo.VibratoTrillDirection = voiceInfo.VibratoStartDirection;
					}
					else
						voiceInfo.VibratoTrillDirection = false;

					if (voiceInfo.EnvelopeEnabled)
					{
						voiceInfo.EnvelopePhase = voiceInfo.EnvelopeStartPhase;

						if (voiceInfo.EnvelopePhase == VoiceInfo.EnvelopeState.Attack)
							voiceInfo.EnvelopeCounter = voiceInfo.AttackSpeed;
						else
							voiceInfo.EnvelopeCounter = voiceInfo.DecaySpeed;

						voiceInfo.EnvelopeVolume = voiceInfo.EnvelopeStartVolume;
					}
				}
			}
			while (oneMore);
		}
	}
}
