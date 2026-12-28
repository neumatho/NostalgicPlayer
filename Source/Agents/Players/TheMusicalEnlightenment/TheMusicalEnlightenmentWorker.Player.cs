/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment
{
	internal partial class TheMusicalEnlightenmentWorker
	{
		private const ushort Eg_Attack = 0;
		private const ushort Eg_Decay = 1;
		private const ushort Eg_Release = 2;
		private const ushort Eg_Sustain = 3;

		private const ushort StartSample = 2;
		private const ushort LoopSample = 1;
		private const ushort KillSample = 0;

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

				if (voiceInfo.EnableDma)
				{
					channel.SetDma(true);
					voiceInfo.EnableDma = false;
				}
			}

			playingInfo.SpeedCounter--;
			if (playingInfo.SpeedCounter < 0)
			{
				playingInfo.SpeedCounter = currentSong.Speed;

				playingInfo.TrackCounter--;
				if (playingInfo.TrackCounter == 0)
					NewTrack();

				NewNotes();
			}

			TryNewFx();
			CalcFx();

			for (int i = 0; i < 4; i++)
			{
				if (currentSong.ActiveChannels[i])
				{
					VoiceInfo voiceInfo = voices[i];
					IPaulaChannel channel = VirtualChannels.PaulaChannels[i];

					if (voiceInfo.SampleData != null)
					{
						channel.SetAddress(voiceInfo.SampleNumber, voiceInfo.SampleData, voiceInfo.SampleStart);
						channel.SetLength(voiceInfo.SampleLength);
						channel.SetPeriod(voiceInfo.Period);
						channel.SetVolume(voiceInfo.Volume);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Handles the jump over tracks
		/// </summary>
		/********************************************************************/
		private void NewTrack()
		{
			playingInfo.TrackCounter = 32;

			playingInfo.CurrentPositionIndex++;
			if (playingInfo.CurrentPositionIndex == currentSong.EndPosition)
			{
				playingInfo.CurrentPositionIndex = currentSong.StartPosition;
				endReached = true;
			}

			ShowPosition();

			Position position = positionList[playingInfo.CurrentPositionIndex];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = voices[i];

				SinglePositionInfo positionInfo = position.PositionInfo[i];

				voiceInfo.TrackNumber = positionInfo.Track;
				voiceInfo.Track = tracks[positionInfo.Track];
				voiceInfo.TrackPosition = 0;

				voiceInfo.SampleTranspose = positionInfo.SampleTranspose;
				voiceInfo.NoteTranspose = positionInfo.NoteTranspose;
			}

			ShowTracks();
		}



		/********************************************************************/
		/// <summary>
		/// Handles the new notes, every time the speed counter reaches 0
		/// </summary>
		/********************************************************************/
		private void NewNotes()
		{
			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = voices[i];
				IPaulaChannel channel = VirtualChannels.PaulaChannels[i];

				TrackLine trackLine = voiceInfo.Track.Lines[voiceInfo.TrackPosition];
				voiceInfo.TrackPosition++;

				// Is it a superglide-dest?
				if (voiceInfo.NoUse)
				{
					voiceInfo.NoUse = false;
					continue;
				}

				int note = trackLine.Note & 127;
				if (note == 0)
					continue;

				if (note == 127)	// Voice off
				{
					if (currentSong.ActiveChannels[i])
						channel.SetDma(false);

					continue;
				}

				if (note == 126)	// Release
				{
					voiceInfo.EgPhase = Eg_Release;
					continue;
				}

				if (!trackLine.Flags.HasFlag(TrackFlag.NoNoteAdd))
					note += voiceInfo.NoteTranspose;

				note--;
				if (note < 0)
					continue;

				voiceInfo.BaseArpNote = (byte)note;
				voiceInfo.Vibrato.Source = GetPeriod(note);

				if (trackLine.Flags.HasFlag(TrackFlag.SimpleGlide))
					voiceInfo.SimpleGlideAdd = (sbyte)trackLine.FlagArgument;
				else
					voiceInfo.SimpleGlideAdd = 0;

				voiceInfo.DoArpeggio = 0;
				ushort arpArgument = trackLine.FlagArgument;

				if (trackLine.Flags.HasFlag(TrackFlag.SuperGlide))
				{
					TrackLine nextTrackLine = voiceInfo.TrackPosition < 32 ? voiceInfo.Track.Lines[voiceInfo.TrackPosition] : tracks[voiceInfo.TrackNumber + 1].Lines[0];
					int nextNote = nextTrackLine.Note & 127;

					if (!trackLine.Flags.HasFlag(TrackFlag.NoNoteAdd))
						nextNote += voiceInfo.NoteTranspose;

					nextNote--;
					if (nextNote < 0)
						voiceInfo.GlideCount = 0;
					else
					{
						voiceInfo.ToPeriod = GetPeriod(nextNote);
						voiceInfo.GlideCount = arpArgument + 1;
						voiceInfo.NoUse = true;
					}
				}
				else
				{
					if (trackLine.Flags.HasFlag(TrackFlag.Arpeggio))
					{
						voiceInfo.ArpOnce = (byte)(trackLine.Flags.HasFlag(TrackFlag.ArpOnce) ? 1 : 0);
						voiceInfo.ArpBlow = trackLine.Flags.HasFlag(TrackFlag.ArpBlow);

						Arpeggio arp = arpeggios[arpArgument];
						voiceInfo.Arpeggio = arp.Values;
						voiceInfo.ArpSpeed = arp.Speed;
						voiceInfo.ArpCount = (sbyte)(arp.Speed + 1);
						voiceInfo.ArpLength = (ushort)(arp.Length != 0 ? arp.Length : 8);
						voiceInfo.DoArpeggio = (byte)(voiceInfo.ArpLength - 1);
						voiceInfo.ArpAt = 0;

						// Some modules, e.g. C64 Conversation 02 and Happy Me have an arpeggio length bigger than 8,
						// so if that's the case, we merge the arpeggios
						if (voiceInfo.ArpLength > 8)
						{
							int leftToDo = voiceInfo.ArpLength - 8;

							do
							{
								arpArgument++;
								Arpeggio nextArp = arpeggios[arpArgument];

								voiceInfo.Arpeggio = [.. voiceInfo.Arpeggio, (sbyte)((nextArp.Length << 4) | nextArp.Speed), .. nextArp.Values];
								leftToDo -= 9;
							}
							while (leftToDo > 0);
						}
					}

					voiceInfo.GlideCount = 0;
				}

				if ((trackLine.Note & 0x80) == 0)
				{
					voiceInfo.EgPhase = Eg_Attack;
					voiceInfo.EgVolume = 0;
					voiceInfo.EgCount = 0;

					voiceInfo.SamplePhase = StartSample;

					int sample = trackLine.Sample;
					if (sample != 0)
					{
						sample--;

						if (!trackLine.Flags.HasFlag(TrackFlag.NoSampleAdd))
						{
							sample += voiceInfo.SampleTranspose;
							sample &= 0x1f;
						}

						voiceInfo.SampleNumber = (short)sample;
						voiceInfo.Sample = samples[sample];
					}

					if (currentSong.ActiveChannels[i])
					{
						voiceInfo.EnableDma = true;
						channel.SetDma(false);
					}

					if (trackLine.Fx != 0)
						voiceInfo.Fx = fxs[trackLine.Fx];
					else
						voiceInfo.Fx = voiceInfo.Sample.DefaultFx;

					voiceInfo.FxPosition = 0;

					voiceInfo.Vibrato.Level = 0;
					voiceInfo.Vibrato.Speed = 0;
					voiceInfo.Vibrato.Pointer = 0;
					voiceInfo.Tremolo.Level = 0;
					voiceInfo.Tremolo.Speed = 0;
					voiceInfo.Tremolo.Pointer = 0;
					voiceInfo.Special.Level = 0;
					voiceInfo.Special.Speed = 0;
					voiceInfo.Special.Pointer = 0;

					voiceInfo.WaitForFx = true;
					voiceInfo.FxCount = 0;
				}

				voiceInfo.BaseVolume = (sbyte)(byte)(voiceInfo.Sample.Volume + trackLine.VolumeTranspose);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Calculates all (new) DMA-values, every frame again
		/// </summary>
		/********************************************************************/
		private void CalcFx()
		{
			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = voices[i];
				IPaulaChannel channel = VirtualChannels.PaulaChannels[i];

				Sample sample = voiceInfo.Sample;

				voiceInfo.Vibrato.Source = (ushort)(voiceInfo.Vibrato.Source + voiceInfo.SimpleGlideAdd);

				if (voiceInfo.GlideCount != 0)
				{
					int add = (voiceInfo.ToPeriod - voiceInfo.Vibrato.Source) / voiceInfo.GlideCount;
					voiceInfo.Vibrato.Source = (ushort)(voiceInfo.Vibrato.Source + add);

					voiceInfo.GlideCount--;
				}
				else if (voiceInfo.DoArpeggio != 0)
				{
					int pos = voiceInfo.ArpAt;

					voiceInfo.ArpCount--;
					if (voiceInfo.ArpCount < 0)
					{
						pos++;
						voiceInfo.ArpAt = (ushort)(pos % voiceInfo.ArpLength);

						voiceInfo.ArpCount = (sbyte)voiceInfo.ArpSpeed;
						voiceInfo.DoArpeggio -= voiceInfo.ArpOnce;

						if (voiceInfo.ArpBlow)
						{
							voiceInfo.SamplePhase = StartSample;
							voiceInfo.EgPhase = 0;
							voiceInfo.EgCount = 0;
							voiceInfo.EgVolume = 0;

							if (currentSong.ActiveChannels[i])
							{
								voiceInfo.EnableDma = true;
								channel.SetDma(false);
							}
						}
					}

					voiceInfo.Vibrato.Source = GetPeriod(voiceInfo.BaseArpNote + voiceInfo.Arpeggio[voiceInfo.ArpAt]);
				}

				CalcFxData(ref voiceInfo.Vibrato, 7);

				short period = (short)voiceInfo.Vibrato.Destination;
				if (period < 113)
					period = 113;

				voiceInfo.Period = (ushort)period;

				if (voiceInfo.EgCount != 0)
				{
					int add = (voiceInfo.EgToVolume - voiceInfo.EgVolume) / voiceInfo.EgCount;
					voiceInfo.EgVolume = (short)(voiceInfo.EgVolume + add);

					voiceInfo.EgCount--;
				}
				else if (voiceInfo.EgPhase != Eg_Sustain)
				{
					if (sample != null)
					{
						voiceInfo.EgCount = sample.Envelope[voiceInfo.EgPhase].Rate + 1;
						voiceInfo.EgToVolume = sample.Envelope[voiceInfo.EgPhase].Level;
						voiceInfo.EgPhase += (ushort)(voiceInfo.EgPhase == Eg_Decay ? 2 : 1);
					}
				}

				voiceInfo.Tremolo.Source = (ushort)((voiceInfo.BaseVolume * voiceInfo.EgVolume) >> 8);

				CalcFxData(ref voiceInfo.Tremolo, 9);

				short volume = (short)voiceInfo.Tremolo.Destination;
				if (volume > 64)
					volume = 64;

				int hwVolume = volume & 0x7f;
				voiceInfo.Volume = (ushort)(hwVolume > 64 ? 64 : hwVolume);

				if (voiceInfo.SamplePhase != KillSample)
				{
					if (voiceInfo.SamplePhase == StartSample)
					{
						voiceInfo.SampleData = sample.SampleData;
						voiceInfo.SampleStart = 0;
						voiceInfo.SampleLength = sample.Length;

						voiceInfo.SamplePhase = LoopSample;
					}
					else
					{
						voiceInfo.SampleData = sample.SampleData;
						voiceInfo.SampleStart = sample.LoopStart * 2U;
						voiceInfo.SampleLength = sample.LoopLength;

						voiceInfo.SamplePhase = KillSample;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Calculates vibrato/tremolo fx-values, every frame 3x
		/// </summary>
		/********************************************************************/
		private void CalcFxData(ref VoiceInfo.FxData data, int shift)
		{
			if (data.ToLevel != 0)
			{
				if (data.LevelCount != 0)
				{
					data.Level = (byte)(data.Level + ((sbyte)(data.ToLevel - data.Level) / data.LevelCount));
					data.LevelCount--;
				}

				if (data.SpeedCount != 0)
				{
					data.Speed = (byte)(data.Speed + ((sbyte)(data.ToSpeed - data.Speed) / data.SpeedCount));
					data.SpeedCount--;
				}

				int value = data.Lfo[data.Pointer];
				data.Destination = (ushort)(data.Source + ((value * data.Level) >> shift));

				data.Pointer += data.Speed;
				data.Pointer &= 127;
			}
			else
				data.Destination = data.Source;
		}



		/********************************************************************/
		/// <summary>
		/// Walks over the fx, every time the fx-counter reaches 0
		/// </summary>
		/********************************************************************/
		private void TryNewFx()
		{
			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = voices[i];

				if (voiceInfo.WaitForFx)
				{
					voiceInfo.FxCount--;
					if (voiceInfo.FxCount < 0)
					{
						bool oneMore;

						do
						{
							oneMore = true;

							FxLine line = voiceInfo.Fx[voiceInfo.FxPosition];

							switch (line.Opcode)
							{
								case FxOpcode.Stop:
								{
									voiceInfo.WaitForFx = false;
									oneMore = false;
									break;
								}

								case FxOpcode.VibratoLevel:
								{
									voiceInfo.Vibrato.ToLevel = line.Value;
									voiceInfo.Vibrato.LevelCount = (ushort)(line.Time + 1);
									voiceInfo.Vibrato.Lfo = lfos[line.Lfo];

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.VibratoSpeed:
								{
									voiceInfo.Vibrato.ToSpeed = line.Value;
									voiceInfo.Vibrato.SpeedCount = (ushort)(line.Time + 1);

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.TremoloLevel:
								{
									voiceInfo.Tremolo.ToLevel = line.Value;
									voiceInfo.Tremolo.LevelCount = (ushort)(line.Time + 1);
									voiceInfo.Tremolo.Lfo = lfos[line.Lfo];

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.TremoloSpeed:
								{
									voiceInfo.Tremolo.ToSpeed = line.Value;
									voiceInfo.Tremolo.SpeedCount = (ushort)(line.Time + 1);

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.SpecialLevel:
								{
									voiceInfo.Special.ToLevel = line.Value;
									voiceInfo.Special.LevelCount = (ushort)(line.Time + 1);
									voiceInfo.Special.Lfo = lfos[line.Lfo];

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.SpecialSpeed:
								{
									voiceInfo.Special.ToSpeed = line.Value;
									voiceInfo.Special.SpeedCount = (ushort)(line.Time + 1);

									voiceInfo.FxPosition++;
									break;
								}

								case FxOpcode.Delay:
								{
									voiceInfo.FxCount = (short)line.Time;

									voiceInfo.FxPosition++;
									oneMore = false;
									break;
								}

								case FxOpcode.Goto:
								{
									voiceInfo.Fx = fxs[line.Value];
									voiceInfo.FxPosition = 0;
									break;
								}
							}
						}
						while (oneMore);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Get a value from the period table safely
		/// </summary>
		/********************************************************************/
		private ushort GetPeriod(int index)
		{
			return (index >= 0) && (index < Tables.Periods.Length) ? Tables.Periods[index] : (ushort)1;
		}
	}
}
