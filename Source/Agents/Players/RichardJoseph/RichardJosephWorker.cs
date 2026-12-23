/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;

namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal partial class RichardJosephWorker : ModulePlayerWithSubSongDurationAgentBase
	{
		private Sample[] samples;
		private Envelope[] envelopes;
		private List<SongInfo> subSongs;
		private Dictionary<byte, byte[]> positionLists;
		private Dictionary<byte, byte[]> tracks;
		private sbyte[] sampleData;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private const int InfoPositionLengthLine = 0;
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
		public override string[] FileExtensions => [ "rjp", "sng" ];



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
				return LoadModule(fileInfo, out errorMessage) ? AgentResult.Ok : AgentResult.Error;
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

			if (HasEndReached)
				RestartSong();
		}
		#endregion

		#region Information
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

				for (int i = 0; i < 3; i++)
				{
					for (int j = 0; j < 12; j++)
						frequencies[(4 * 12) + (i * 12) + j] = PeriodToFrequency(Tables.Periods[(i * 12) + (11 - j)]);
				}

				// Skip the first sample, since this will always be an empty one
				for (int i = 1; i < samples.Length; i++)
				{
					Sample sample = samples[i];

					uint length = sample.SampleLength * 2U;

					if ((sample.SampleOffset >= sampleData.Length) || ((sample.SampleOffset + sample.SampleStart + length) > sampleData.Length))
						continue;

					SampleInfo sampleInfo = new SampleInfo
					{
						Type = SampleInfo.SampleType.Sample,
						Name = string.Empty,
						Flags = SampleInfo.SampleFlag.None,
						Volume = (ushort)(sample.Volume * 4),
						Panning = -1,
						Sample = sampleData,
						SampleStartOffset = sample.SampleOffset,
						SampleOffset = sample.SampleStart,
						Length = sample.SampleLength * 2U,
						NoteFrequencies = frequencies
					};

					if (sample.LoopLength > 1)
					{
						sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
						sampleInfo.LoopStart = sample.LoopStart * 2U;
						sampleInfo.LoopLength = sample.LoopLength * 2U;

						if ((sampleInfo.LoopStart + sampleInfo.LoopLength) > sampleInfo.Length)
							sampleInfo.Length = sampleInfo.LoopStart + sampleInfo.LoopLength;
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
					description = Resources.IDS_RJ_INFODESCLINE0;
					value = FormatPositionLengths();
					break;
				}

				// Used tracks
				case 1:
				{
					description = Resources.IDS_RJ_INFODESCLINE1;
					value = (tracks.Max(x => x.Key) + 1).ToString();
					break;
				}

				// Used samples
				case 2:
				{
					description = Resources.IDS_RJ_INFODESCLINE2;
					value = (samples.Length - 1).ToString();
					break;
				}

				// Playing positions
				case 3:
				{
					description = Resources.IDS_RJ_INFODESCLINE3;
					value = FormatPositions();
					break;
				}

				// Playing tracks
				case 4:
				{
					description = Resources.IDS_RJ_INFODESCLINE4;
					value = FormatTracks();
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
			SongInfo song = subSongs[subSong];

			playingInfo = new GlobalPlayingInfo
			{
				SpeedFlag = 13,
				ExtraTick = 0,
				HalfSpeed = false
			};

			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = new VoiceInfo
				{
					ChannelNumber = i,

					Enabled = false,

					PositionList = null,
					PositionListIndex = 0,

					TrackNumber = 0,
					Track = null,
					TrackIndex = 0,

					Speed = 6,
					SpeedCounter = 1,
					NoteLengthInRows = 0,
					RowCounter = 1,

					SetDma = false,
					SetLoop = false,
					SampleNumber = 0,
					Sample = null,
					SampleStart = 0,
					LoopStart = 0,
					LoopLength = 0,

					BasicPeriod = 0,
					CurrentPeriod = 0,

					ChannelVolume = 0,
					WorkVolume = 0,

					Envelope = null,
					EnvelopeState = 0,
					EnvelopeDelta = 0,
					EnvelopeCounter = 0,
					EnvelopeDuration = 0,
					EnvelopeDestination = 0,
					CurrentEnvelopeValue = 0,

					VibratoStart = 0,
					VibratoLoopStart = 0,
					VibratoEndPosition = 0,
					VibratoPosition = 0,

					TremoloStart = 0,
					TremoloLoopStart = 0,
					TremoloEndPosition = 0,
					TremoloPosition = 0,

					PortamentoSet = false,
					PortamentoCounter = 0,
					PortamentoAccumulator = 0,
				};

				PrepareChannel(voiceInfo, song.PositionLists[i]);

				voices[i] = voiceInfo;
			}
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

			samples = null;
			envelopes = null;
			subSongs = null;
			positionLists = null;
			tracks = null;
			sampleData = null;
		}



		/********************************************************************/
		/// <summary>
		/// Will initialize the channel position/track variables
		/// </summary>
		/********************************************************************/
		private void PrepareChannel(VoiceInfo voiceInfo, byte positionListNumber)
		{
			if (positionListNumber == 0)
			{
				OnEndReached(voiceInfo.ChannelNumber);
				return;
			}

			voiceInfo.Enabled = true;

			voiceInfo.PositionList = positionLists[positionListNumber];
			voiceInfo.PositionListIndex = 1;

			voiceInfo.TrackNumber = voiceInfo.PositionList[0];
			voiceInfo.Track = tracks[voiceInfo.TrackNumber];
			voiceInfo.TrackIndex = 0;
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current position lengths
		/// </summary>
		/********************************************************************/
		private void ShowPositionLengths()
		{
			OnModuleInfoChanged(InfoPositionLengthLine, FormatPositionLengths());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current song position
		/// </summary>
		/********************************************************************/
		private void ShowPositions()
		{
			OnModuleInfoChanged(InfoPositionLine, FormatPositions());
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
			ShowPositionLengths();
			ShowPositions();
			ShowTracks();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the songs position lengths
		/// </summary>
		/********************************************************************/
		private string FormatPositionLengths()
		{
			return FormatChannelValues(4, i =>
			{
				if (voices[i].PositionList == null)
					return "-";

				int endMarkIndex = voices[i].PositionList.IndexOf((byte)0);
				return endMarkIndex.ToString();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the playing position
		/// </summary>
		/********************************************************************/
		private string FormatPositions()
		{
			return FormatChannelValues(4, i => (voices[i].PositionListIndex > 0) && voices[i].Enabled ? (voices[i].PositionListIndex - 1).ToString() : "-");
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
