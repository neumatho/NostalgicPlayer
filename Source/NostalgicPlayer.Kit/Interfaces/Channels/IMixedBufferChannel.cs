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
	/// Interface used to setup mixed buffer when playing modules
	/// </summary>
	public interface IMixedBufferChannel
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
		void PlayBuffer(Array adr, uint startOffset, uint length, PlayBufferFlag flag);

		/// <summary>
		/// Returns the sample buffer
		/// </summary>
		Array GetBuffer();

		/// <summary>
		/// Returns the start offset into the buffer in samples
		/// </summary>
		uint GetStartOffset();

		/// <summary>
		/// Returns the length of the buffer in samples
		/// </summary>
		uint GetBufferLength();

		/// <summary>
		/// Returns the play flag
		/// </summary>
		PlayBufferFlag GetPlayBufferFlag();
	}
}
