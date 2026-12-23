/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal partial class FollinPlayerIIWorker : ModulePlayerWithSubSongDurationAgentBase
	{
		private List<SongInfo> subSongs;
		private Dictionary<uint, byte[]> tracks;
		private Dictionary<uint, Sample> samples;

		private int currentSong;
		private VoiceInfo[] voices;

		private Dictionary<int, TimeSpan>[,] trackTimes;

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
		public override string[] FileExtensions => [ "tf" ];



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
		/// Initializes the player
		/// </summary>
		/********************************************************************/
		public override bool InitPlayer(out string errorMessage)
		{
			if (!base.InitPlayer(out errorMessage))
				return false;

			trackTimes = ArrayHelper.Initialize2DArray<Dictionary<int, TimeSpan>>(subSongs.Count, 4);

			return true;
		}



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

				for (int i = 0; i < 2 + (8 * 12) - 1; i++)
					frequencies[(2 * 12) - 2 + i] = PeriodToFrequency(Tables.Periods[i]);

				foreach (Sample sample in samples.Values.OrderBy(x => x.SampleNumber))
				{
					SampleInfo sampleInfo = new SampleInfo
					{
						Name = string.Empty,
						Flags = SampleInfo.SampleFlag.None,
						Volume = 256,
						Panning = -1,
						LoopStart = 0,
						LoopLength = 0,
						NoteFrequencies = frequencies
					};

					if (sample.Type == 0)
					{
						sampleInfo.Type = SampleInfo.SampleType.Sample;
						sampleInfo.Length = (uint)sample.SampleData.Length;
						sampleInfo.Sample = sample.SampleData;
					}
					else
					{
						sampleInfo.Type = SampleInfo.SampleType.Synthesis;
						sampleInfo.Length = 0;
						sampleInfo.Sample = null;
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
				// Used tracks
				case 0:
				{
					description = Resources.IDS_TF_INFODESCLINE0;
					value = tracks.Count.ToString();
					break;
				}

				// Used samples
				case 1:
				{
					description = Resources.IDS_TF_INFODESCLINE1;
					value = samples.Count.ToString();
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
			sbyte[][] pulseWaveformSamples = samples.Values.Where(x => x.Type != 0).OrderBy(x => x.SampleNumber).Select(x => x.SampleData).ToArray();

			return new Snapshot(voices, pulseWaveformSamples);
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
			Snapshot clonedSnapshot = new Snapshot(currentSnapshot.Voices, currentSnapshot.PulseWaveforms);

			voices = clonedSnapshot.Voices;

			Sample[] pulseWaveformSamples = samples.Values.Where(x => x.Type != 0).OrderBy(x => x.SampleNumber).ToArray();

			for (int i = 0; i < pulseWaveformSamples.Length; i++)
				pulseWaveformSamples[i].SampleData = ArrayHelper.CloneArray(clonedSnapshot.PulseWaveforms[i]);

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
			currentSong = subSong;
			SongInfo song = subSongs[subSong];

			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = new VoiceInfo
				{
					ChannelNumber = i,
					RestartTime = null,

					Enabled = i < song.ChannelsUsed,

					Track = tracks[song.TrackOffsets[i]],
					TrackPosition = 0,
					LoopCounter = 0,
					LoopStartPosition = 0,

					SampleNumber = 0,
					SampleFlags = 0,
					Sample = null,
					PendingLoop = false,

					FixedNoteDuration = 0,
					NoteTickCounter = 1,
					IgnoreTranspose = false,
					Transpose = 0,
					Note = 0,
					Period = 0,

					PwmSpeed = 0,
					PwmSpeedCounter = 0,
					PwmPosition = 0,
					PwmDirection = false,

					EnvelopeEnabled = false,
					EnvelopeStartPhase = VoiceInfo.EnvelopeState.Attack,
					EnvelopeStartVolume = 0,
					EnvelopePhase = VoiceInfo.EnvelopeState.Attack,
					EnvelopeCounter = 0,
					EnvelopeVolume = 0,
					EnvelopeStepValue = 0,
					AttackSpeed = 0,
					DecaySpeed = 0,
					SustainLevel = 0,

					VibratoStartDirection = false,
					VibratoSpeed = 0,
					VibratoSpeedCounter = 0,
					VibratoDepth = 0,
					VibratoTrillDirection = false,
					VibratoHalfPeriodSpeed = 0,
					VibratoHalfPeriodSpeedCounter = 0,

					TrillSpeed1 = 0,
					TrillSpeed2 = 0,
					TrillSpeedCounter = 0,
					TrillStepValue = 0,

					PortamentoSpeed = 0,
					PortamentoTargetNote = 0
				};

				voices[i] = voiceInfo;
			}

			// Clear all pulse waveform sample data
			foreach (Sample sample in samples.Values.Where(x => x.Type != 0))
				Array.Clear(sample.SampleData);
		}



		/********************************************************************/
		/// <summary>
		/// Frees all the memory the player have allocated
		/// </summary>
		/********************************************************************/
		private void Cleanup()
		{
			voices = null;

			subSongs = null;
			tracks = null;
			samples = null;

			trackTimes = null;
		}
		#endregion
	}
}
