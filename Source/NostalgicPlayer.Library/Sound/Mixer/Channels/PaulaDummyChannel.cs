/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels
{
	/// <summary>
	/// This class is used when player using Paula mode
	/// </summary>
	internal class PaulaDummyChannel : IPaulaChannel
	{
		/********************************************************************/
		/// <summary>
		/// Change the sample address
		/// </summary>
		/********************************************************************/
		public void SetAddress(short sampleNumber, Array sampleData, uint startOffset)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Set the length of the sample in words
		/// </summary>
		/********************************************************************/
		public void SetLength(ushort length)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Set the period
		/// </summary>
		/********************************************************************/
		public void SetPeriod(ushort period)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Set the volume (0-64)
		/// </summary>
		/********************************************************************/
		public void SetVolume(ushort volume)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will change the panning
		/// </summary>
		/********************************************************************/
		public void SetPanning(ushort pan)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Set the DMA flag
		/// </summary>
		/********************************************************************/
		public void SetDma(bool enabled)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Signal that a new note has started
		/// </summary>
		/********************************************************************/
		public void SetNoteKicked()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Holds a handler to be called when a sample has been played
		/// </summary>
		/********************************************************************/
		public IPaulaChannel.InterruptHandler Interrupt { get; set; }



		/********************************************************************/
		/// <summary>
		/// This is the default audio interrupt handler.
		/// 
		/// If your player require its own handler, call this at the end of
		/// your method
		/// </summary>
		/********************************************************************/
		public InterruptResult DefaultInterruptHandler()
		{
			return null;
		}
	}
}
