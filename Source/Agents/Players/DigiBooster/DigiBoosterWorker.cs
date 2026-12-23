using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Polycode.NostalgicPlayer.Agent.Player.DigiBooster.Containers;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.DigiBooster
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal class DigiBoosterWorker : ModulePlayerWithPositionDurationAgentBase
	{
		private byte version;
		private byte numberOfChannels;
		private byte numberOfPatterns;
		private string songName;

		private byte songLength;
		private byte[] orders;

		private Sample[] samples;
		private Pattern[] patterns;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private bool endReached;

		private static readonly ChannelPanningType[] panPos =
		{
			ChannelPanningType.Left, ChannelPanningType.Left, ChannelPanningType.Right, ChannelPanningType.Right,
			ChannelPanningType.Right, ChannelPanningType.Right, ChannelPanningType.Left, ChannelPanningType.Left
		};

		private const int InfoPositionLine = 3;
		private const int InfoPatternLine = 4;
		private const int InfoSpeedLine = 5;
		private const int InfoTempoLine = 6;

		#region Identify
		/********************************************************************/
		/// <summary>
		/// Returns the file extensions that identify this player
		/// </summary>
		/********************************************************************/
		public override string[] FileExtensions => [ "digi" ];



		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		public override AgentResult Identify(PlayerFileInfo fileInfo)
		{
			ModuleStream moduleStream = fileInfo.ModuleStream;

			// Check the module size
			if (moduleStream.Length < 1572)
				return AgentResult.Unknown;

			// Check the mark
			moduleStream.Seek(0, SeekOrigin.Begin);

			if (moduleStream.ReadMark(20, false) != "DIGI Booster module\0")
				return AgentResult.Unknown;

			return AgentResult.Ok;
		}
		#endregion

		#region Loading
		/********************************************************************/
		/// <summary>
		/// Will load the file into memory
		/// </summary>
		/********************************************************************/
		public override AgentResult Load(PlayerFileInfo fileInfo, out string errorMessage)
		{
			errorMessage = string.Empty;

			try
			{
				ModuleStream moduleStream = fileInfo.ModuleStream;

				// Read the header
				moduleStream.Seek(24, SeekOrigin.Begin);

				version = moduleStream.Read_UINT8();
				numberOfChannels = moduleStream.Read_UINT8();
				bool packed = moduleStream.Read_UINT8() != 0;

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_HEADER;
					return AgentResult.Error;
				}

				moduleStream.Seek(46, SeekOrigin.Begin);

				numberOfPatterns = (byte)(moduleStream.Read_UINT8() + 1);
				songLength = (byte)(moduleStream.Read_UINT8() + 1);

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_HEADER;
					return AgentResult.Error;
				}

				// Read the orders
				orders = new byte[128];
				int bytesRead = moduleStream.Read(orders, 0, 128);

				if (bytesRead < 128)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_HEADER;
					return AgentResult.Error;
				}

				// Read sample information
				ReadSampleInformation(moduleStream);

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_SAMPLEINFO;
					return AgentResult.Error;
				}

				// Read song name
				Encoding encoder = EncoderCollection.Amiga;

				songName = moduleStream.ReadString(encoder, 32);

				// Read sample names
				for (int i = 0; i < 31; i++)
					samples[i].Name = moduleStream.ReadString(encoder, 30);

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_SAMPLEINFO;
					return AgentResult.Error;
				}

				// Read pattern data
				patterns = new Pattern[numberOfPatterns];
				bool loadFailed;

				if (packed)
					loadFailed = ReadPackedPatternData(moduleStream);
				else
					loadFailed = ReadUnpackedPatternData(moduleStream);

				if (loadFailed)
				{
					errorMessage = Resources.IDS_DIGI_ERR_LOADING_PATTERNS;
					return AgentResult.Error;
				}

				// Read sample data
				for (int i = 0; i < 31; i++)
				{
					if (samples[i].Length != 0)
					{
						samples[i].SampleData = moduleStream.ReadSampleData((int)samples[i].Length, out int readBytes);

						if (readBytes != samples[i].Length)
						{
							errorMessage = Resources.IDS_DIGI_ERR_LOADING_SAMPLES;
							return AgentResult.Error;
						}
					}
				}
			}
			catch (Exception)
			{
				Cleanup();
				throw;
			}

			// Everything is loaded alright
			return AgentResult.Ok;
		}
		#endregion

		#region Initialization and cleanup
		/********************************************************************/
		/// <summary>
		/// Cleanup the player
		/// </summary>
		/********************************************************************/
		public override void CleanupPlayer()
		{
			Cleanup();

			base.CleanupPlayer();
		}



		/********************************************************************/
		/// <summary>
		/// Initializes the current song
		/// </summary>
		/********************************************************************/
		public override bool InitSound(int songNumber, out string errorMessage)
		{
			if (!base.InitSound(songNumber, out errorMessage))
				return false;

			InitializeSound(0);

			return true;
		}
		#endregion

		#region Playing
		/********************************************************************/
		/// <summary>
		/// This is the main player method
		/// </summary>
		/********************************************************************/
		public override void Play()
		{
			byte currentSongPosition = playingInfo.SongPosition;

			if (playingInfo.Count >= playingInfo.Tempo)
			{
				if ((playingInfo.Tempo != 0) && (playingInfo.PatternPosition == 64))
				{
					playingInfo.PatternPosition = 0;
					playingInfo.SongPosition++;
				}

				if (playingInfo.SongPosition >= songLength)
				{
					playingInfo.SongPosition = 0;
					playingInfo.PatternPosition = 0;
				}

				if (playingInfo.Tempo == 0)
				{
					playingInfo.SongPosition = 0;
					playingInfo.PatternPosition = 0;
					playingInfo.Tempo = 6;

					for (int i = 0; i < numberOfChannels; i++)
					{
						VoiceInfo voiceInfo = voices[i];

						voiceInfo.LoopPatternPosition = 0;
						voiceInfo.LoopSongPosition = 0;
						voiceInfo.LoopHowMany = 0;
					}
				}

				TrackLine[,] rows = patterns[orders[playingInfo.SongPosition]].Rows;

				for (int i = 0; i < 8; i++)
					playingInfo.CurrentRow[i] = rows[i, playingInfo.PatternPosition];
			}

			for (int i = 0; i < numberOfChannels; i++)
				PlayVoice(voices[i], VirtualChannels.ModuleChannels[i]);

			for (int i = 0; i < numberOfChannels; i++)
				ParseVoice(voices[i], playingInfo.CurrentRow[i]);

			if (playingInfo.PauseVbl > 0)
			{
				playingInfo.PauseEnabled = true;
				playingInfo.PauseVbl--;
			}

			if (playingInfo.Count >= playingInfo.Tempo)
			{
				playingInfo.Count = 0;

				if (playingInfo.PauseVbl == 0)
				{
					playingInfo.PatternPosition++;
					playingInfo.PauseEnabled = false;
				}
			}

			playingInfo.Count++;

			if (currentSongPosition != playingInfo.SongPosition)
			{
				ShowSongPosition();
				ShowPattern();

				if (HasPositionBeenVisited(playingInfo.SongPosition) && voices.All(x => x.LoopHowMany == 0))
					endReached = true;

				MarkPositionAsVisited(playingInfo.SongPosition);
			}

			// Have we reached the end of the module
			if (endReached)
			{
				OnEndReached(playingInfo.SongPosition);
				endReached = false;

				MarkPositionAsVisited(playingInfo.SongPosition);
			}
		}
		#endregion

		#region Information
		/********************************************************************/
		/// <summary>
		/// Return the title
		/// </summary>
		/********************************************************************/
		public override string Title => songName;



		/********************************************************************/
		/// <summary>
		/// Return the number of channels the module use
		/// </summary>
		/********************************************************************/
		public override int ModuleChannelCount => numberOfChannels;



		/********************************************************************/
		/// <summary>
		/// Returns all the samples available in the module. If none, null
		/// is returned
		/// </summary>
		/********************************************************************/
		public override IEnumerable<SampleInfo> Samples
		{
			get
			{
				for (int i = 0; i < 31; i++)
				{
					Sample sample = samples[i];

					// Build frequency table
					uint[] frequencies = new uint[10 * 12];

					for (int j = 0; j < 3 * 12; j++)
					{
						ushort period;

						if ((sample.FineTune >= -8) && (sample.FineTune <= 7))
							period = Tables.Periods[sample.FineTune + 8, j];
						else
						{
							period = Tables.Periods[8, j];
							period = (ushort)(period - ((period * sample.FineTune) / 140));
						}

						frequencies[4 * 12 + j] = PeriodToFrequency(period);
					}

					yield return new SampleInfo
					{
						Name = sample.Name,
						Type = SampleInfo.SampleType.Sample,
						Volume = (ushort)(sample.Volume * 4),
						Panning = -1,
						Sample = sample.SampleData,
						Length = sample.Length,
						LoopStart = sample.LoopStart,
						LoopLength = sample.LoopLength,
						NoteFrequencies = frequencies,
						Flags = sample.LoopLength != 0 ? SampleInfo.SampleFlag.Loop : SampleInfo.SampleFlag.None
					};
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Returns the description and value on the line given. If the line
		/// is out of range, false is returned
		/// </summary>
		/********************************************************************/
		public override bool GetInformationString(int line, out string description, out string value)
		{
			// Find out which line to take
			switch (line)
			{
				// Number of positions
				case 0:
				{
					description = Resources.IDS_DIGI_INFODESCLINE0;
					value = songLength.ToString();
					break;
				}

				// Used patterns
				case 1:
				{
					description = Resources.IDS_DIGI_INFODESCLINE1;
					value = numberOfPatterns.ToString();
					break;
				}

				// Supported / used samples
				case 2:
				{
					description = Resources.IDS_DIGI_INFODESCLINE2;
					value = "31";
					break;
				}

				// Playing position
				case 3:
				{
					description = Resources.IDS_DIGI_INFODESCLINE3;
					value = playingInfo.SongPosition.ToString();
					break;
				}

				// Playing pattern
				case 4:
				{
					description = Resources.IDS_DIGI_INFODESCLINE4;
					value = orders[playingInfo.SongPosition].ToString();
					break;
				}

				// Current speed
				case 5:
				{
					description = Resources.IDS_DIGI_INFODESCLINE5;
					value = playingInfo.Tempo.ToString();
					break;
				}

				// Current tempo (BPM)
				case 6:
				{
					description = Resources.IDS_DIGI_INFODESCLINE6;
					value = playingInfo.CiaTempo.ToString();
					break;
				}

				default:
				{
					description = null;
					value = null;

					return false;
				}
			}

			return true;
		}
		#endregion

		#region Duration calculation
		/********************************************************************/
		/// <summary>
		/// Initialize all internal structures when beginning duration
		/// calculation on a new sub-song
		/// </summary>
		/********************************************************************/
		protected override int InitDuration(int songNumber, int startPosition)
		{
			InitializeSound(startPosition);
			MarkPositionAsVisited(startPosition);

			return startPosition;
		}



		/********************************************************************/
		/// <summary>
		/// Return the total number of positions
		/// </summary>
		/********************************************************************/
		protected override int GetTotalNumberOfPositions()
		{
			return songLength;
		}



		/********************************************************************/
		/// <summary>
		/// Create a snapshot of all the internal structures and return it
		/// </summary>
		/********************************************************************/
		protected override ISnapshot CreateSnapshot()
		{
			return new Snapshot(playingInfo, voices);
		}



		/********************************************************************/
		/// <summary>
		/// Initialize internal structures based on the snapshot given
		/// </summary>
		/********************************************************************/
		protected override bool SetSnapshot(ISnapshot snapshot, out string errorMessage)
		{
			errorMessage = string.Empty;

			// Start to make a clone of the snapshot
			Snapshot currentSnapshot = (Snapshot)snapshot;
			Snapshot clonedSnapshot = new Snapshot(currentSnapshot.PlayingInfo, currentSnapshot.Voices);

			playingInfo = clonedSnapshot.PlayingInfo;
			voices = clonedSnapshot.Voices;

			UpdateModuleInformation();

			return true;
		}
		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Read the sample information
		/// </summary>
		/********************************************************************/
		private void ReadSampleInformation(ModuleStream moduleStream)
		{
			uint[] lengths = new uint[31];
			uint[] loopStarts = new uint[31];
			uint[] loopLengths = new uint[31];
			byte[] volumes = new byte[31];
			sbyte[] fineTunes = new sbyte[31];

			moduleStream.ReadArray_B_UINT32s(lengths, 0, 31);
			moduleStream.ReadArray_B_UINT32s(loopStarts, 0, 31);
			moduleStream.ReadArray_B_UINT32s(loopLengths, 0, 31);
			moduleStream.ReadInto(volumes, 0, 31);
			moduleStream.ReadSigned(fineTunes, 0, 31);

			if ((version >= 0x10) && (version <= 0x13))
				Array.Clear(fineTunes);

			samples = new Sample[31];

			for (int i = 0; i < 31; i++)
			{
				uint length = lengths[i];
				uint loopStart = loopStarts[i];
				uint loopLength = loopLengths[i];

				if ((loopStart > length) || (loopLength == 0))
				{
					loopStart = 0;
					loopLength = 0;
				}
				else if ((loopStart + loopLength) >= length)
					loopLength = length - loopStart;

				samples[i] = new Sample
				{
					Length = length,
					LoopStart = loopStart,
					LoopLength = loopLength,
					Volume = volumes[i],
					FineTune = fineTunes[i]
				};
			}
		}



		/********************************************************************/
		/// <summary>
		/// Read all the pattern data as compressed
		/// </summary>
		/********************************************************************/
		private bool ReadPackedPatternData(ModuleStream moduleStream)
		{
			for (int i = 0; i < numberOfPatterns; i++)
			{
				Pattern pattern = new Pattern();

				int length = moduleStream.Read_B_UINT16();

				byte[] bitMasks = new byte[64];
				moduleStream.ReadInto(bitMasks, 0, 64);
				length -= 64;

				for (int j = 0; j < 64; j++)
				{
					byte mask = bitMasks[j];

					for (int k = 0x80, m = 0; k > 0; k >>= 1, m++)
					{
						uint data = 0;

						if ((mask & k) != 0)
						{
							data = moduleStream.Read_B_UINT32();
							length -= 4;
						}

						pattern.Rows[m, j] = ParseTrackLine(data);
					}
				}

				if ((moduleStream.EndOfStream) || (length != 0))
					return true;

				patterns[i] = pattern;
			}

			return false;
		}



		/********************************************************************/
		/// <summary>
		/// Read all the pattern data as plain data
		/// </summary>
		/********************************************************************/
		private bool ReadUnpackedPatternData(ModuleStream moduleStream)
		{
			for (int i = 0; i < numberOfPatterns; i++)
			{
				Pattern pattern = new Pattern();

				for (int j = 0; j < 4; j++)
				{
					for (int k = 0; k < 64; k++)
					{
						uint data = moduleStream.Read_B_UINT32();
						pattern.Rows[j, k] = ParseTrackLine(data);
					}
				}

				for (int j = 4; j < 8; j++)
				{
					for (int k = 0; k < 64; k++)
					{
						uint data = moduleStream.Read_B_UINT32();
						pattern.Rows[j, k] = ParseTrackLine(data);
					}
				}

				if (moduleStream.EndOfStream)
					return true;

				patterns[i] = pattern;
			}

			return false;
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player have allocated
		/// </summary>
		/********************************************************************/
		private TrackLine ParseTrackLine(uint data)
		{
			return new TrackLine
			{
				Period = (ushort)((data >> 16) & 0x0fff),
				SampleNumber = (byte)(((data >> 24) & 0xf0) | ((data >> 12) & 0x0f)),
				Effect = (Effect)((data >> 8) & 0x0f),
				EffectArg = (byte)(data & 0xff)
			};
		}



		/********************************************************************/
		/// <summary>
		/// Initialize sound structures
		/// </summary>
		/********************************************************************/
		private void InitializeSound(int startPosition)
		{
			playingInfo = new GlobalPlayingInfo
			{
				CiaTempo = 125,
				Tempo = 6,
				Count = 6,

				SongPosition = (byte)startPosition,
				PatternPosition = 0,

				CurrentRow = new TrackLine[8],

				PauseVbl = 0,
				PauseEnabled = false
			};

			endReached = false;

			voices = ArrayHelper.InitializeArray<VoiceInfo>(numberOfChannels);

			for (int i = 0; i < numberOfChannels; i++)
				VirtualChannels.ModuleChannels[i].SetPanning((ushort)panPos[i]);

			SetBpmTempo(playingInfo.CiaTempo);
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player have allocated
		/// </summary>
		/********************************************************************/
		private void Cleanup()
		{
			orders = null;
			samples = null;
			patterns = null;

			playingInfo = null;
			voices = null;
		}



		/********************************************************************/
		/// <summary>
		/// Play the different voices with the right samples
		/// </summary>
		/********************************************************************/
		private void PlayVoice(VoiceInfo voiceInfo, IModuleChannel channel)
		{
			if (voiceInfo.MainPeriod != 0)
			{
				bool retrig = false;

				if (voiceInfo.OffEnable)
				{
					voiceInfo.OffEnable = false;
					retrig = true;

					if (voiceInfo.PlayPointer)
					{
						if ((voiceInfo.LastRoundInfo.Effect == Effect.Glissando) || (voiceInfo.LastRoundInfo.Effect == Effect.GlissandoVolumeSlide))
							retrig = false;
					}
				}

				if (voiceInfo.MainPeriod == -1)
				{
					channel.Mute();

					voiceInfo.PlayPointer = true;
					voiceInfo.MainPeriod = 0;
				}
				else
				{
					channel.SetAmigaPeriod((uint)voiceInfo.MainPeriod);

					byte vol = voiceInfo.MainVolume;
					if (vol > 64)
						vol = 64;

					channel.SetAmigaVolume(vol);

					if (voiceInfo.RobotEnable)
					{
						if (retrig)
							channel.PlaySample((short)(voiceInfo.OldSampleNumber - 1), voiceInfo.RobotBuffers[0], 0, (uint)voiceInfo.RobotBytesToPlay);
						else
							channel.SetSample(voiceInfo.RobotBuffers[0], 0, (uint)voiceInfo.RobotBytesToPlay);

						channel.SetLoop(voiceInfo.RobotBuffers[0], 0, (uint)voiceInfo.RobotBytesToPlay);

						(voiceInfo.RobotBuffers[0], voiceInfo.RobotBuffers[1]) = (voiceInfo.RobotBuffers[1], voiceInfo.RobotBuffers[0]);
					}
					else
					{
						if (retrig)
						{
							Sample sample = samples[voiceInfo.OldSampleNumber - 1];

							if (voiceInfo.BackwardEnabled != 0)
							{
								channel.PlaySample((short)(voiceInfo.OldSampleNumber - 1), voiceInfo.SampleData, 0, sample.Length, PlaySampleFlag.Backwards);

								if ((voiceInfo.BackwardEnabled == 2) && (sample.LoopLength > 0))
									channel.SetLoop(sample.LoopStart, sample.LoopLength);
							}
							else
							{
								uint length = sample.Length - voiceInfo.StartOffset;

								if (length > 0)
								{
									channel.PlaySample((short)(voiceInfo.OldSampleNumber - 1), voiceInfo.SampleData, voiceInfo.StartOffset, length);

									if (sample.LoopLength > 0)
										channel.SetLoop(sample.LoopStart, sample.LoopLength);
								}
								else
								{
									// Trying to play an empty sample
									if (sample.LoopLength > 0)
									{
										channel.PlaySample((short)(voiceInfo.OldSampleNumber - 1), voiceInfo.SampleData, sample.LoopStart, sample.LoopLength);
										channel.SetLoop(sample.LoopStart, sample.LoopLength);
									}
									else
										channel.Mute();
								}
							}
						}
					}

					voiceInfo.PlayPointer = true;
				}
			}

			voiceInfo.IsActive = channel.IsActive;
		}



		/********************************************************************/
		/// <summary>
		/// Parses the next row of pattern data and prepare the voice
		/// </summary>
		/********************************************************************/
		private void ParseVoice(VoiceInfo voiceInfo, TrackLine trackLine)
		{
			voiceInfo.Volume = voiceInfo.OldVolume;

			if ((playingInfo.Tempo != 0) && (playingInfo.Count >= playingInfo.Tempo))
			{
				ParseRowData(voiceInfo, trackLine);
				DoTriggerEffects(voiceInfo);
			}

			if ((playingInfo.Tempo - 1) == playingInfo.Count)
			{
				Effect effect = voiceInfo.LastRoundInfo.Effect;

				if (effect == Effect.GlissandoVolumeSlide)
				{
					voiceInfo.LastRoundInfo.Effect = Effect.Glissando;
					voiceInfo.LastRoundInfo.EffectArg = 0;
				}
				else
				{
					if (effect == Effect.Extra)
					{
						ExtraEffect extraEffect = (ExtraEffect)(voiceInfo.LastRoundInfo.EffectArg & 0xf0);

						if ((extraEffect != ExtraEffect.CutSample) && (extraEffect != ExtraEffect.Retrace))
						{
							voiceInfo.LastRoundInfo.Effect = Effect.None;
							voiceInfo.LastRoundInfo.EffectArg = 0;
						}
					}
					else if ((effect != Effect.Robot) && (effect != Effect.Glissando) && (effect != Effect.Vibrato) && (effect != Effect.Arpeggio))
					{
						voiceInfo.LastRoundInfo.Effect = Effect.None;
						voiceInfo.LastRoundInfo.EffectArg = 0;
					}
				}
			}

			TestPeriod(voiceInfo);
			EffectCommands(voiceInfo);
			TestPeriod(voiceInfo);

			voiceInfo.GlissandoOldPeriod = voiceInfo.LastRoundInfo.Period;
			voiceInfo.OldVolume = voiceInfo.Volume;

			if (voiceInfo.LastRoundInfo.Period == 0)
			{
				if (voiceInfo.MainPeriod != 0)
					voiceInfo.MainPeriod = -1;
			}
			else
			{
				voiceInfo.MainPeriod = (short)voiceInfo.LastRoundInfo.Period;
				voiceInfo.MainVolume = voiceInfo.Volume;

				if (voiceInfo.BackwardEnabled == 0)
				{
					if ((voiceInfo.LastRoundInfo.Effect == Effect.Extra) && ((ExtraEffect)(voiceInfo.LastRoundInfo.EffectArg & 0xf0) == ExtraEffect.BackwardPlay))
						voiceInfo.BackwardEnabled = (byte)((voiceInfo.LastRoundInfo.EffectArg & 0x0f) == 0 ? 1 : 2);
					else
					{
						if (voiceInfo.LastRoundInfo.Effect == Effect.Robot)
							RobotEffect(voiceInfo, voiceInfo.LastRoundInfo.EffectArg);
						else
						{
							if (voiceInfo.RobotEnable)
							{
								voiceInfo.OffEnable = true;
								voiceInfo.RobotEnable = false;
							}
						}
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Parses the next row of pattern data
		/// </summary>
		/********************************************************************/
		private void ParseRowData(VoiceInfo voiceInfo, TrackLine trackLine)
		{
			bool oldPeriod = true;

			if (!playingInfo.PauseEnabled && !voiceInfo.OnOffChannel && (trackLine.Period != 0))
			{
				if (trackLine.Effect == Effect.Glissando)
					voiceInfo.GlissandoNewPeriod = 0;

				voiceInfo.VibratoPeriod = 0;
				voiceInfo.OffEnable = true;

				voiceInfo.OriginalPeriod = FindPeriod(voiceInfo, trackLine);
				voiceInfo.LastRoundInfo.Period = voiceInfo.OriginalPeriod;

				oldPeriod = false;
			}

			byte sampleNumber = voiceInfo.LastRoundInfo.SampleNumber;
			Effect effect = Effect.None;
			byte effectArg = 0;

			try
			{
				if ((trackLine.SampleNumber != 0) || (trackLine.Effect != Effect.None) || (trackLine.EffectArg != 0))
				{
					effect = trackLine.Effect;
					effectArg = trackLine.EffectArg;

					if (trackLine.SampleNumber != 0)
					{
						byte number = sampleNumber == 0 ? voiceInfo.OldSampleNumber : sampleNumber;

						if (oldPeriod && (number != 0))
							voiceInfo.Volume = samples[number - 1].Volume;
						else
						{
							sampleNumber = trackLine.SampleNumber;

							if (effect == Effect.Glissando)
							{
								if (!voiceInfo.IsActive)
								{
									sampleNumber = 0;
									effect = Effect.None;
									effectArg = 0;
									return;
								}
							}
							else
							{
								voiceInfo.SampleData = samples[sampleNumber - 1].SampleData;
								voiceInfo.StartOffset = 0;
							}

							voiceInfo.Volume = samples[sampleNumber - 1].Volume;
							voiceInfo.OldSampleNumber = sampleNumber;
							voiceInfo.BackwardEnabled = 0;
							return;
						}
					}
				}

				if (trackLine.Period != 0)
				{
					sampleNumber = voiceInfo.OldSampleNumber;

					if ((effect == Effect.Glissando) || (effect == Effect.GlissandoVolumeSlide))
					{
						if (!voiceInfo.IsActive)
						{
							sampleNumber = 0;
							effect = Effect.None;
							effectArg = 0;
						}
					}
					else
					{
						if (sampleNumber == 0)
						{
							voiceInfo.SampleData = null;
							voiceInfo.StartOffset = 0;
						}
						else
						{
							voiceInfo.SampleData = samples[sampleNumber - 1].SampleData;
							voiceInfo.StartOffset = 0;
						}
					}
				}
			}
			finally
			{
				voiceInfo.LastRoundInfo.SampleNumber = sampleNumber;
				voiceInfo.LastRoundInfo.Effect = effect;
				voiceInfo.LastRoundInfo.EffectArg = effectArg;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Find the period to play
		/// </summary>
		/********************************************************************/
		private ushort FindPeriod(VoiceInfo voiceInfo, TrackLine trackLine)
		{
			byte sampleNumber = trackLine.SampleNumber;
			if (sampleNumber == 0)
				sampleNumber = voiceInfo.OldSampleNumber;

			if (sampleNumber == 0)
				return 0;

			Sample sample = samples[sampleNumber - 1];
			if (sample.FineTune == 0)
				return trackLine.Period;

			sbyte fineTune = sample.FineTune;
			ushort period = trackLine.Period;

			if ((fineTune >= -8) && (fineTune <= 7))
			{
				for (int i = 0; i < 36; i++)
				{
					if (Tables.Periods[8, i] == period)
						return Tables.Periods[fineTune + 8, i];
				}
			}

			return (ushort)(period - ((period * fineTune) / 140));
		}



		/********************************************************************/
		/// <summary>
		/// Check given period for "out-of-bounds" values
		/// </summary>
		/********************************************************************/
		private void TestPeriod(VoiceInfo voiceInfo)
		{
			if (voiceInfo.LastRoundInfo.Period == 0)
			{
				voiceInfo.LastRoundInfo.Period = 0;
				voiceInfo.LastRoundInfo.SampleNumber = 0;
				voiceInfo.LastRoundInfo.Effect = Effect.None;
				voiceInfo.LastRoundInfo.EffectArg = 0;
			}
			else if (voiceInfo.LastRoundInfo.Period < 113)
				voiceInfo.LastRoundInfo.Period = 113;
		}



		/********************************************************************/
		/// <summary>
		/// Check for effects that only run once
		/// </summary>
		/********************************************************************/
		private void DoTriggerEffects(VoiceInfo voiceInfo)
		{
			if ((voiceInfo.LastRoundInfo.SampleNumber == 0) || (samples[voiceInfo.LastRoundInfo.SampleNumber - 1].SampleData == null))
			{
				voiceInfo.LastRoundInfo.Period = 0;
				voiceInfo.LastRoundInfo.SampleNumber = 0;
			}

			EffectCommands2(voiceInfo);

			if (voiceInfo.OnOffChannel)
			{
				voiceInfo.LastRoundInfo.Period = 0;
				voiceInfo.LastRoundInfo.SampleNumber = 0;
				voiceInfo.LastRoundInfo.Effect = Effect.None;
				voiceInfo.LastRoundInfo.EffectArg = 0;
			}
			else
			{
				if ((voiceInfo.LastRoundInfo.Effect == Effect.Extra) && ((ExtraEffect)voiceInfo.LastRoundInfo.EffectArg == ExtraEffect.StopPlaying))
				{
					voiceInfo.OffEnable = true;

					voiceInfo.LastRoundInfo.Period = 0;
					voiceInfo.LastRoundInfo.SampleNumber = 0;
					voiceInfo.LastRoundInfo.Effect = Effect.None;
					voiceInfo.LastRoundInfo.EffectArg = 0;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Handle effects which are only run once
		/// </summary>
		/********************************************************************/
		private void EffectCommands2(VoiceInfo voiceInfo)
		{
			Effect effect = voiceInfo.LastRoundInfo.Effect;
			byte effectArg = voiceInfo.LastRoundInfo.EffectArg;

			if ((effect != Effect.None) || (effectArg != 0))
			{
				switch (effect)
				{
					case Effect.SampleOffset:
					{
						SampleOffsetMain(voiceInfo, effectArg);
						break;
					}

					case Effect.SongRepeat:
					{
						SongRepeat(effectArg);
						break;
					}

					case Effect.SetVolume:
					{
						SetVolume(voiceInfo, effectArg);
						break;
					}

					case Effect.PatternBreak:
					{
						PatternBreak(effectArg);
						break;
					}

					case Effect.SetSpeed:
					{
						SetTempo(effectArg);
						break;
					}

					case Effect.Extra:
					{
						ExtraEffect extraEffect = (ExtraEffect)(effectArg & 0xf0);
						effectArg &= 0x0f;

						switch (extraEffect)
						{
							case ExtraEffect.Filter:
							{
								Filter(effectArg);
								break;
							}

							case ExtraEffect.ChannelOnOff:
							{
								ChannelOnOff(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.FineSlideUp:
							{
								FineSlideUp(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.FineSlideDown:
							{
								FineSlideDown(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.Loop:
							{
								Loop(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.SampleOffset:
							{
								SampleOffsetExtra(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.FineVolumeUp:
							{
								FineVolumeUp(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.FineVolumeDown:
							{
								FineVolumeDown(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.PatternDelay:
							{
								PatternDelay(effectArg);
								break;
							}
						}

						break;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Handle effects which are run for every tick
		/// </summary>
		/********************************************************************/
		private void EffectCommands(VoiceInfo voiceInfo)
		{
			Effect effect = voiceInfo.LastRoundInfo.Effect;
			byte effectArg = voiceInfo.LastRoundInfo.EffectArg;

			if ((effect != Effect.None) || (effectArg != 0))
			{
				switch (effect)
				{
					case Effect.Arpeggio:
					{
						Arpeggio(voiceInfo, effectArg);
						break;
					}

					case Effect.PortamentoUp:
					{
						PortamentoUp(voiceInfo, effectArg);
						break;
					}

					case Effect.PortamentoDown:
					{
						PortamentoDown(voiceInfo, effectArg);
						break;
					}

					case Effect.Glissando:
					{
						Glissando(voiceInfo, effectArg);
						break;
					}

					case Effect.Vibrato:
					{
						Vibrato(voiceInfo, effectArg);
						break;
					}

					case Effect.GlissandoVolumeSlide:
					{
						GlissandoVolumeSlide(voiceInfo, effectArg);
						break;
					}

					case Effect.VibratoVolumeSlide:
					{
						VibratoVolumeSlide(voiceInfo, effectArg);
						break;
					}

					case Effect.VolumeSlide:
					{
						VolumeSlide(voiceInfo, effectArg);
						break;
					}

					case Effect.Extra:
					{
						ExtraEffect extraEffect = (ExtraEffect)(effectArg & 0xf0);
						effectArg &= 0x0f;

						switch (extraEffect)
						{
							case ExtraEffect.Retrace:
							{
								Retrace(voiceInfo, effectArg);
								break;
							}

							case ExtraEffect.CutSample:
							{
								CutSample(voiceInfo, effectArg);
								break;
							}
						}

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
		private void Loop(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
			{
				if (voiceInfo.LoopHowMany == 0)
				{
					voiceInfo.LoopPatternPosition = (sbyte)(playingInfo.PatternPosition - 1);
					voiceInfo.LoopSongPosition = playingInfo.SongPosition;
				}
			}
			else
			{
				if (voiceInfo.LoopHowMany != 0)
				{
					voiceInfo.LoopHowMany--;

					if (voiceInfo.LoopHowMany == 0)
					{
						voiceInfo.LoopPatternPosition = 0;
						voiceInfo.LoopSongPosition = 0;
						voiceInfo.LoopHowMany = 0;
					}
					else
					{
						playingInfo.PatternPosition = voiceInfo.LoopPatternPosition;
						playingInfo.SongPosition = voiceInfo.LoopSongPosition;
					}
				}
				else
				{
					voiceInfo.LoopHowMany = effectArg;

					playingInfo.PatternPosition = voiceInfo.LoopPatternPosition;
					playingInfo.SongPosition = voiceInfo.LoopSongPosition;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PatternDelay(byte effectArg)
		{
			if (!playingInfo.PauseEnabled)
			{
				if (effectArg != 0)
					playingInfo.PauseVbl = (ushort)((playingInfo.Tempo * effectArg) + 1);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SongRepeat(byte effectArg)
		{
			playingInfo.PatternPosition = -1;

			if (effectArg > 127)
				effectArg = 127;

			if (effectArg <= playingInfo.SongPosition)
				endReached = true;

			playingInfo.SongPosition = effectArg;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PatternBreak(byte effectArg)
		{
			if (effectArg > 0x63)
				effectArg = 0x63;

			if (playingInfo.PatternPosition != -1)
			{
				playingInfo.SongPosition++;
				if (playingInfo.SongPosition >= songLength)
					playingInfo.SongPosition = 0;
			}

			playingInfo.PatternPosition = (sbyte)(Tables.Hex[effectArg] - 1);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SampleOffsetMain(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.StartOffset += (voiceInfo.SampleOffset * 65536U) + (effectArg * 256U);

			if (voiceInfo.StartOffset > voiceInfo.SampleData.Length)
				voiceInfo.StartOffset = (uint)voiceInfo.SampleData.Length;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SampleOffsetExtra(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.SampleOffset = effectArg;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetTempo(byte effectArg)
		{
			if (effectArg > 31)
				ChangeTempo(effectArg);
			else
			{
				playingInfo.Count = effectArg;
				ChangeSpeed(effectArg);
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ChannelOnOff(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
				voiceInfo.OnOffChannel = true;
			else if (effectArg == 1)
				voiceInfo.OnOffChannel = false;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Filter(byte effectArg)
		{
			if (effectArg == 0)
				AmigaFilter = true;
			else if (effectArg == 1)
				AmigaFilter = false;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Retrace(VoiceInfo voiceInfo, byte effectArg)
		{
			if (playingInfo.Count == 1)
				voiceInfo.RetraceCount = 0;

			if (voiceInfo.RetraceCount == (effectArg - 1))
			{
				voiceInfo.OffEnable = true;
				voiceInfo.StartOffset = 0;
				voiceInfo.RetraceCount = 0;
			}
			else
				voiceInfo.RetraceCount++;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void CutSample(VoiceInfo voiceInfo, byte effectArg)
		{
			if (playingInfo.Count == effectArg)
				voiceInfo.Volume = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Arpeggio(VoiceInfo voiceInfo, byte effectArg)
		{
			byte arp = Tables.ArpeggioList[playingInfo.Count - 1];

			if (arp == 0)
			{
				voiceInfo.LastRoundInfo.Period = voiceInfo.OriginalPeriod;
				return;
			}

			if (arp == 2)
				effectArg &= 0x0f;
			else
				effectArg = (byte)((effectArg & 0xf0) >> 4);

			ushort period = voiceInfo.OriginalPeriod;

			for (byte i = 0; i < 36; i++)
			{
				if (period >= Tables.Periods[8, i])
				{
					effectArg += i;
					if (effectArg >= 35)
						effectArg = 35;

					period = Tables.Periods[8, effectArg];
					break;
				}
			}

			voiceInfo.LastRoundInfo.Period = period;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PortamentoUp(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
				effectArg = voiceInfo.PortamentoUpOldValue;
			else
				voiceInfo.PortamentoUpOldValue = effectArg;

			voiceInfo.LastRoundInfo.Period -= effectArg;

			if (voiceInfo.LastRoundInfo.Period < 113)
				voiceInfo.LastRoundInfo.Period = 113;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void PortamentoDown(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
				effectArg = voiceInfo.PortamentoDownOldValue;
			else
				voiceInfo.PortamentoDownOldValue = effectArg;

			voiceInfo.LastRoundInfo.Period += effectArg;

			if (voiceInfo.LastRoundInfo.Period > 856)
				voiceInfo.LastRoundInfo.Period = 856;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void SetVolume(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.Volume = effectArg;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void VolumeSlide(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
				effectArg = voiceInfo.SlideVolumeOld;
			else
				voiceInfo.SlideVolumeOld = effectArg;

			if (effectArg < 0x10)
			{
				voiceInfo.Volume -= effectArg;
				if ((sbyte)voiceInfo.Volume < 0)
					voiceInfo.Volume = 0;
			}
			else
			{
				voiceInfo.Volume += (byte)(effectArg >> 4);
				if (voiceInfo.Volume > 64)
					voiceInfo.Volume = 64;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void FineSlideDown(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.LastRoundInfo.Period += effectArg;

			if (voiceInfo.LastRoundInfo.Period > 856)
				voiceInfo.LastRoundInfo.Period = 856;

			voiceInfo.LastRoundInfo.Effect = Effect.None;
			voiceInfo.LastRoundInfo.EffectArg = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void FineSlideUp(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.LastRoundInfo.Period -= effectArg;

			if (voiceInfo.LastRoundInfo.Period < 113)
				voiceInfo.LastRoundInfo.Period = 113;

			voiceInfo.LastRoundInfo.Effect = Effect.None;
			voiceInfo.LastRoundInfo.EffectArg = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void FineVolumeUp(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.Volume += effectArg;

			if (voiceInfo.Volume > 64)
				voiceInfo.Volume = 64;

			voiceInfo.LastRoundInfo.Effect = Effect.None;
			voiceInfo.LastRoundInfo.EffectArg = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void FineVolumeDown(VoiceInfo voiceInfo, byte effectArg)
		{
			voiceInfo.Volume -= effectArg;

			if ((sbyte)voiceInfo.Volume < 0)
				voiceInfo.Volume = 0;

			voiceInfo.LastRoundInfo.Effect = Effect.None;
			voiceInfo.LastRoundInfo.EffectArg = 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Glissando(VoiceInfo voiceInfo, byte effectArg)
		{
			if (effectArg == 0)
				effectArg = voiceInfo.GlissandoOldValue;

			if (playingInfo.Count == 1)
				voiceInfo.GlissandoOldValue = effectArg;

			if (voiceInfo.GlissandoOldPeriod == 0)
				return;

			if (voiceInfo.GlissandoNewPeriod == 0)
			{
				voiceInfo.GlissandoNewPeriod = voiceInfo.LastRoundInfo.Period;
				voiceInfo.LastRoundInfo.Period = voiceInfo.GlissandoOldPeriod;
				voiceInfo.GlissandoEnable = false;

				if (voiceInfo.GlissandoNewPeriod == voiceInfo.LastRoundInfo.Period)
				{
					voiceInfo.GlissandoNewPeriod = 0;
					return;
				}

				if (voiceInfo.GlissandoNewPeriod < voiceInfo.LastRoundInfo.Period)
					voiceInfo.GlissandoEnable = true;
			}
			else
			{
				if (voiceInfo.GlissandoEnable)
				{
					voiceInfo.GlissandoOldPeriod -= effectArg;

					if (voiceInfo.GlissandoOldPeriod <= voiceInfo.GlissandoNewPeriod)
					{
						voiceInfo.GlissandoOldPeriod = voiceInfo.GlissandoNewPeriod;
						voiceInfo.GlissandoNewPeriod = 0;
					}
				}
				else
				{
					voiceInfo.GlissandoOldPeriod += effectArg;

					if (voiceInfo.GlissandoOldPeriod >= voiceInfo.GlissandoNewPeriod)
					{
						voiceInfo.GlissandoOldPeriod = voiceInfo.GlissandoNewPeriod;
						voiceInfo.GlissandoNewPeriod = 0;
					}
				}

				voiceInfo.LastRoundInfo.Period = voiceInfo.GlissandoOldPeriod;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void GlissandoVolumeSlide(VoiceInfo voiceInfo, byte effectArg)
		{
			VolumeSlide(voiceInfo, effectArg);
			Glissando(voiceInfo, 0);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void VibratoVolumeSlide(VoiceInfo voiceInfo, byte effectArg)
		{
			VolumeSlide(voiceInfo, effectArg);
			Vibrato(voiceInfo, 0);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void Vibrato(VoiceInfo voiceInfo, byte effectArg)
		{
			if ((playingInfo.Count == playingInfo.Tempo) && (voiceInfo.VibratoPeriod == 0))
				voiceInfo.VibratoPeriod = voiceInfo.LastRoundInfo.Period;

			ushort period = voiceInfo.VibratoPeriod;

			try
			{
				if (playingInfo.Count == (playingInfo.Tempo - 1))
				{
					voiceInfo.VibratoPeriod = 0;
					return;
				}

				if ((effectArg & 0x0f) == 0)
					effectArg |= (byte)(voiceInfo.VibratoOldValue & 0x0f);

				if ((effectArg & 0xf0) == 0)
					effectArg |= (byte)(voiceInfo.VibratoOldValue & 0xf0);

				voiceInfo.VibratoOldValue = effectArg;

				ushort vibVal = Tables.VibratoSin[(voiceInfo.VibratoValue >> 2) & 0x1f];
				vibVal = (ushort)(((effectArg & 0x0f) * vibVal) >> 7);

				if (voiceInfo.VibratoValue < 0)
					period -= vibVal;
				else
					period += vibVal;

				voiceInfo.VibratoValue += (sbyte)((effectArg >> 2) & 0x3c);
			}
			finally
			{
				voiceInfo.LastRoundInfo.Period = period;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Add robot effect on the sample
		/// </summary>
		/********************************************************************/
		private void RobotEffect(VoiceInfo voiceInfo, byte effectArg)
		{
			if (!voiceInfo.RobotEnable)
			{
				voiceInfo.OffEnable = true;
				voiceInfo.RobotEnable = true;
				voiceInfo.RobotCurrentPosition = 0;
			}

			// Calculate number of bytes to play from the sample in one tick
			int tickBytes = ((35468 * 125 / playingInfo.CiaTempo) / voiceInfo.MainPeriod) * 2 + 2;

			MakeRobotBuffer(voiceInfo, tickBytes);

			if (effectArg == 0)
				effectArg = voiceInfo.RobotOldValue;
			else
				voiceInfo.RobotOldValue = effectArg;

			// Calculate what to play from the sample
			int toPlayBytes = (tickBytes >> 6) * ((effectArg + 80) >> 2);

			if (tickBytes > toPlayBytes)
				toPlayBytes = tickBytes - toPlayBytes + 1;
			else
				toPlayBytes = 2;

			voiceInfo.RobotBytesToPlay = toPlayBytes;
		}



		/********************************************************************/
		/// <summary>
		/// Copy part of the playing sampling into its own buffer. This is
		/// done to simulate loop
		/// </summary>
		/********************************************************************/
		private void MakeRobotBuffer(VoiceInfo voiceInfo, int tickBytes)
		{
			if (voiceInfo.RobotBuffers == null)
			{
				voiceInfo.RobotBuffers = new sbyte[][]
				{
					// 2500 is the max number of bytes when using BPM 32 and period 113.
					// Using double buffering, just in case the old buffer isn't done playing
					new sbyte[2500],
					new sbyte[2500]
				};
			}

			Sample sample = samples[voiceInfo.OldSampleNumber - 1];

			if (sample.LoopLength == 0)
			{
				int todo = Math.Min(tickBytes, (int)sample.Length - voiceInfo.RobotCurrentPosition);
				Array.Copy(sample.SampleData, voiceInfo.RobotCurrentPosition, voiceInfo.RobotBuffers[0], 0, todo);

				voiceInfo.RobotCurrentPosition += todo;

				if (voiceInfo.RobotCurrentPosition >= sample.Length)
				{
					tickBytes -= todo;
					if (tickBytes > 0)
						Array.Clear(voiceInfo.RobotBuffers[0], todo, tickBytes);

					voiceInfo.LastRoundInfo.Period = 0;
					voiceInfo.LastRoundInfo.Effect = Effect.None;
					voiceInfo.LastRoundInfo.EffectArg = 0;
				}
			}
			else
			{
				int loopEnd = (int)(sample.LoopStart + sample.LoopLength);
				int destPos = 0;

				while (tickBytes > 0)
				{
					int todo = Math.Min(tickBytes, loopEnd - voiceInfo.RobotCurrentPosition);

					Array.Copy(sample.SampleData, voiceInfo.RobotCurrentPosition, voiceInfo.RobotBuffers[0], destPos, todo);

					voiceInfo.RobotCurrentPosition += todo;
					tickBytes -= todo;
					destPos += todo;

					if (voiceInfo.RobotCurrentPosition >= loopEnd)
						voiceInfo.RobotCurrentPosition = (int)sample.LoopStart;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will change the speed on the module
		/// </summary>
		/********************************************************************/
		private void ChangeSpeed(byte newSpeed)
		{
			if (newSpeed != playingInfo.Tempo)
			{
				// Remember the speed
				playingInfo.Tempo = newSpeed;

				// Change the module info
				ShowSpeed();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will change the tempo on the module
		/// </summary>
		/********************************************************************/
		private void ChangeTempo(byte newTempo)
		{
			if (newTempo != playingInfo.CiaTempo)
			{
				// BPM tempo
				SetBpmTempo(newTempo);

				// Remember the tempo
				playingInfo.CiaTempo = newTempo;

				// Change the module info
				ShowTempo();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current song position
		/// </summary>
		/********************************************************************/
		private void ShowSongPosition()
		{
			OnModuleInfoChanged(InfoPositionLine, playingInfo.SongPosition.ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with pattern number
		/// </summary>
		/********************************************************************/
		private void ShowPattern()
		{
			OnModuleInfoChanged(InfoPatternLine, orders[playingInfo.SongPosition].ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current speed
		/// </summary>
		/********************************************************************/
		private void ShowSpeed()
		{
			OnModuleInfoChanged(InfoSpeedLine, playingInfo.Tempo.ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with tempo
		/// </summary>
		/********************************************************************/
		private void ShowTempo()
		{
			OnModuleInfoChanged(InfoTempoLine, playingInfo.CiaTempo.ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with all dynamic values
		/// </summary>
		/********************************************************************/
		private void UpdateModuleInformation()
		{
			ShowSongPosition();
			ShowPattern();
			ShowSpeed();
			ShowTempo();
		}
		#endregion
	}
}
