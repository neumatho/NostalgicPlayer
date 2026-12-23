/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker
{
	internal partial class SynTrackerWorker
	{
		/********************************************************************/
		/// <summary>
		/// This is the main player method
		/// </summary>
		/********************************************************************/
		private void PlayModule()
		{
			playingInfo.SpeedCounter++;

			if (playingInfo.SpeedCounter == playingInfo.Speed)
			{
				playingInfo.SpeedCounter = 0;

				if (playingInfo.Break != -1)
				{
					if (playingInfo.Break < playingInfo.LastPosition)
						endReached = true;

					playingInfo.LastPosition = playingInfo.Position;
					playingInfo.Position = (ushort)playingInfo.Break;
					playingInfo.TrackPosition = 0;
					playingInfo.Break = -1;
				}

				for (int i = 0; i < 4; i++)
					GetNote(positionLists[i], voices[i], VirtualChannels.ModuleChannels[i]);

				playingInfo.TrackPosition++;

				if (playingInfo.TrackPosition == 32)
				{
					playingInfo.TrackPosition = 0;

					playingInfo.LastPosition = playingInfo.Position;
					playingInfo.Position++;

					if (playingInfo.Position == maxPos)
					{
						playingInfo.Position = 0;

						if (playingInfo.Break == -1)
							endReached = true;
					}

					MarkPositionAsVisited(playingInfo.Position);

					ShowPosition();
					ShowTracks();
				}
			}

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voice = voices[i];
				IModuleChannel channel = VirtualChannels.ModuleChannels[i];

				DoArpeggio(voice);
				DoVibrato(voice, channel);
				DoStutter(voice);

				ushort volume = DoVolumeEnvelope(voice);
				channel.SetAmigaVolume((ushort)(volume & 0x3f));

				DoSmooth(voice);
				DoMix(voice);

				if (MemoryMarshal.TryGetArray(voice.SampleData, out ArraySegment<sbyte> segment))
				{
					if (voice.SampleLength != 0)
					{
						if (voice.RetrigSample)
							channel.PlaySample((short)(voice.OldInstrumentNumber - 1), segment.Array, (uint)(segment.Offset + voice.SampleStart), voice.SampleLength * 2U);
						else
							channel.SetSample(segment.Array, (uint)(segment.Offset + voice.SampleStart), voice.SampleLength * 2U);

						// Always set loop on synthesis instruments
						if (voice.Instrument != null)
							channel.SetLoop((uint)(segment.Offset + voice.SampleStart), voice.SampleLength * 2U);

						voice.SampleLength = 0;
					}

					// Set sample loop if needed
					if (voice.LoopLength != 0)
						channel.SetLoop((uint)(segment.Offset + voice.LoopStart), voice.LoopLength * 2U);
				}

				// Copy edit buffers into play buffers
				Array.Copy(voice.WaveBuffer, voice.RealWave, 32);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Get the next track line
		/// </summary>
		/********************************************************************/
		private void GetNote(SinglePositionInfo[] positionList, VoiceInfo voice, IModuleChannel channel)
		{
			SinglePositionInfo positionInfo = positionList[playingInfo.Position];

			sbyte transpose = positionInfo.Transpose;

			voice.TrackNumber = positionInfo.TrackNumber;
			TrackLine trackLine = tracks[positionInfo.TrackNumber][playingInfo.TrackPosition];

			if ((sbyte)trackLine.Instrument < 0x40)
			{
				byte note = trackLine.Note;
				if (note != 0)
				{
					int newNote = note + transpose - 1;
					if (newNote < 0)
						newNote = 0;

					voice.ActiveNote = (ushort)newNote;

					ushort period = newNote >= Tables.Periods.Length ? Tables.Periods[^1] : Tables.Periods[newNote];
					voice.ArpeggioPeriod1 = voice.ArpeggioPeriod2 = voice.ArpeggioPeriod3 = period;
					voice.OldArpeggio = period;

					voice.SlidePeriod = 0;
					voice.ActivePortamento = 0;

					if (trackLine.Instrument == 0)
						NewInstrument(voice.OldInstrumentNumber, voice, channel);
					else if (trackLine.Instrument != 0xff)
					{
						if (trackLine.Instrument >= 0x40)
							FutMix(trackLine, voice);
						else if (trackLine.Instrument <= 0x20)
						{
							voice.VibratoWaveform = Tables.Vibrato;
							voice.VibratoOffset = 0;
							voice.VibratoPercent = 0;
							voice.OldInstrumentNumber = trackLine.Instrument;

							NewInstrument(trackLine.Instrument, voice, channel);
						}
					}
				}
			}
			else
				FutMix(trackLine, voice);

			ParseEffects(trackLine, voice);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void FutMix(TrackLine trackLine, VoiceInfo voice)
		{
			if (trackLine.Instrument <= 0x4f)
			{
				int instNum = trackLine.Instrument - 0x40;
				Instrument instr = (Instrument)samples[instNum];

				voice.VolumeEnvelope = instr.VolumeEnvelope;
				voice.Instrument = instr;
				voice.SynthMode = true;
				voice.SampleData = voice.RealWave;
				voice.SampleStart = 0;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void NewInstrument(byte instrNum, VoiceInfo voice, IModuleChannel channel)
		{
			instrNum--;

			if (instrNum < 16)
			{
				// Synth instrument
				voice.RetrigSample = true;

				Instrument instr = (Instrument)samples[instrNum];

				voice.SampleData = voice.RealWave;
				voice.SampleStart = 0;
				voice.SynthMode = true;
				voice.SampleLength = instr.Length;
				voice.LoopLength = 0;
				voice.MaxVolume = instr.Volume;
				voice.CurrentVolume = (ushort)((voice.MaxVolume * 63) / 64);

				voice.VolumeEnvelope = instr.VolumeEnvelope;
				voice.Instrument = instr;

				voice.VibratoSpeed = (ushort)((instr.Vibrato & 0xf0) >> 4);
				voice.VibratoPercent = (ushort)(instr.Vibrato & 0x0f);
				voice.VibratoWaveform = new Memory<sbyte>(allSamples, instr.VibratoWaveformIndex * 64, 32);

				voice.MixDirection = 1;
				voice.MixOffset = instr.MixStartPosition;
				voice.MixSpeed = instr.MixSpeed;
				voice.MixCount = instr.MixSpeed;

				if (voice.MixCount != 0)
					voice.MixCount--;

				voice.VolumeEnvelopeStep = 0;
				voice.SmoothStep = 0;
			}
			else
			{
				// Sample instrument
				voice.RetrigSample = true;

				Sample sample = samples[instrNum];

				if (sample.Length != 0)
				{
					voice.SampleLength = sample.Length;
					voice.SampleData = new Memory<sbyte>(allSamples, sample.SampleOffset, sample.Length * 2);
					voice.SampleStart = sample.SampleStart;
					voice.MaxVolume = sample.Volume;
					voice.CurrentVolume = (ushort)((voice.MaxVolume * 63) / 64);
					voice.LoopStart = sample.LoopStart;
					voice.LoopLength = sample.LoopLength;
				}
				else
					channel.Mute();

				voice.VolumeEnvelope = null;
				voice.Instrument = null;
				voice.VolumeEnvelopeStep = 4;

				voice.VibratoPercent = 0;
				voice.VibratoSpeed = 0;

				voice.SmoothStep = 4;

				voice.MixSpeed = 0;
			}

			voice.SubVolume = 0;
			voice.SmoothCount = 0;
			voice.VolumeEnvelopeCount = 0;
			voice.VolumeEnvelopePercent = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void DoSmooth(VoiceInfo voice)
		{
			bool oneMore;

			do
			{
				oneMore = false;

				if (voice.SmoothStep == 4)
					return;

				SmoothEnvelope envelope = voice.Instrument.SmoothEnvelope[voice.SmoothStep];

				if (voice.SmoothCount == envelope.Duration)
				{
					voice.SmoothCount = 0;
					voice.SmoothStep++;

					oneMore = true;
				}
				else
				{
					voice.SmoothCount++;

					short lastVal = (byte)voice.WaveBuffer[31];

					for (int i = 0; i < 32; i++)
					{
						short val = voice.WaveBuffer[i];
						short prod = (short)((short)(lastVal - val) * envelope.Factor);
						lastVal = (short)((prod >> 7) + val);
						voice.WaveBuffer[i] = (sbyte)lastVal;
					}
				}
			}
			while (oneMore);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void DoMix(VoiceInfo voice)
		{
			Instrument instr = voice.Instrument;

			if (instr == null)
				return;

			if (voice.MixSpeed == 0)
			{
				if (!voice.SynthMode)
					return;

				voice.SynthMode = false;
				new Span<sbyte>(allSamples, instr.SampleOffset, 32).CopyTo(voice.WaveBuffer);
				return;
			}

			voice.SynthMode = false;

			voice.MixCount = (byte)(voice.MixCount + 1);
			if ((sbyte)voice.MixCount > (sbyte)voice.MixSpeed)
			{
				voice.MixCount = 0;
				voice.MixOffset = (ushort)((voice.MixOffset + voice.MixDirection) & 31);

				if ((instr.MixStartPosition == voice.MixOffset) && (instr.MixMode < 0))
					voice.MixDirection = 1;
				else
				{
					if (instr.MixEndPosition == voice.MixOffset)
					{
						if (instr.MixMode < 0)
							voice.MixDirection = -1;
						else
							voice.MixOffset = (ushort)((voice.MixOffset + instr.MixMode) & 31);
					}
				}

				ushort offset = voice.MixOffset;

				Span<sbyte> waveform1 = new Span<sbyte>(allSamples, instr.SampleOffset, 32);
				Span<sbyte> waveform2 = new Span<sbyte>(allSamples, instr.MixWaveformIndex * 64, 32);

				for (int i = 0; i < 32; i++)
				{
					if (offset == 32)
						offset = 0;

					sbyte val1 = waveform1[i];
					sbyte val2 = waveform2[offset++];

					if (val2 >= 0)
						val1 = val2;

					voice.WaveBuffer[i] = val1;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private ushort DoVolumeEnvelope(VoiceInfo voice)
		{
			if (voice.VolumeEnvelope == null)
				return voice.CurrentVolume;

			bool oneMore;

			do
			{
				oneMore = false;

				if (voice.VolumeEnvelopeStep != 4)
				{
					VolumeEnvelope envelope = voice.VolumeEnvelope[voice.VolumeEnvelopeStep];

					if (envelope.Duration == voice.VolumeEnvelopeCount)
					{
						voice.VolumeEnvelopeCount = 0;
						voice.VolumeEnvelopeStep++;

						oneMore = true;
					}
					else
					{
						voice.VolumeEnvelopeCount++;

						int percent = voice.VolumeEnvelopePercent;
						byte val = envelope.Step;

						if ((voice.VolumeEnvelopeStep == 1) || (voice.VolumeEnvelopeStep == 3))
						{
							percent -= val;

							if (percent < 0)
								percent = 0;
						}
						else
						{
							percent += val;

							if (percent > 63)
								percent = 63;
						}

						voice.VolumeEnvelopePercent = (ushort)percent;
					}
				}
			}
			while (oneMore);

			return (ushort)(voice.CurrentVolume * (voice.VolumeEnvelopePercent & 0x3f) / 64);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void DoStutter(VoiceInfo voice)
		{
			int vol = voice.CurrentVolume - voice.SubVolume;

			if (vol < 0)
				vol = 0;

			voice.CurrentVolume = (ushort)vol;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void DoArpeggio(VoiceInfo voice)
		{
			voice.ArpeggioCount++;

			if (voice.ArpeggioCount == voice.ArpeggioSpeed)
			{
				voice.ArpeggioCount = 0;

				switch (voice.ArpeggioStep)
				{
					case 0:
					{
						voice.OldArpeggio = voice.ArpeggioPeriod1;
						voice.ArpeggioStep = 1;
						break;
					}

					case 1:
					{
						voice.OldArpeggio = voice.ArpeggioPeriod2;
						voice.ArpeggioStep = 2;
						break;
					}

					default:
					{
						voice.OldArpeggio = voice.ArpeggioPeriod3;
						voice.ArpeggioStep = 0;
						break;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void DoVibrato(VoiceInfo voice, IModuleChannel channel)
		{
			ushort period = voice.OldArpeggio;

			if (voice.VibratoPercent != 0)
			{
				int i;
				for (i = voice.ActiveNote; i < Tables.Periods.Length; i++)
				{
					if (period == Tables.Periods[i])
						break;
				}

				sbyte vibVal = voice.VibratoWaveform.Span[voice.VibratoOffset];

				if (vibVal >= 0)
				{
					ushort val = (ushort)((vibVal * voice.VibratoPercent) / 128);
					int index = i + 1 < Tables.Periods.Length ? i + 1 : Tables.Periods.Length - 1;
					ushort delta = (ushort)(period - Tables.Periods[index]);
					ushort per = (ushort)((delta * val) / 32);
					period -= per;
				}
				else
				{
					ushort val = (ushort)((-vibVal * voice.VibratoPercent) / 128);
					int index = i - 1 >= 0 ? i - 1 : 0;
					ushort delta = (ushort)(Tables.Periods[index] - period);
					ushort per = (ushort)((delta * val) / 32);
					period += per;
				}

				voice.VibratoOffset += voice.VibratoSpeed;
				voice.VibratoOffset &= 0x1f;
			}

			voice.ActivePortamento = (ushort)(voice.ActivePortamento + voice.SlidePeriod);
			period += voice.ActivePortamento;

			channel.SetAmigaPeriod(period);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ParseEffects(TrackLine trackLine, VoiceInfo voice)
		{
			byte arg = trackLine.EffectArg;

			switch ((char)trackLine.Effect)
			{
				// Arpeggio
				case 'A':
				{
					if (voice.ActiveNote != 0)
					{
						voice.ArpeggioPeriod2 = Tables.Periods[voice.ActiveNote + (arg & 0x0f)];
						voice.ArpeggioPeriod3 = Tables.Periods[voice.ActiveNote + ((arg & 0xf0) >> 4)];
					}

					break;
				}

				// Set volume
				case 'L':
				{
					voice.CurrentVolume = (ushort)((arg * voice.MaxVolume) / 64);
					break;
				}

				// Mix speed
				case 'M':
				{
					voice.MixSpeed = arg;
					break;
				}

				// Vibrato
				case 'V':
				{
					voice.VibratoSpeed = (ushort)((arg & 0xf0) >> 4);
					voice.VibratoPercent = (ushort)(arg & 0x0f);
					voice.VibratoWaveform = Tables.Vibrato;
					break;
				}

				// Amiga LED filter
				case 'F':
				{
					AmigaFilter = arg != 0;
					break;
				}

				// Song speed
				case 'S':
				{
					if (arg != 0)
					{
						playingInfo.Speed = arg;
						ShowSpeed();
					}

					break;
				}

				// Arpeggio speed
				case 'O':
				{
					if (arg != 0)
					{
						voice.ArpeggioSpeed = arg;
						voice.ArpeggioCount = 0;
					}

					break;
				}

				// Break
				case 'B':
				{
					if (arg == 0)
					{
						// Break to next position
						playingInfo.Break = (short)(playingInfo.Position + 1);

						if (playingInfo.Break >= maxPos)
						{
							playingInfo.Break = 0;
							endReached = true;
						}
					}
					else
					{
						// Break to specific position
						playingInfo.Break = arg;

						if (playingInfo.Break >= maxPos)
							playingInfo.Break = -1;
					}

					break;
				}

				// Pitch up
				case 'U':
				{
					int newPeriod = voice.ArpeggioPeriod3 - arg;
					if (newPeriod >= 57)
						voice.ActivePortamento -= arg;

					break;
				}

				// Pitch down
				case 'D':
				{
					int newPeriod = voice.ArpeggioPeriod1 + arg;
					if (newPeriod <= 6832)
						voice.ActivePortamento += arg;

					break;
				}

				// Volume fade
				case 'G':
				{
					if (trackLine.Instrument == 0)
						voice.CurrentVolume = (ushort)((63 * voice.MaxVolume) / 64);

					voice.SubVolume = (ushort)((arg * voice.MaxVolume) / 64);
					break;
				}

				// Portamento to the next note in track
				case 'E':
				{
					if (trackLine.Note != 0)
					{
						TrackLine[] lines = tracks[voice.TrackNumber];
						int lineNum = playingInfo.TrackPosition + 1;

						while (lineNum < 32)
						{
							if (lines[lineNum].Note != 0)
								break;

							lineNum++;
						}

						if (lineNum == 32)
							break;

						ushort period = Tables.Periods[lines[lineNum].Note + positionLists[voice.ChannelNumber][playingInfo.Position].Transpose - 1];
						int duration = (lineNum - playingInfo.TrackPosition) * playingInfo.Speed;

						if (voice.ArpeggioPeriod1 > period)
						{
							int deltaPeriod = voice.ArpeggioPeriod1 - period;
							voice.SlidePeriod = (short)(deltaPeriod / duration);

							if ((deltaPeriod % duration) != 0)
								voice.SlidePeriod++;

							voice.SlidePeriod = (short)-voice.SlidePeriod;
						}
						else
						{
							int deltaPeriod = period - voice.ArpeggioPeriod1;
							voice.SlidePeriod = (short)(deltaPeriod / duration);

							if ((deltaPeriod % duration) != 0)
								voice.SlidePeriod++;
						}
					}

					break;
				}
			}
		}
	}
}
