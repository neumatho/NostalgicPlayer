/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;

namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal partial class SynTrackerWorker : ModulePlayerWithSubSongDurationAgentBase
	{
		private SinglePositionInfo[][] positionLists;
		private TrackLine[][] tracks;
		private Sample[] samples;

		// Because some modules reference to wave tables inside sample data,
		// the easiest way to handle this is just to load all the samples
		// into one big block and use offsets into it
		private sbyte[] allSamples;

		private ushort maxPos;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private bool endReached;

		private const int InfoPositionLine = 3;
		private const int InfoTrackLine = 4;
		private const int InfoSpeedLine = 5;

		#region Identify
		/********************************************************************/
		/// <summary>
		/// Returns the file extensions that identify this player
		/// </summary>
		/********************************************************************/
		public override string[] FileExtensions => [ "synmod" ];



		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		public override AgentResult Identify(PlayerFileInfo fileInfo)
		{
			return CheckModule(fileInfo.ModuleStream);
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
			try
			{
				return LoadModule(fileInfo.ModuleStream, out errorMessage) ? AgentResult.Ok : AgentResult.Error;
			}
			catch (Exception)
			{
				Cleanup();
				throw;
			}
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
			MarkPositionAsVisited(0);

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
			PlayModule();

			if (endReached)
			{
				OnEndReachedOnAllChannels(playingInfo.Position);
				endReached = false;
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

				for (int j = 0; j < Tables.Periods.Length; j++)
					frequencies[12 + j] = PeriodToFrequency(Tables.Periods[j]);

				for (int i = 0; i < 16; i++)
				{
					Instrument instr = (Instrument)samples[i];

					SampleInfo sampleInfo = new SampleInfo
					{
						Type = SampleInfo.SampleType.Synthesis,
						Name = instr.Name,
						Flags = SampleInfo.SampleFlag.None,
						Volume = (ushort)(instr.Volume * 4),
						Panning = -1,
						Length = 0,
						LoopStart = 0,
						LoopLength = 0,
						Sample = null,
						NoteFrequencies = frequencies
					};

					yield return sampleInfo;
				}

				for (int i = 16; i < 32; i++)
				{
					Sample sample = samples[i];

					SampleInfo sampleInfo = new SampleInfo
					{
						Type = SampleInfo.SampleType.Sample,
						Name = sample.Name,
						Flags = SampleInfo.SampleFlag.None,
						Volume = (ushort)(sample.Volume * 4),
						Panning = -1,
						Sample = allSamples,
						SampleStartOffset = (uint)sample.SampleOffset,
						SampleOffset = sample.SampleStart,
						Length = sample.Length * 2U,
						NoteFrequencies = frequencies
					};

					if (sample.LoopLength != 0)
					{
						sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
						sampleInfo.LoopStart = sample.LoopStart;
						sampleInfo.LoopLength = sample.LoopLength * 2U;
					}
					else
					{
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
				// Number of positions
				case 0:
				{
					description = Resources.IDS_SYN_INFODESCLINE0;
					value = maxPos.ToString();
					break;
				}

				// Used tracks
				case 1:
				{
					description = Resources.IDS_SYN_INFODESCLINE1;
					value = tracks.Length.ToString();
					break;
				}

				// Supported / used samples
				case 2:
				{
					description = Resources.IDS_SYN_INFODESCLINE2;
					value = "32";
					break;
				}

				// Playing positions
				case 3:
				{
					description = Resources.IDS_SYN_INFODESCLINE3;
					value = FormatPosition();
					break;
				}

				// Playing tracks
				case 4:
				{
					description = Resources.IDS_SYN_INFODESCLINE4;
					value = FormatTracks();
					break;
				}

				// Current speed
				case 5:
				{
					description = Resources.IDS_SYN_INFODESCLINE5;
					value = FormatSpeed();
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
		/// Return the total number of positions. You only need to derive
		/// from this method, if your player have one position list for all
		/// channels and can restart on another position than 0
		/// </summary>
		/********************************************************************/
		protected override int GetTotalNumberOfPositions()
		{
			return maxPos;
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
			playingInfo = new GlobalPlayingInfo
			{
				Speed = 6,
				SpeedCounter = 0,

				Position = 0,
				LastPosition = 0,
				Break = -1,
				TrackPosition = 0
			};

			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = new VoiceInfo
				{
					ChannelNumber = i,

					TrackNumber = positionLists[i][0].TrackNumber,

					ActiveNote = 0,
					OldInstrumentNumber = 0,

					ArpeggioSpeed = 1,
					ArpeggioCount = 0,
					ArpeggioStep = 0,
					OldArpeggio = 0,
					ArpeggioPeriod1 = 0,
					ArpeggioPeriod2 = 0,
					ArpeggioPeriod3 = 0,

					SlidePeriod = 0,

					ActivePortamento = 0,

					VibratoWaveform = null,
					VibratoOffset = 0,
					VibratoPercent = 0,
					VibratoSpeed = 0,

					SubVolume = 0,

					SynthMode = false,
					Instrument = null,

					VolumeEnvelope = null,
					VolumeEnvelopeStep = 0,
					VolumeEnvelopeCount = 0,
					VolumeEnvelopePercent = 0,

					SmoothStep = 4,
					SmoothCount = 0,

					MixSpeed = 0,
					MixCount = 0,
					MixDirection = 0,
					MixOffset = 0,

					MaxVolume = 0,
					CurrentVolume = 0,

					RetrigSample = false,
					SampleData = null,
					SampleStart = 0,
					SampleLength = 0,
					LoopStart = 0,
					LoopLength = 0,

					WaveBuffer = new sbyte[32],
					RealWave = new sbyte[32]
				};

				voices[i] = voiceInfo;
			}

			endReached = false;
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player have allocated
		/// </summary>
		/********************************************************************/
		private void Cleanup()
		{
			playingInfo = null;
			voices = null;

			positionLists = null;
			tracks = null;
			samples = null;
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current song position
		/// </summary>
		/********************************************************************/
		private void ShowPosition()
		{
			OnModuleInfoChanged(InfoPositionLine, FormatPosition());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current tracks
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
			OnModuleInfoChanged(InfoSpeedLine, FormatSpeed());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with all dynamic values
		/// </summary>
		/********************************************************************/
		private void UpdateModuleInformation()
		{
			ShowPosition();
			ShowTracks();
			ShowSpeed();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing position
		/// </summary>
		/********************************************************************/
		private string FormatPosition()
		{
			return playingInfo.Position.ToString();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing tracks
		/// </summary>
		/********************************************************************/
		private string FormatTracks()
		{
			return FormatChannelValues(4, i => voices[i].TrackNumber);
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the current speed
		/// </summary>
		/********************************************************************/
		private string FormatSpeed()
		{
			return playingInfo.Speed.ToString();
		}
		#endregion
	}
}
