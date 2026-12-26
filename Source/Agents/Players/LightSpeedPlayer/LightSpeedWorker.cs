/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers;
using Polycode.NostalgicPlayer.Kit.Bases;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer
{
	/// <summary>
	/// Main worker class
	/// </summary>
	internal partial class LightSpeedWorker : ModulePlayerWithSubSongDurationAgentBase
	{
		private static readonly Dictionary<Guid, ModuleType> moduleTypeLookup = new Dictionary<Guid, ModuleType>
		{
			{ LightSpeed.Agent1Id, ModuleType.Standard },
			{ LightSpeed.Agent2Id, ModuleType.Micro }
		};

		private readonly ModuleType currentModuleType;

		private ushort version;

		private ushort rewindValue;
		private ushort setBpmValue;
		private ushort getPosValue;
		private uint wordStreamLoopPoint;
		private uint byteStreamLoopPoint;
		private ushort defaultBpm;

		private Sample[] samples;
		private sbyte[] sampleData;

		// Standard format streams
		private ushort[] commands;
		private ushort[] wordStream;
		private byte[] byteStream;

		// Micro format streams
		private VoiceStream[] voiceStreams;

		private GlobalPlayingInfo playingInfo;
		private VoiceInfo[] voices;

		private bool endReached;

		private const int InfoTempoLine = 1;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public LightSpeedWorker(Guid typeId)
		{
			if (!moduleTypeLookup.TryGetValue(typeId, out currentModuleType))
				currentModuleType = ModuleType.Unknown;
		}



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
		public override string[] FileExtensions => [ "lsmusic" ];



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
			if (currentModuleType == ModuleType.Standard)
				PlayStandardModule();
			else if (currentModuleType == ModuleType.Micro)
				PlayMicroModule();

			if (endReached)
			{
				endReached = false;
				OnEndReached();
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

				for (int i = 0; i < 3 * 12; i++)
					frequencies[(4 * 12) + i] = PeriodToFrequency(Tables.Periods[i]);

				foreach (Sample sample in samples)
				{
					SampleInfo sampleInfo = new SampleInfo
					{
						Name = string.Empty,
						Flags = SampleInfo.SampleFlag.None,
						Type = SampleInfo.SampleType.Sample,
						Volume = 256,
						Panning = -1,
						Sample = sampleData,
						SampleStartOffset = sample.StartOffset,
						SampleOffset = 0,
						Length = (uint)sample.Length * 2,
						NoteFrequencies = frequencies
					};

					if (sample.LoopLength > 1)
					{
						int loopStart = (int)(sample.LoopStartOffset - sample.StartOffset);
						uint loopLength = sample.LoopLength * 2U;

						if (loopStart < 0)
						{
							loopStart = 0;
							loopLength = sampleInfo.Length;
						}

						sampleInfo.LoopStart = (uint)loopStart;
						sampleInfo.LoopLength = loopLength;
						sampleInfo.Flags |= SampleInfo.SampleFlag.Loop;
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
				// Used samples
				case 0:
				{
					description = Resources.IDS_LS_INFODESCLINE0;
					value = samples.Length.ToString();
					break;
				}

				// Current tempo (BPM)
				case 1:
				{
					description = Resources.IDS_LS_INFODESCLINE1;
					value = FormatTempo();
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
		protected override void InitDuration(int songNumber)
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

			foreach (IPaulaChannel channel in VirtualChannels.PaulaChannels)
				channel.SetDma(false);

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
				CurrentBpm = defaultBpm,

				WordStreamPosition = 0,
				ByteStreamPosition = 0
			};

			endReached = false;

			voices = new VoiceInfo[4];

			for (int i = 0; i < 4; i++)
			{
				VoiceInfo voiceInfo = new VoiceInfo
				{
					CurrentSample = null,

					CommandPosition = 0,
					SamplePosition = 0,
					VolumePosition = 0,
					PeriodPosition = 0,

					SetSampleLoop = false
				};

				voices[i] = voiceInfo;
			}

			SetBpmTempo(defaultBpm);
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
			sampleData = null;

			commands = null;
			wordStream = null;
			byteStream = null;

			voiceStreams = null;
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with current tempo
		/// </summary>
		/********************************************************************/
		private void ShowTempo()
		{
			OnModuleInfoChanged(InfoTempoLine, FormatTempo());
		}



		/********************************************************************/
		/// <summary>
		/// Will update the module information with all dynamic values
		/// </summary>
		/********************************************************************/
		private void UpdateModuleInformation()
		{
			ShowTempo();
		}



		/********************************************************************/
		/// <summary>
		/// Return a string containing the current tempo
		/// </summary>
		/********************************************************************/
		private string FormatTempo()
		{
			return playingInfo.CurrentBpm.ToString();
		}
		#endregion
	}
}
