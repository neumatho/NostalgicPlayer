/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal partial class TheMusicalEnlightenmentWorker : ModulePlayerWithSubSongDurationAgentBase
	{
		private List<SongInfo> subSongs;
		private Sample[] samples;
		private Arpeggio[] arpeggios;
		private sbyte[][] lfos;
		private Position[] positionList;
		private Track[] tracks;
		private FxLine[][] fxs;

		private string songName;

		private SongInfo currentSong;
		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private bool endReached;

		private const int InfoPositionLine = 3;
		private const int InfoTrackLine = 4;

		/********************************************************************/
		/// <summary>
		/// Tells which virtual channels the play want to use
		/// </summary>
		/********************************************************************/
		public override VirtualChannelType VirtualChannelType => VirtualChannelType.Paula;

		#region Identify
		/********************************************************************/
		/// <summary>
		/// Returns the file extensions that identify this player
		/// </summary>
		/********************************************************************/
		public override string[] FileExtensions => [ "tme" ];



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

			InitializeSound(songNumber);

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
				OnEndReached();
				endReached = false;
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
		/// Return information about sub-songs
		/// </summary>
		/********************************************************************/
		public override SubSongInfo SubSongs => new SubSongInfo(subSongs.Count, 0);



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

				for (int j = 0; j < 3 * 12; j++)
					frequencies[(4 * 12) + j] = PeriodToFrequency(Tables.Periods[j]);

				for (int i = 0; i < 32; i++)
				{
					Sample sample = samples[i];

					SampleInfo sampleInfo = new SampleInfo
					{
						Type = SampleInfo.SampleType.Sample,
						Name = sample.Name,
						Flags = SampleInfo.SampleFlag.None,
						Volume = (ushort)(sample.Volume * 4),
						Panning = -1,
						Sample = sample.SampleData,
						Length = (uint)(sample.SampleData?.Length ?? 0),
						NoteFrequencies = frequencies
					};

					if (sample.LoopLength > 1)
					{
						sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
						sampleInfo.LoopStart = sample.LoopStart * 2U;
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
					description = Resources.IDS_TME_INFODESCLINE0;
					value = (currentSong.EndPosition - currentSong.StartPosition).ToString();
					break;
				}

				// Used tracks
				case 1:
				{
					description = Resources.IDS_TME_INFODESCLINE1;
					value = tracks.Length.ToString();
					break;
				}

				// Supported / used samples
				case 2:
				{
					description = Resources.IDS_TME_INFODESCLINE2;
					value = "32";
					break;
				}

				// Playing positions
				case 3:
				{
					description = Resources.IDS_TME_INFODESCLINE3;
					value = FormatPosition();
					break;
				}

				// Playing tracks
				case 4:
				{
					description = Resources.IDS_TME_INFODESCLINE4;
					value = FormatTracks();
					break;
				}

				// Current speed
				case 5:
				{
					description = Resources.IDS_TME_INFODESCLINE5;
					value = currentSong.Speed.ToString();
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
			InitializeSound(subSong);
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
			return currentSong.EndPosition - currentSong.StartPosition;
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
		private void InitializeSound(int subSong)
		{
			currentSong = subSongs[subSong];

			playingInfo = new GlobalPlayingInfo
			{
				SpeedCounter = currentSong.Speed,
				CurrentPositionIndex = currentSong.StartPosition,

				TrackCounter = 33
			};

			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = new VoiceInfo
				{
					EnableDma = false,

					TrackNumber = 0,
					Track = null,
					TrackPosition = 0,

					SampleTranspose = 0,
					NoteTranspose = 0,

					SampleNumber = -1,
					Sample = null,

					NoUse = false,

					BaseVolume = 0,
					EgPhase = 0,
					EgVolume = 0,
					EgToVolume = 0,
					EgCount = 0,

					BaseArpNote = 0,
					DoArpeggio = 0,
					ArpOnce = 0,
					ArpBlow = false,
					ArpCount = 0,
					ArpSpeed = 0,
					ArpAt = 0,
					ArpLength = 0,
					Arpeggio = null,

					SimpleGlideAdd = 0,
					GlideCount = 0,
					ToPeriod = 0,

					WaitForFx = false,
					FxCount = 0,
					Fx = null,
					FxPosition = 0,

					SamplePhase = 0,
					SampleData = null,
					SampleStart = 0,
					SampleLength = 0,
					Period = 0,
					Volume = 0
				};

				SinglePositionInfo pos = positionList[currentSong.StartPosition].PositionInfo[i];
				voiceInfo.TrackNumber = pos.Track;
				voiceInfo.Track = tracks[voiceInfo.TrackNumber];
				voiceInfo.TrackPosition = 0;
				voiceInfo.SampleTranspose = pos.SampleTranspose;
				voiceInfo.NoteTranspose = pos.NoteTranspose;

				voices[i] = voiceInfo;
			}

			AmigaFilter = currentSong.EnableFilter;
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

			currentSong = null;

			subSongs = null;
			samples = null;
			arpeggios = null;
			lfos = null;
			positionList = null;
			tracks = null;
			fxs = null;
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
		/// Will update the module information with all dynamic values
		/// </summary>
		/********************************************************************/
		private void UpdateModuleInformation()
		{
			ShowPosition();
			ShowTracks();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing position
		/// </summary>
		/********************************************************************/
		private string FormatPosition()
		{
			return (playingInfo.CurrentPositionIndex - currentSong.StartPosition).ToString();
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
		#endregion
	}
}
