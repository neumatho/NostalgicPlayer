/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels
{
	/// <summary>
	/// This class is used when player using buffer mode
	/// </summary>
	internal class BufferDummyChannel : IBufferChannel
	{
		private uint len;

		#region IBufferChannel implementation
		/********************************************************************/
		/// <summary>
		/// Will start to play the buffer in the channel. Note that the
		/// length then have to be the same for each channel, else the one
		/// with the lowest length will be used
		/// </summary>
		/// <param name="adr">is a pointer to the buffer in memory</param>
		/// <param name="startOffset">is the number of samples in the sample to start</param>
		/// <param name="length">is the length in samples to be played</param>
		/// <param name="flag">indicate the format of the sample and how to play it</param>
		/// <param name="frequency">The frequency to play the buffer</param>
		/********************************************************************/
		public void PlayBuffer(Array adr, uint startOffset, uint length, PlayBufferFlag flag, uint frequency)
		{
			len = length;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the volume
		/// </summary>
		/// <param name="volume">is the new volume (0-256)</param>
		/********************************************************************/
		public void SetVolume(ushort volume)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Will change the panning
		/// </summary>
		/// <param name="panning">is the new panning</param>
		/********************************************************************/
		public void SetPanning(ushort panning)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Returns the length of the buffer in samples
		/// </summary>
		/********************************************************************/
		public uint GetBufferLength()
		{
			return len;
		}
		#endregion
	}
}
