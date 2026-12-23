/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Polycode.NostalgicPlayer.Agent.Player.SoundFx.Containers;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.SoundFx
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal class SoundFxWorker : ModulePlayerWithPositionDurationAgentBase
	{
		private Sample[] samples;
		private byte[] orders;
		private uint[][] patterns;

		private ushort delay;
		private ushort maxPattern;
		private uint songLength;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private bool endReached;

		private const int InfoPositionLine = 3;
		private const int InfoPatternLine = 4;

		#region Identify
		/********************************************************************/
		/// <summary>
		/// Returns the file extensions that identify this player
		/// </summary>
		/********************************************************************/
		public override string[] FileExtensions => [ "sfx", "sfx2" ];



		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		public override AgentResult Identify(PlayerFileInfo fileInfo)
		{
			ModuleStream moduleStream = fileInfo.ModuleStream;

			// Check the module size
			long fileSize = moduleStream.Length;
			if (fileSize < 144)
				return AgentResult.Unknown;

			// Read the sample size table
			uint[] sampleSizes = new uint[31];

			moduleStream.Seek(0, SeekOrigin.Begin);
			moduleStream.ReadArray_B_UINT32s(sampleSizes, 0, 31);

			// Check the mark
			string mark = moduleStream.ReadMark();
			if (mark != "SO31")
				return AgentResult.Unknown;

			// Check the sample sizes
			uint total = 0;
			for (int i = 0; i < 31; i++)
				total += sampleSizes[i];

			if (total > fileSize)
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
				Encoding encoder = EncoderCollection.Amiga;

				// Read the sample size table
				uint[] sampleSizes = new uint[31];

				moduleStream.ReadArray_B_UINT32s(sampleSizes, 0, 31);

				// Skip the module mark
				moduleStream.Seek(4, SeekOrigin.Current);

				// Read the delay value
				delay = moduleStream.Read_B_UINT16();

				// Skip the pads
				moduleStream.Seek(14, SeekOrigin.Current);

				// Initialize sample array
				samples = new Sample[31];

				// Read the sample information
				for (int i = 0; i < 31; i++)
				{
					Sample sample = new Sample();

					sample.Name = moduleStream.ReadString(encoder, 22);
					sample.Length = (ushort)(moduleStream.Read_B_UINT16() * 2);
					sample.Volume = moduleStream.Read_B_UINT16();
					sample.LoopStart = moduleStream.Read_B_UINT16();
					sample.LoopLength = (ushort)(moduleStream.Read_B_UINT16() * 2);

					// Sample loop fix
					if ((sample.LoopStart + sample.LoopLength) > sampleSizes[i])
						sample.LoopLength = sampleSizes[i] - sample.LoopStart;

					if ((sample.Length != 0) && (sample.LoopStart == sample.Length))
						sample.Length += sample.LoopLength;

					// Adjust the sample length
					if (sample.Length > 2)
						sample.Length = Math.Max(sample.Length, sample.LoopStart + sample.LoopLength);

					// September by Allister Brimble uses a sample with 0 length, but contains some data. So check for that
					if ((sample.Length == 0 && sampleSizes[i] != 0))
						sample.Length = sampleSizes[i];

					// Volume fix
					if (sample.Volume > 64)
						sample.Volume = 64;

					if (moduleStream.EndOfStream)
					{
						errorMessage = Resources.IDS_SFX_ERR_LOADING_SAMPLEINFO;
						return AgentResult.Error;
					}

					samples[i] = sample;
				}

				// Read the song length
				songLength = moduleStream.Read_UINT8();
				moduleStream.Seek(1, SeekOrigin.Current);

				// Read the orders
				orders = new byte[128];
				int bytesRead = moduleStream.Read(orders, 0, 128);

				if (bytesRead < 128)
				{
					errorMessage = Resources.IDS_SFX_ERR_LOADING_HEADER;
					return AgentResult.Error;
				}

				moduleStream.Seek(4, SeekOrigin.Current);

				// Find highest pattern number
				maxPattern = 0;

				for (int i = 0; i < songLength; i++)
				{
					if (orders[i] > maxPattern)
						maxPattern = orders[i];
				}

				maxPattern++;

				// Allocate pattern array
				patterns = new uint[maxPattern][];

				// Allocate and load patterns
				for (int i = 0; i < maxPattern; i++)
				{
					// Allocate space to hold the pattern
					patterns[i] = new uint[4 * 64];

					// Read the pattern data
					moduleStream.ReadArray_B_UINT32s(patterns[i], 0, 4 * 64);

					if (moduleStream.EndOfStream)
					{
						errorMessage = Resources.IDS_SFX_ERR_LOADING_PATTERNS;
						return AgentResult.Error;
					}
				}

				// Now it's time to read the sample data
				for (int i = 0; i < 31; i++)
				{
					int length = (int)sampleSizes[i];
					if (length != 0)
					{
						samples[i].SampleAddr = moduleStream.ReadSampleData(length, out int readBytes);

						// Check to see if we miss too much from the last sample
						if (readBytes < (length - 512))
						{
							errorMessage = Resources.IDS_SFX_ERR_LOADING_SAMPLES;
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
			playingInfo.Timer++;
			if (playingInfo.Timer == 6)
			{
				// Get the next pattern line
				playingInfo.Timer = 0;
				PlaySound();
			}
			else
			{
				// Run any realtime effects
				MakeEffects(voices[0], VirtualChannels.ModuleChannels[0]);
				MakeEffects(voices[1], VirtualChannels.ModuleChannels[1]);
				MakeEffects(voices[2], VirtualChannels.ModuleChannels[2]);
				MakeEffects(voices[3], VirtualChannels.ModuleChannels[3]);
			}

			// Have we reached the end of the module
			if (endReached)
			{
				OnEndReached((int)playingInfo.TrackPos);
				endReached = false;

				MarkPositionAsVisited((int)playingInfo.TrackPos);
			}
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

				for (int j = 0; j < 4 + 3 * 12; j++)
					frequencies[4 * 12 - 4 + j] = PeriodToFrequency((ushort)Tables.NoteTable[2 * 12 - 4 + j]);

				foreach (Sample sample in samples)
				{
					SampleInfo sampleInfo = new SampleInfo
					{
						Name = sample.Name,
						Flags = SampleInfo.SampleFlag.None,
						Type = SampleInfo.SampleType.Sample,
						Volume = (ushort)(sample.Volume * 4),
						Panning = -1,
						Sample = sample.SampleAddr,
						Length = sample.Length > 2 ? sample.Length : 0,
						NoteFrequencies = frequencies
					};

					if (sample.LoopLength <= 2)
					{
						// No loop
						sampleInfo.LoopStart = 0;
						sampleInfo.LoopLength = 0;
					}
					else
					{
						// Sample loops
						sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
						sampleInfo.LoopStart = sample.LoopStart;
						sampleInfo.LoopLength = sample.LoopLength;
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
				// Number of positions
				case 0:
				{
					description = Resources.IDS_SFX_INFODESCLINE0;
					value = songLength.ToString();
					break;
				}

				// Used patterns
				case 1:
				{
					description = Resources.IDS_SFX_INFODESCLINE1;
					value = maxPattern.ToString();
					break;
				}

				// Supported / used samples
				case 2:
				{
					description = Resources.IDS_SFX_INFODESCLINE2;
					value = "31";
					break;
				}

				// Playing position
				case 3:
				{
					description = Resources.IDS_SFX_INFODESCLINE3;
					value = playingInfo.TrackPos.ToString();
					break;
				}

				// Playing pattern
				case 4:
				{
					description = Resources.IDS_SFX_INFODESCLINE4;
					value = orders[playingInfo.TrackPos].ToString();
					break;
				}

				// Current tempo (Hz)
				case 5:
				{
					description = Resources.IDS_SFX_INFODESCLINE5;
					value = PlayingFrequency.ToString("F2", CultureInfo.InvariantCulture);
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
			return (int)songLength;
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
		private void InitializeSound(int startPosition)
		{
			playingInfo = new GlobalPlayingInfo
			{
				Timer = 0,
				TrackPos = (uint)startPosition,
				PosCounter = 0,
				BreakFlag = false
			};

			endReached = false;

			voices = ArrayHelper.InitializeArray<VoiceInfo>(4);

			// Calculate the frequency to play with
			SetCiaTimerTempo(delay);
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player has allocated
		/// </summary>
		/********************************************************************/
		private void Cleanup()
		{
			patterns = null;
			orders = null;
			samples = null;

			playingInfo = null;
			voices = null;
		}



		/********************************************************************/
		/// <summary>
		/// Get the next pattern line and parse it
		/// </summary>
		/********************************************************************/
		private void PlaySound()
		{
			// Find the pattern address
			uint[] patternAdr = patterns[orders[playingInfo.TrackPos]];

			// Parse the pattern data
			PlayNote(voices[0], VirtualChannels.ModuleChannels[0], patternAdr[playingInfo.PosCounter]);
			PlayNote(voices[1], VirtualChannels.ModuleChannels[1], patternAdr[playingInfo.PosCounter + 1]);
			PlayNote(voices[2], VirtualChannels.ModuleChannels[2], patternAdr[playingInfo.PosCounter + 2]);
			PlayNote(voices[3], VirtualChannels.ModuleChannels[3], patternAdr[playingInfo.PosCounter + 3]);

			// Do we need to break the current pattern?
			if (playingInfo.BreakFlag)
			{
				playingInfo.BreakFlag = false;
				playingInfo.PosCounter = 4 * 63;
			}

			// Go to the next pattern line
			playingInfo.PosCounter += 4;
			if (playingInfo.PosCounter == 4 * 64)
			{
				// Okay, the pattern is done, go to the next pattern
				playingInfo.PosCounter = 0;
				playingInfo.TrackPos++;

				if (playingInfo.TrackPos == songLength)
				{
					// Module is done, loop it
					playingInfo.TrackPos = 0;
				}

				if (HasPositionBeenVisited((int)playingInfo.TrackPos))
					endReached = true;

				MarkPositionAsVisited((int)playingInfo.TrackPos);

				ShowSongPosition();
				ShowPattern();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Parse one channel pattern line
		/// </summary>
		/********************************************************************/
		private void PlayNote(VoiceInfo voiceInfo, IModuleChannel channel, uint patternData)
		{
			// Remember the pattern data
			voiceInfo.PatternData = patternData;

			// If there is a PIC command, don't parse the pattern data
			if ((patternData & 0xffff0000) != 0xfffd0000)
			{
				// Get the sample number
				byte sampleNum = (byte)((patternData & 0x0000f000) >> 12);
				if ((patternData & 0x10000000) != 0)
					sampleNum += 16;

				if (sampleNum != 0)
				{
					Sample curSample = samples[sampleNum - 1];

					// Get the sample information
					voiceInfo.SampleNumber = (short)(sampleNum - 1);
					voiceInfo.Sample = curSample.SampleAddr;
					voiceInfo.SampleLen = curSample.Length;
					voiceInfo.Volume = curSample.Volume;
					voiceInfo.LoopStart = curSample.LoopStart;
					voiceInfo.LoopLength = curSample.LoopLength;

					// Get current volume
					short volume = (short)voiceInfo.Volume;

					// Any volume effects
					switch ((patternData & 0x00000f00) >> 8)
					{
						// Change volume up
						case 5:
						{
							volume += (short)(patternData & 0x000000ff);
							if (volume > 64)
								volume = 64;

							break;
						}

						// Change volume down
						case 6:
						{
							volume -= (short)(patternData & 0x000000ff);
							if (volume < 0)
								volume = 0;

							break;
						}
					}

					// Change the volume on the channel
					channel.SetAmigaVolume((ushort)volume);
				}
			}

			// Do we have a pattern PIC command?
			if ((patternData & 0xffff0000) == 0xfffd0000)
			{
				voiceInfo.PatternData &= 0xffff0000;
				return;
			}

			if ((patternData & 0xffff0000) == 0)
				return;

			// Stop sliding and stepping
			voiceInfo.SlideSpeed = 0;
			voiceInfo.StepValue = 0;

			// Get the period
			voiceInfo.CurrentNote = (ushort)(((patternData & 0xffff0000) >> 16) & 0xefff);

			// Do we have a pattern STP command?
			if ((patternData & 0xffff0000) == 0xfffe0000)
			{
				channel.Mute();
				return;
			}

			// Do we have a pattern BRK command?
			if ((patternData & 0xffff0000) == 0xfffc0000)
			{
				playingInfo.BreakFlag = true;
				voiceInfo.PatternData &= 0xefffffff;
				return;
			}

			// Do we have a pattern ??? command?
			if ((patternData & 0xffff0000) == 0xfffb0000)
			{
				voiceInfo.PatternData &= 0xefffffff;
				return;
			}

			// Play the note
			if (voiceInfo.Sample != null)
			{
				channel.PlaySample(voiceInfo.SampleNumber, voiceInfo.Sample, 0, voiceInfo.SampleLen);
				channel.SetAmigaPeriod(voiceInfo.CurrentNote);

				if (voiceInfo.LoopLength > 2)
					channel.SetLoop(voiceInfo.LoopStart, voiceInfo.LoopLength);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Runs all the realtime effects
		/// </summary>
		/********************************************************************/
		private void MakeEffects(VoiceInfo voiceInfo, IModuleChannel channel)
		{
			if (voiceInfo.StepValue != 0)
			{
				// Well, we need to pitch step the note
				if (voiceInfo.StepValue < 0)
				{
					// Step it up
					voiceInfo.StepNote = (ushort)(voiceInfo.StepNote + voiceInfo.StepValue);

					if (voiceInfo.StepNote <= voiceInfo.StepEndNote)
					{
						voiceInfo.StepValue = 0;
						voiceInfo.StepNote = voiceInfo.StepEndNote;
					}
				}
				else
				{
					// Step it down
					voiceInfo.StepNote = (ushort)(voiceInfo.StepNote + voiceInfo.StepValue);

					if (voiceInfo.StepNote >= voiceInfo.StepEndNote)
					{
						voiceInfo.StepValue = 0;
						voiceInfo.StepNote = voiceInfo.StepEndNote;
					}
				}

				// Set the new period on the channel
				voiceInfo.CurrentNote = voiceInfo.StepNote;
				channel.SetAmigaPeriod(voiceInfo.CurrentNote);
			}
			else
			{
				if (voiceInfo.SlideSpeed != 0)
				{
					ushort value = (ushort)(voiceInfo.SlideParam & 0x0f);

					if (value != 0)
					{
						if (++voiceInfo.SlideControl == value)
						{
							voiceInfo.SlideControl = 0;
							value = (ushort)((voiceInfo.SlideParam << 4) << 3);

							if (!voiceInfo.SlideDirection)
							{
								voiceInfo.SlidePeriod += 8;
								value += voiceInfo.SlideSpeed;

								if (value == voiceInfo.SlidePeriod)
									voiceInfo.SlideDirection = true;
							}
							else
							{
								voiceInfo.SlidePeriod -= 8;
								value -= voiceInfo.SlideSpeed;

								if (value == voiceInfo.SlidePeriod)
									voiceInfo.SlideDirection = false;
							}

							// Set the new period on the channel
							voiceInfo.CurrentNote = voiceInfo.SlidePeriod;
							channel.SetAmigaPeriod(voiceInfo.SlidePeriod);
						}
					}
				}

				// Well, do we have any effects we need to run
				switch ((voiceInfo.PatternData & 0x00000f00) >> 8)
				{
					// Arpeggio
					case 1:
					{
						Arpeggio(voiceInfo, channel);
						break;
					}

					// Pitchbend
					case 2:
					{
						ushort newPeriod;

						short bendValue = (short)((voiceInfo.PatternData & 0x000000f0) >> 4);
						if (bendValue != 0)
							newPeriod = (ushort)(((voiceInfo.PatternData & 0xefff0000) >> 16) + bendValue);
						else
						{
							bendValue = (short)(voiceInfo.PatternData & 0x0000000f);
							if (bendValue != 0)
								newPeriod = (ushort)(((voiceInfo.PatternData & 0xefff0000) >> 16) - bendValue);
							else
								break;
						}

						// Play the new period
						channel.SetAmigaPeriod(newPeriod);

						// Put the new period into the pattern data
						voiceInfo.PatternData = (voiceInfo.PatternData & 0x1000ffff) | ((uint)newPeriod << 16);
						break;
					}

					// LedOn (filter off!)
					//
					// There is a little bug in the original player. They has
					// exchanged the on/off, so the effect names does not
					// match what they actually do :)
					case 3:
					{
						AmigaFilter = false;
						break;
					}

					// LedOff (filter on!)
					case 4:
					{
						AmigaFilter = true;
						break;
					}

					// SetStepUp
					case 7:
					{
						StepFinder(voiceInfo, false);
						break;
					}

					// SetStepDown
					case 8:
					{
						StepFinder(voiceInfo, true);
						break;
					}

					// Auto slide
					//
					// There is none of the official player sources that implement this
					// effect, but "Alcatrash" by Kerni uses it. Found a implementation
					// of it in Flod 4.1, which this is based on
					case 9:
					{
						voiceInfo.SlideSpeed = voiceInfo.SlidePeriod = voiceInfo.CurrentNote;
						voiceInfo.SlideParam = (ushort)(voiceInfo.PatternData & 0x000000ff);
						voiceInfo.SlideDirection = false;
						voiceInfo.SlideControl = 0;
						break;
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Parse and run the arpeggio effect
		/// </summary>
		/********************************************************************/
		private void Arpeggio(VoiceInfo voiceInfo, IModuleChannel channel)
		{
			short index;

			// Find out which period to play
			switch (playingInfo.Timer)
			{
				case 1:
				case 5:
				{
					index = (short)((voiceInfo.PatternData & 0x000000f0) >> 4);
					break;
				}

				case 2:
				case 4:
				{
					index = (short)(voiceInfo.PatternData & 0x0000000f);
					break;
				}

				default:
				{
					channel.SetAmigaPeriod(voiceInfo.CurrentNote);
					return;
				}
			}

			// Got the index, now find the period
			int note = 20;
			for (;;)
			{
				// Couldn't find the period, so no arpeggio :(
				if (Tables.NoteTable[note] == -1)
					return;

				// Found the period, break the loop
				if (Tables.NoteTable[note] == voiceInfo.CurrentNote)
					break;

				// Get the next period
				note++;
			}

			// Set the period
			channel.SetAmigaPeriod((ushort)Tables.NoteTable[note + index]);
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the step values
		/// </summary>
		/********************************************************************/
		private void StepFinder(VoiceInfo voiceInfo, bool stepDown)
		{
			// Find the step value and the end index
			short stepValue = (short)(voiceInfo.PatternData & 0x0000000f);
			short endIndex = (short)((voiceInfo.PatternData & 0x000000f0) >> 4);

			if (stepDown)
				stepValue = (short)-stepValue;
			else
				endIndex = (short)-endIndex;

			voiceInfo.StepNote = voiceInfo.CurrentNote;
			voiceInfo.StepValue = stepValue;

			// Find the period in the period table
			int note = 20;
			for (;;)
			{
				// Couldn't find the period, so don't really step anywhere
				if (Tables.NoteTable[note] == -1)
				{
					voiceInfo.StepEndNote = voiceInfo.CurrentNote;
					return;
				}

				// Found the period, break the loop
				if (Tables.NoteTable[note] == voiceInfo.CurrentNote)
					break;

				// Get the next period
				note++;
			}

			// Get the end note
			voiceInfo.StepEndNote = (ushort)Tables.NoteTable[note + endIndex];
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current song position
		/// </summary>
		/********************************************************************/
		private void ShowSongPosition()
		{
			OnModuleInfoChanged(InfoPositionLine, playingInfo.TrackPos.ToString());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with pattern number
		/// </summary>
		/********************************************************************/
		private void ShowPattern()
		{
			OnModuleInfoChanged(InfoPatternLine, orders[playingInfo.TrackPos].ToString());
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
		}
		#endregion
	}
}
