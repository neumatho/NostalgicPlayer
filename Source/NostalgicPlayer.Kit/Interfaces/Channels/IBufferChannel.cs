/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;

namespace Polycode.NostalgicPlayer.Kit.Interfaces.Channels
{
	/// <summary>
	/// Interface used to setup buffer when playing modules
	/// </summary>
	public interface IBufferChannel
	{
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
		void PlayBuffer(Array adr, uint startOffset, uint length, PlayBufferFlag flag, uint frequency);

		/// <summary>
		/// Will change the volume
		/// </summary>
		/// <param name="vol">is the new volume (0-256)</param>
		void SetVolume(ushort vol);

		/// <summary>
		/// Will change the panning
		/// </summary>
		/// <param name="pan">is the new panning</param>
		void SetPanning(ushort pan);

		/// <summary>
		/// Returns the length of the buffer in samples
		/// </summary>
		uint GetBufferLength();
	}
}
