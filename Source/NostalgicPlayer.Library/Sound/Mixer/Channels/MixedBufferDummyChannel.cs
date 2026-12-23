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
	/// This class is used when player using mixed buffer mode
	/// </summary>
	internal class MixedBufferDummyChannel : IMixedBufferChannel
	{
		private uint len;

		#region IMixedBufferChannel implementation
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
		/********************************************************************/
		public void PlayBuffer(Array adr, uint startOffset, uint length, PlayBufferFlag flag)
		{
			len = length;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the sample buffer
		/// </summary>
		/********************************************************************/
		public Array GetBuffer()
		{
			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the start offset into the buffer in samples
		/// </summary>
		/********************************************************************/
		public uint GetStartOffset()
		{
			return 0;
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



		/********************************************************************/
		/// <summary>
		/// Returns the play flag
		/// </summary>
		/********************************************************************/
		public PlayBufferFlag GetPlayBufferFlag()
		{
			return PlayBufferFlag.None;
		}
		#endregion
	}
}
