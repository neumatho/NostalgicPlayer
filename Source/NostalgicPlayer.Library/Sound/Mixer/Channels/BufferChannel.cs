/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels
{
	/// <summary>
	/// This class is used when player using buffer mode
	/// </summary>
	internal class BufferChannel : IBufferChannel
	{
		private Array sampleData;
		private uint start;
		private uint len;
		private PlayBufferFlag flg;
		private uint freq;
		private ushort vol;
		private ushort pan;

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

			if (frequency == 0)
				throw new ArgumentException("Frequency may not be null", nameof(frequency));

			sampleData = adr;
			start = startOffset;
			len = length;
			flg = flag;

			freq = frequency;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the volume
		/// </summary>
		/// <param name="volume">is the new volume (0-256)</param>
		/********************************************************************/
		public void SetVolume(ushort volume)
		{
			if (volume > 256)
				throw new ArgumentException("Volume should be between 0 and 256", nameof(volume));

			vol = volume;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the panning
		/// </summary>
		/// <param name="panning">is the new panning</param>
		/********************************************************************/
		public void SetPanning(ushort panning)
		{
			if ((panning > 256) && (panning != (ushort)ChannelPanningType.Surround))
				throw new ArgumentException("Panning should be between 0 and 256 or 512 (Surround)", nameof(panning));

			pan = panning;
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

		/********************************************************************/
		/// <summary>
		/// Will fill out the given MixerChannel
		/// </summary>
		/********************************************************************/
		public void SetMixerChannel(MixerChannelInfo mixerChannel)
		{
			mixerChannel.Kick = true;
			mixerChannel.Volume = vol;

			if (pan == (int)ChannelPanningType.Surround)
				mixerChannel.Panning = (int)ChannelPanningType.Surround;
			else
				mixerChannel.Panning = pan;

			mixerChannel.Frequency = freq;

			MixerChannelSample sample = mixerChannel.SampleInfo.Sample;
			sample.SampleData = sampleData;
			sample.Start = start;
			sample.Length = len;

			if (flg.HasFlag(PlayBufferFlag._16Bit))
				mixerChannel.SampleInfo.Flags |= SampleFlag._16Bits;
		}
	}
}
