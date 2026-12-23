/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;

namespace Polycode.NostalgicPlayer.Kit.Interfaces.Channels
{
	/// <summary>
	/// Paula like channel interface
	/// </summary>
	public interface IPaulaChannel
	{
		/// <summary>
		/// The handler interface for the Interrupt method.
		///
		/// The result contains the new sample to use. If the result is null,
		/// the channel is muted
		/// </summary>
		delegate InterruptResult InterruptHandler();

		/// <summary>
		/// Change the sample address
		/// </summary>
		void SetAddress(short sampleNumber, Array sampleData, uint startOffset);

		/// <summary>
		/// Set the length of the sample in words
		/// </summary>
		void SetLength(ushort length);

		/// <summary>
		/// Set the period
		/// </summary>
		void SetPeriod(ushort period);

		/// <summary>
		/// Set the volume (0-64)
		/// </summary>
		void SetVolume(ushort volume);

		/// <summary>
		/// Will change the panning
		/// </summary>
		void SetPanning(ushort pan);

		/// <summary>
		/// Set the DMA flag
		/// </summary>
		void SetDma(bool enabled);

		/// <summary>
		/// Signal that a new note has started
		/// </summary>
		void SetNoteKicked();

		/// <summary>
		/// Holds a handler to be called when a sample has been played
		/// </summary>
		InterruptHandler Interrupt { get; set; }

		/// <summary>
		/// This is the default audio interrupt handler.
		/// 
		/// If your player require its own handler, call this at the end of
		/// your method
		/// </summary>
		InterruptResult DefaultInterruptHandler();
	}
}
