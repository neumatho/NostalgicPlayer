/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Events;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Library.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound
{
	/// <summary>
	/// All the different mixer types implement this interface
	/// </summary>
	internal interface IMixer
	{
		/// <summary>
		/// Event called for each second the module has played
		/// </summary>
		event ClockUpdatedEventHandler ClockUpdated;

		/// <summary>
		/// Event called when the position change
		/// </summary>
		event EventHandler PositionChanged;

		/// <summary>
		/// Event called when the player update some module information
		/// </summary>
		event ModuleInfoChangedEventHandler ModuleInfoChanged;

		/// <summary>
		/// Initialize the mixing routines
		/// </summary>
		bool Initialize(PlayerConfiguration playerConfiguration, out string errorMessage);

		/// <summary>
		/// Cleanup mixer
		/// </summary>
		void Cleanup();

		/// <summary>
		/// Starts the mixing routines
		/// </summary>
		void Start();

		/// <summary>
		/// Stops the mixing routines
		/// </summary>
		void Stop();

		/// <summary>
		/// Pause the mixing routines
		/// </summary>
		void Pause();

		/// <summary>
		/// Resume the mixing routines
		/// </summary>
		void Resume();

		/// <summary>
		/// Set the output format
		/// </summary>
		void SetOutputFormat(OutputInfo outputInformation);

		/// <summary>
		/// Return which speakers that are used to play the sound
		/// </summary>
		SpeakerFlag VisualizerSpeakers { get; }

		/// <summary>
		/// Will change the configuration
		/// </summary>
		void ChangeConfiguration(MixerConfiguration mixerConfiguration);

		/// <summary>
		/// Get current song position
		/// </summary>
		int SongPosition { get; set; }

		/// <summary>
		/// The main mixer function
		/// </summary>
		int Mixing(Span<int> outputBuffer, int frameCount, out bool hasEndReached);
	}
}
