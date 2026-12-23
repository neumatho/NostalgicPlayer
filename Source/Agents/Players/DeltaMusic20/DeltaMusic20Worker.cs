/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using Polycode.NostalgicPlayer.Agent.Player.DeltaMusic20.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Streams;

namespace Polycode.NostalgicPlayer.Agent.Player.DeltaMusic20
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal class DeltaMusic20Worker : ModulePlayerWithSubSongDurationAgentBase
	{
		private sbyte[][] arpeggios;
		private Instrument[] instruments;

		private TrackInfo[] tracks;
		private BlockLine[][] blocks;

		private sbyte[][] waveforms;

		private sbyte startSpeed;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private const int InfoPositionLine = 3;
		private const int InfoTrackLine = 4;
		private const int InfoSpeedLine = 5;

		#region Identify
		/********************************************************************/
		/// <summary>
		/// Returns the file extensions that identify this player
		/// </summary>
		/********************************************************************/
		public override string[] FileExtensions => [ "dm2" ];



		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		public override AgentResult Identify(PlayerFileInfo fileInfo)
		{
			ModuleStream moduleStream = fileInfo.ModuleStream;

			// Check the module size
			if (moduleStream.Length < 0xfda)
				return AgentResult.Unknown;

			// Check mark
			moduleStream.Seek(0xbc6, SeekOrigin.Begin);

			string mark = moduleStream.ReadMark();
			if (mark != ".FNL")
				return AgentResult.Unknown;

			// Check all the lengths
			long totalLength = 0xfda;

			moduleStream.Seek(0xfca, SeekOrigin.Begin);

			// Add track lengths
			long tempLength = 0;
			for (int i = 0; i < 4; i++)
			{
				moduleStream.Seek(2, SeekOrigin.Current);
				tempLength += moduleStream.Read_B_INT16();
			}

			totalLength += tempLength;

			// Add block length
			moduleStream.Seek(tempLength, SeekOrigin.Current);
			tempLength = moduleStream.Read_B_INT32();
			totalLength += tempLength + 4;

			// Add instruments length
			moduleStream.Seek(tempLength + 256 - 2, SeekOrigin.Current);
			tempLength = moduleStream.Read_B_INT16();
			totalLength += tempLength + 256;

			// Add waveforms length
			moduleStream.Seek(tempLength, SeekOrigin.Current);
			tempLength = moduleStream.Read_B_INT32();
			totalLength += tempLength + 4 + 64;

			if (totalLength > moduleStream.Length)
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

				// Read start speed
				moduleStream.Seek(0xbbb, SeekOrigin.Begin);

				startSpeed = moduleStream.Read_INT8();

				// Read arpeggios
				moduleStream.Seek(0xbca, SeekOrigin.Begin);

				arpeggios = new sbyte[64][];

				for (int i = 0; i < 64; i++)
				{
					arpeggios[i] = new sbyte[16];
					moduleStream.ReadSigned(arpeggios[i], 0, 16);
				}

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DM2_ERR_LOADING_ARPEGGIOS;
					return AgentResult.Error;
				}

				// Read tracks
				tracks = new TrackInfo[4];

				for (int i = 0; i < 4; i++)
				{
					tracks[i] = new TrackInfo
					{
						LoopPosition = moduleStream.Read_B_UINT16(),
						Track = new Track[moduleStream.Read_B_UINT16() / 2]
					};
				}

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DM2_ERR_LOADING_TRACK;
					return AgentResult.Error;
				}

				for (int i = 0; i < 4; i++)
				{
					for (int j = 0; j < tracks[i].Track.Length; j++)
					{
						tracks[i].Track[j] = new Track
						{
							BlockNumber = moduleStream.Read_UINT8(),
							Transpose = moduleStream.Read_INT8()
						};
					}

					if (moduleStream.EndOfStream)
					{
						errorMessage = Resources.IDS_DM2_ERR_LOADING_TRACK;
						return AgentResult.Error;
					}
				}

				// Read blocks
				blocks = new BlockLine[moduleStream.Read_B_UINT32() / 64][];

				for (int i = 0; i < blocks.Length; i++)
				{
					BlockLine[] lines = new BlockLine[16];

					for (int j = 0; j < 16; j++)
					{
						lines[j] = new BlockLine
						{
							Note = moduleStream.Read_UINT8(),
							Instrument = moduleStream.Read_UINT8(),
							Effect = (Effect)moduleStream.Read_UINT8(),
							EffectArg = moduleStream.Read_UINT8()
						};
					}

					blocks[i] = lines;

					if (moduleStream.EndOfStream)
					{
						errorMessage = Resources.IDS_DM2_ERR_LOADING_BLOCK;
						return AgentResult.Error;
					}
				}

				// Read instruments
				ushort[] instrumentOffsets = new ushort[128];
				moduleStream.ReadArray_B_UINT16s(instrumentOffsets, 1, 127);

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_DM2_ERR_LOADING_INSTRUMENT;
					return AgentResult.Error;
				}

				instruments = new Instrument[128];

				ushort breakOffset = moduleStream.Read_B_UINT16();
				long startOffset = moduleStream.Position;

				for (short i = 0; i < 128; i++)
				{
					if (instrumentOffsets[i] == breakOffset)
						break;

					moduleStream.Seek(startOffset + instrumentOffsets[i], SeekOrigin.Begin);

					Instrument inst = new Instrument
					{
						Number = i,
						SampleLength = (ushort)(moduleStream.Read_B_UINT16() * 2),
						RepeatStart = moduleStream.Read_B_UINT16(),
						RepeatLength = (ushort)(moduleStream.Read_B_UINT16() * 2)
					};

					if (inst.RepeatStart + inst.RepeatLength >= inst.SampleLength)
						inst.RepeatLength = (ushort)(inst.SampleLength - inst.RepeatStart);

					for (int j = 0; j < 5; j++)
					{
						inst.VolumeTable[j] = new VolumeInfo
						{
							Speed = moduleStream.Read_UINT8(),
							Level = moduleStream.Read_UINT8(),
							Sustain = moduleStream.Read_UINT8()
						};
					}

					for (int j = 0; j < 5; j++)
					{
						inst.VibratoTable[j] = new VibratoInfo
						{
							Speed = moduleStream.Read_UINT8(),
							Delay = moduleStream.Read_UINT8(),
							Sustain = moduleStream.Read_UINT8()
						};
					}

					inst.PitchBend = moduleStream.Read_B_UINT16();
					inst.IsSample = moduleStream.Read_UINT8() == 0xff;
					inst.SampleNumber = moduleStream.Read_UINT8();

					int bytesRead = moduleStream.Read(inst.Table, 0, 48);

					if (bytesRead < 48)
					{
						errorMessage = Resources.IDS_DM2_ERR_LOADING_INSTRUMENT;
						return AgentResult.Error;
					}

					instruments[i] = inst;
				}

				// Read waveforms
				waveforms = new sbyte[moduleStream.Read_B_UINT32() / 256][];

				for (int i = 0; i < waveforms.Length; i++)
				{
					waveforms[i] = new sbyte[256];
					moduleStream.ReadSigned(waveforms[i], 0, 256);

					if (moduleStream.EndOfStream)
					{
						errorMessage = Resources.IDS_DM2_ERR_LOADING_WAVEFORM;
						return AgentResult.Error;
					}
				}

				// Skip unknown data
				moduleStream.Seek(64, SeekOrigin.Current);

				// Read sample data
				uint[] sampleOffsets = new uint[8];
				moduleStream.ReadArray_B_UINT32s(sampleOffsets, 0, 8);

				startOffset = moduleStream.Position;

				foreach (Instrument inst in instruments.Where(i => (i != null) && i.IsSample))
				{
					int sampleSlot = inst.SampleNumber & 0x7;
					moduleStream.Seek(startOffset + sampleOffsets[sampleSlot], SeekOrigin.Begin);

					inst.SampleData = moduleStream.ReadSampleData(inst.SampleLength, out int readBytes);

					if (readBytes < (inst.SampleLength - 256))
					{
						errorMessage = Resources.IDS_DM2_ERR_LOADING_SAMPLES;
						return AgentResult.Error;
					}
				}
			}
			catch (Exception)
			{
				Cleanup();
				throw;
			}

			// Ok, we're done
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

			InitializeSound();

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
			GenerateNoiseWaveform();

			playingInfo.Tick--;
			if (playingInfo.Tick < 0)
				playingInfo.Tick = playingInfo.PlaySpeed;

			for (int i = 0; i < 4; i++)
				ProcessChannel(i, voices[i]);
		}
		#endregion

		#region Information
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
				// Build frequency table
				uint[] frequencies = new uint[10 * 12];

				for (int j = 0; j < 6 * 12; j++)
					frequencies[1 * 12 + j] = PeriodToFrequency(Tables.Periods[j + 1]);

				foreach (Instrument inst in instruments)
				{
					if (inst == null)
						break;

					SampleInfo sampleInfo = new SampleInfo
					{
						Name = string.Empty,
						Flags = SampleInfo.SampleFlag.None,
						Volume = 256,
						Panning = -1,
						NoteFrequencies = frequencies
					};

					if (inst.IsSample)
					{
						sampleInfo.Type = SampleInfo.SampleType.Sample;
						sampleInfo.Sample = inst.SampleData;
						sampleInfo.Length = inst.SampleLength;

						if (inst.RepeatLength > 2)
						{
							// Sample loops
							sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
							sampleInfo.LoopStart = inst.RepeatStart;
							sampleInfo.LoopLength = inst.RepeatLength;
						}
						else
						{
							// No loop
							sampleInfo.LoopStart = 0;
							sampleInfo.LoopLength = 0;
						}
					}
					else
					{
						sampleInfo.Type = SampleInfo.SampleType.Synthesis;
						sampleInfo.LoopStart = 0;
						sampleInfo.LoopLength = 0;
					}

					yield return sampleInfo;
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
				// Number of positions:
				case 0:
				{
					description = Resources.IDS_DM2_INFODESCLINE0;
					value = FormatPositionLengths();
					break;
				}

				// Used tracks
				case 1:
				{
					description = Resources.IDS_DM2_INFODESCLINE1;
					value = blocks.Length.ToString();
					break;
				}

				// Used samples
				case 2:
				{
					description = Resources.IDS_DM2_INFODESCLINE2;

					int index = Array.IndexOf(instruments, null);
					if (index < 0)
						index = instruments.Length;

					value = index.ToString();
					break;
				}

				// Playing positions
				case 3:
				{
					description = Resources.IDS_DM2_INFODESCLINE3;
					value = FormatPositions();
					break;
				}

				// Playing tracks
				case 4:
				{
					description = Resources.IDS_DM2_INFODESCLINE4;
					value = FormatTracks();
					break;
				}

				// Current speed
				case 5:
				{
					description = Resources.IDS_DM2_INFODESCLINE5;
					value = playingInfo.PlaySpeed.ToString();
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
		protected override void InitDuration(int subSong)
		{
			InitializeSound();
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
		/// Initialize sound structures
		/// </summary>
		/********************************************************************/
		private void InitializeSound()
		{
			// Initialize work variables
			playingInfo = new GlobalPlayingInfo
			{
				GlobalVolume = 63,
				PlaySpeed = startSpeed,
				Tick = 1
			};

			// Initialize channel structure
			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				voices[i] = new VoiceInfo
				{
					Track = tracks[i].Track,
					TrackLoopPosition = tracks[i].LoopPosition,
					TrackLength = (ushort)tracks[i].Track.Length,
					BlockPosition = 0,
					CurrentTrackPosition = -1,
					NextTrackPosition = 0,
					Instrument = null,
					ArpeggioPosition = 0,
					Arpeggio = arpeggios[0],
					ActualVolume = 0,
					VolumePosition = 0,
					VolumeSustain = 0,
					Portamento = 0,
					PitchBend = 0,
					MaxVolume = 63,
					RetriggerSound = false
				};
			}
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player has allocated
		/// </summary>
		/********************************************************************/
		private void Cleanup()
		{
			arpeggios = null;
			instruments = null;

			tracks = null;
			blocks = null;

			waveforms = null;

			playingInfo = null;
			voices = null;
		}



		/********************************************************************/
		/// <summary>
		/// Noise generator
		/// </summary>
		/********************************************************************/
		private void GenerateNoiseWaveform()
		{
			uint noiseValue = playingInfo.LastNoiseValue;
			Span<uint> waveform = MemoryMarshal.Cast<sbyte, uint>(waveforms[0].AsSpan());

			for (int i = 0; i < 16; i++)
			{
				noiseValue = BitOperations.RotateLeft(noiseValue, 7);
				noiseValue += 0x6eca756d;
				noiseValue ^= 0x9e59a92b;
				waveform[i] = noiseValue;
			}

			playingInfo.LastNoiseValue = noiseValue;
		}



		/********************************************************************/
		/// <summary>
		/// Process a single channel
		/// </summary>
		/********************************************************************/
		private void ProcessChannel(int channelNumber, VoiceInfo voiceInfo)
		{
			if (voiceInfo.TrackLength == 0)
			{
				OnEndReached(channelNumber);
				return;
			}

			Instrument inst = voiceInfo.Instrument;

			if (playingInfo.Tick == 0)
			{
				if (voiceInfo.BlockPosition == 0)
				{
					Track track = voiceInfo.Track[voiceInfo.NextTrackPosition];
					voiceInfo.Transpose = track.Transpose;
					voiceInfo.Block = blocks[track.BlockNumber];

					if (voiceInfo.NextTrackPosition <= voiceInfo.CurrentTrackPosition)
						OnEndReached(channelNumber);

					voiceInfo.CurrentTrackPosition = (short)voiceInfo.NextTrackPosition;

					voiceInfo.NextTrackPosition++;
					if (voiceInfo.NextTrackPosition >= voiceInfo.TrackLength)
						voiceInfo.NextTrackPosition = voiceInfo.TrackLoopPosition >= voiceInfo.TrackLength ? (ushort)0 : voiceInfo.TrackLoopPosition;

					ShowSongPositions();
					ShowTracks();
				}

				BlockLine block = voiceInfo.Block[voiceInfo.BlockPosition];

				if (block.Note != 0)
				{
					voiceInfo.Note = block.Note;
					voiceInfo.Period = Tables.Periods[voiceInfo.Note + voiceInfo.Transpose];

					inst = voiceInfo.Instrument = instruments[block.Instrument];
					if (inst != null)
					{
						if (inst.IsSample)
						{
							VirtualChannels.ModuleChannels[channelNumber].PlaySample(inst.Number, inst.SampleData, 0, inst.SampleLength);

							if (inst.RepeatLength > 1)
								VirtualChannels.ModuleChannels[channelNumber].SetLoop(inst.RepeatStart, inst.RepeatLength);
						}
						else
							voiceInfo.RetriggerSound = true;

						voiceInfo.SoundTableDelay = 0;
						voiceInfo.SoundTablePosition = 0;
						voiceInfo.ActualVolume = 0;
						voiceInfo.VolumeSustain = 0;
						voiceInfo.VolumePosition = 0;
						voiceInfo.ArpeggioPosition = 0;
						voiceInfo.VibratoDirection = false;
						voiceInfo.VibratoPeriod = 0;
						voiceInfo.VibratoDelay = inst.VibratoTable[0].Delay;
						voiceInfo.VibratoPosition = 0;
						voiceInfo.VibratoSustain = inst.VibratoTable[0].Sustain;
					}
					else
						VirtualChannels.ModuleChannels[channelNumber].Mute();
				}

				ParseEffect(voiceInfo, block.Effect, block.EffectArg);

				voiceInfo.BlockPosition++;
				voiceInfo.BlockPosition &= 0x0f;
			}

			if (inst != null)
			{
				SoundTableHandler(channelNumber, voiceInfo, inst);
				VibratoHandler(voiceInfo, inst);
				VolumeHandler(voiceInfo, inst);
				PortamentoHandler(voiceInfo);
				ArpeggioHandler(voiceInfo);

				voiceInfo.VibratoPeriod -= (ushort)(inst.PitchBend - voiceInfo.PitchBend);

				ushort newPeriod = (ushort)(voiceInfo.FinalPeriod + voiceInfo.VibratoPeriod);
				VirtualChannels.ModuleChannels[channelNumber].SetAmigaPeriod(newPeriod);

				byte newVolume = (byte)((voiceInfo.ActualVolume >> 2) & 0x3f);

				if (newVolume > voiceInfo.MaxVolume)
					newVolume = voiceInfo.MaxVolume;

				if (newVolume > playingInfo.GlobalVolume)
					newVolume = playingInfo.GlobalVolume;

				VirtualChannels.ModuleChannels[channelNumber].SetAmigaVolume(newVolume);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Parse effect
		/// </summary>
		/********************************************************************/
		private void ParseEffect(VoiceInfo voiceInfo, Effect effect, byte effectArg)
		{
			switch (effect)
			{
				case Effect.SetSpeed:
				{
					ChangeSpeed((sbyte)(effectArg & 0x0f));
					break;
				}

				case Effect.SetFilter:
				{
					AmigaFilter = effectArg != 0;
					break;
				}

				case Effect.SetBendRateUp:
				{
					voiceInfo.PitchBend = (short)-(effectArg & 0x00ff);
					break;
				}

				case Effect.SetBendRateDown:
				{
					voiceInfo.PitchBend = (short)(effectArg & 0x00ff);
					break;
				}

				case Effect.SetPortamento:
				{
					voiceInfo.Portamento = effectArg;
					break;
				}

				case Effect.SetVolume:
				{
					voiceInfo.MaxVolume = (byte)(effectArg & 0x3f);
					break;
				}

				case Effect.SetGlobalVolume:
				{
					playingInfo.GlobalVolume = (byte)(effectArg & 0x3f);
					break;
				}

				case Effect.SetArp:
				{
					voiceInfo.Arpeggio = arpeggios[effectArg & 0x3f];
					break;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Find out what to play
		/// </summary>
		/********************************************************************/
		private void SoundTableHandler(int channelNumber, VoiceInfo voiceInfo, Instrument inst)
		{
			if (!inst.IsSample)
			{
				if (voiceInfo.SoundTableDelay != 0)
					voiceInfo.SoundTableDelay--;
				else
				{
					voiceInfo.SoundTableDelay = inst.SampleNumber;

					byte data = inst.Table[voiceInfo.SoundTablePosition];
					if (data == 0xff)
					{
						voiceInfo.SoundTablePosition = inst.Table[voiceInfo.SoundTablePosition + 1];

						data = inst.Table[voiceInfo.SoundTablePosition];
						if (data == 0xff)
							return;
					}

					if (voiceInfo.RetriggerSound)
					{
						if (inst.SampleLength > 0)
						{
							VirtualChannels.ModuleChannels[channelNumber].PlaySample(inst.Number, waveforms[data], 0, inst.SampleLength);
							VirtualChannels.ModuleChannels[channelNumber].SetLoop(0, inst.SampleLength);
						}
						else
							VirtualChannels.ModuleChannels[channelNumber].Mute();

						voiceInfo.RetriggerSound = false;
					}
					else
					{
						if (inst.SampleLength > 0)
						{
							VirtualChannels.ModuleChannels[channelNumber].SetSample(waveforms[data], 0, inst.SampleLength);
							VirtualChannels.ModuleChannels[channelNumber].SetLoop(0, inst.SampleLength);
						}
					}

					voiceInfo.SoundTablePosition++;
					if (voiceInfo.SoundTablePosition >= 48)
						voiceInfo.SoundTablePosition = 0;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Run the vibrato effect
		/// </summary>
		/********************************************************************/
		private void VibratoHandler(VoiceInfo voiceInfo, Instrument inst)
		{
			VibratoInfo info = inst.VibratoTable[voiceInfo.VibratoPosition];

			if (voiceInfo.VibratoDirection)
				voiceInfo.VibratoPeriod -= info.Speed;
			else
				voiceInfo.VibratoPeriod += info.Speed;

			voiceInfo.VibratoDelay--;
			if (voiceInfo.VibratoDelay == 0)
			{
				voiceInfo.VibratoDelay = info.Delay;
				voiceInfo.VibratoDirection = !voiceInfo.VibratoDirection;
			}

			if (voiceInfo.VibratoSustain != 0)
				voiceInfo.VibratoSustain--;
			else
			{
				voiceInfo.VibratoPosition++;
				if (voiceInfo.VibratoPosition == 5)
					voiceInfo.VibratoPosition = 4;

				voiceInfo.VibratoSustain = inst.VibratoTable[voiceInfo.VibratoPosition].Sustain;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Run the volume (envelope) effect
		/// </summary>
		/********************************************************************/
		private void VolumeHandler(VoiceInfo voiceInfo, Instrument inst)
		{
			if (voiceInfo.VolumeSustain != 0)
				voiceInfo.VolumeSustain--;
			else
			{
				VolumeInfo info = inst.VolumeTable[voiceInfo.VolumePosition];

				if (voiceInfo.ActualVolume >= info.Level)
				{
					voiceInfo.ActualVolume -= info.Speed;

					if (voiceInfo.ActualVolume < info.Level)
					{
						voiceInfo.ActualVolume = info.Level;

						voiceInfo.VolumePosition++;
						if (voiceInfo.VolumePosition == 5)
							voiceInfo.VolumePosition = 4;

						voiceInfo.VolumeSustain = info.Sustain;
					}
				}
				else
				{
					voiceInfo.ActualVolume += info.Speed;

					if (voiceInfo.ActualVolume > info.Level)
					{
						voiceInfo.ActualVolume = info.Level;

						voiceInfo.VolumePosition++;
						if (voiceInfo.VolumePosition == 5)
							voiceInfo.VolumePosition = 4;

						voiceInfo.VolumeSustain = info.Sustain;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Run the portamento effect
		/// </summary>
		/********************************************************************/
		private void PortamentoHandler(VoiceInfo voiceInfo)
		{
			if (voiceInfo.Portamento != 0)
			{
				if (voiceInfo.FinalPeriod >= voiceInfo.Period)
				{
					voiceInfo.FinalPeriod -= voiceInfo.Portamento;

					if (voiceInfo.FinalPeriod < voiceInfo.Period)
						voiceInfo.FinalPeriod = voiceInfo.Period;
				}
				else
				{
					voiceInfo.FinalPeriod += voiceInfo.Portamento;

					if (voiceInfo.FinalPeriod > voiceInfo.Period)
						voiceInfo.FinalPeriod = voiceInfo.Period;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Run the arpeggio effect
		/// </summary>
		/********************************************************************/
		private void ArpeggioHandler(VoiceInfo voiceInfo)
		{
			sbyte arp = voiceInfo.Arpeggio[voiceInfo.ArpeggioPosition];

			if ((voiceInfo.ArpeggioPosition != 0) && (arp == -128))
			{
				voiceInfo.ArpeggioPosition = 0;

				arp = voiceInfo.Arpeggio[0];
			}

			voiceInfo.ArpeggioPosition++;
			voiceInfo.ArpeggioPosition &= 0x0f;

			if (voiceInfo.Portamento == 0)
			{
				byte index = (byte)(arp + voiceInfo.Note + voiceInfo.Transpose);
				if (index >= Tables.Periods.Length)
					index = (byte)(Tables.Periods.Length - 1);

				voiceInfo.FinalPeriod = Tables.Periods[index];
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will change the speed on the module
		/// </summary>
		/********************************************************************/
		private void ChangeSpeed(sbyte newSpeed)
		{
			if (newSpeed != playingInfo.PlaySpeed)
			{
				// Remember the speed
				playingInfo.PlaySpeed = newSpeed;

				ShowSpeed();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current song positions
		/// </summary>
		/********************************************************************/
		private void ShowSongPositions()
		{
			OnModuleInfoChanged(InfoPositionLine, FormatPositions());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with track numbers
		/// </summary>
		/********************************************************************/
		private void ShowTracks()
		{
			OnModuleInfoChanged(InfoTrackLine, FormatTracks());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current speed
		/// </summary>
		/********************************************************************/
		private void ShowSpeed()
		{
			OnModuleInfoChanged(InfoSpeedLine, playingInfo.PlaySpeed.ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with all dynamic values
		/// </summary>
		/********************************************************************/
		private void UpdateModuleInformation()
		{
			ShowSongPositions();
			ShowTracks();
			ShowSpeed();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the position list lengths
		/// </summary>
		/********************************************************************/
		private string FormatPositionLengths()
		{
			return FormatChannelValues(4, i => voices[i].TrackLength);
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing positions
		/// </summary>
		/********************************************************************/
		private string FormatPositions()
		{
			return FormatChannelValues(4, i => voices[i].CurrentTrackPosition);
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing tracks
		/// </summary>
		/********************************************************************/
		private string FormatTracks()
		{
			return FormatChannelValues(4, i =>
			{
				int index = voices[i].CurrentTrackPosition;
				if (index < 0)
					index = 0;

				if (index < voices[i].Track.Length)
					return voices[i].Track[index].BlockNumber.ToString();

				return "-";
			});
		}
		#endregion
	}
}
