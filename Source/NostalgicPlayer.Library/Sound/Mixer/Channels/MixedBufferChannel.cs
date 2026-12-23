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
	internal class MixedBufferChannel : IMixedBufferChannel
	{
		private Array sampleData;
		private uint start;
		private uint len;
		private PlayBufferFlag flg;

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
			if (adr == null)
				throw new ArgumentNullException(nameof(adr));

			if ((adr.GetType() != typeof(sbyte[])) && (adr.GetType() != typeof(short[])) && (adr.GetType() != typeof(byte[])))
				throw new ArgumentException("Type of array must be either sbyte[], short[] or byte[]", nameof(adr));

			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			if (startOffset >= adr.Length)
				throw new ArgumentException("startOffset is bigger than sample array", nameof(startOffset));

			if ((startOffset + length) > adr.Length)
				throw new ArgumentException("startOffset+length is bigger than sample array", nameof(length));

			sampleData = adr;
			start = startOffset;
			len = length;
			flg = flag;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the sample buffer
		/// </summary>
		/********************************************************************/
		public Array GetBuffer()
		{
			return sampleData;
		}



		/********************************************************************/
		/// <summary>
		/// Returns the start offset into the buffer in samples
		/// </summary>
		/********************************************************************/
		public uint GetStartOffset()
		{
			return start;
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
			return flg;
		}
		#endregion
	}
}
