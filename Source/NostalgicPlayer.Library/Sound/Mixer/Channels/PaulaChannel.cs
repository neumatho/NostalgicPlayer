/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels
{
	/// <summary>
	/// This class is used when player using Paula mode
	/// </summary>
	internal class PaulaChannel : IPaulaChannel
	{
		private int panning = -1;

		private bool dmaState;
		private bool kick;
		private bool noteKicked;
		private bool looping;

		private short currentNumber;
		private Array currentSample;
		private uint currentOffset;
		private uint currentLength;

		private short newNumber;
		private Array newSample;
		private uint newOffset;
		private uint newLength;

		private uint freq;
		private int vol;

		// A 16 bit sample value with the highest volume
		private const double MaxLevel = 32768.0 * 256.0;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PaulaChannel()
		{
			Interrupt = DefaultInterruptHandler;
		}

		#region IPaulaChannel implementation
		/********************************************************************/
		/// <summary>
		/// Change the sample address
		/// </summary>
		/********************************************************************/
		public void SetAddress(short sampleNumber, Array sampleData, uint startOffset)
		{
			if (sampleData == null)
				throw new ArgumentNullException(nameof(sampleData));

			if ((sampleData.GetType() != typeof(sbyte[])) && (sampleData.GetType() != typeof(byte[])))
				throw new ArgumentException("Type of array must be either sbyte[] or byte[]", nameof(sampleData));

			if (startOffset >= sampleData.Length)
				throw new ArgumentException("startOffset is bigger than sample array", nameof(startOffset));

			newNumber = sampleNumber != -1 ? sampleNumber : currentNumber;
			newSample = sampleData;
			newOffset = startOffset;

			if (dmaState)
				looping = IsLooping(newSample, newOffset, newLength);
		}



		/********************************************************************/
		/// <summary>
		/// Set the length of the sample in words
		/// </summary>
		/********************************************************************/
		public void SetLength(ushort length)
		{
			if (length == 0)
				throw new ArgumentException("Length may not be zero", nameof(length));

			newLength = length * 2U;

			if (dmaState)
				looping = IsLooping(newSample, newOffset, newLength);
		}



		/********************************************************************/
		/// <summary>
		/// Set the period
		/// </summary>
		/********************************************************************/
		public void SetPeriod(ushort period)
		{
			// Amiga hardware cannot play periods lower than 113
			if (period < 113)
				period = 113;

			freq = 3546895U / period;
		}



		/********************************************************************/
		/// <summary>
		/// Set the volume (0-64)
		/// </summary>
		/********************************************************************/
		public void SetVolume(ushort volume)
		{
			if (volume > 64)
				throw new ArgumentException("Volume should be between 0 and 64", nameof(volume));

			vol = volume * 4;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the panning
		/// </summary>
		/********************************************************************/
		public void SetPanning(ushort pan)
		{
			if (pan > 256)
				throw new ArgumentException("Panning should be between 0 and 256", nameof(pan));

			panning = pan;
		}



		/********************************************************************/
		/// <summary>
		/// Set the DMA flag
		/// </summary>
		/********************************************************************/
		public void SetDma(bool enabled)
		{
			if (enabled && !dmaState)
			{
				currentNumber = newNumber;
				currentSample = newSample;
				currentOffset = newOffset;
				currentLength = newLength;

				kick = true;
				looping = IsLooping(currentSample, currentOffset, currentLength);
			}

			dmaState = enabled;
		}



		/********************************************************************/
		/// <summary>
		/// Signal that a new note has started
		/// </summary>
		/********************************************************************/
		public void SetNoteKicked()
		{
			noteKicked = true;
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
			if (!dmaState)
				return null;

			currentNumber = newNumber;
			currentSample = newSample;
			currentOffset = newOffset;
			currentLength = newLength;

			return new InterruptResult
			{
				NewSampleAddress = currentSample,
				StartOffset = currentOffset,
				Length = currentLength
			};
		}
		#endregion

		/********************************************************************/
		/// <summary>
		/// Will fill out the given MixerChannel
		/// </summary>
		/********************************************************************/
		public ChannelChanged SetMixerChannel(MixerChannelInfo mixerChannel)
		{
			// The level of the last tick, with the volume it has been mixed
			// with. The visuals are also told when the channel becomes silent
			float level = mixerChannel.LevelFrames != 0 ? (float)((Math.Sqrt((double)mixerChannel.LevelSum / mixerChannel.LevelFrames) * mixerChannel.Volume) / MaxLevel) : 0.0f;

			mixerChannel.LevelSum = 0;
			mixerChannel.LevelFrames = 0;
			
			mixerChannel.Volume = dmaState ? vol : 0;
			mixerChannel.Frequency = freq;

			if (panning != -1)
				mixerChannel.Panning = panning;

			MixerChannelSample mixerSample = mixerChannel.SampleInfo.Sample;
			mixerSample.SampleData = currentSample;
			mixerSample.Start = currentOffset;
			mixerSample.Length = currentLength;

			mixerChannel.Kick = kick;

			bool kicking = kick || noteKicked;
			kick = false;
			noteKicked = false;

			return new ChannelChanged(!dmaState, kicking, currentNumber, -1, -1, currentLength, looping, false, null, (ushort)vol, freq, level);
		}



		/********************************************************************/
		/// <summary>
		/// Will try to detect, if the sample is looping
		/// </summary>
		/********************************************************************/
		private bool IsLooping(Array sampleData, uint startOffset, uint sampleLength)
		{
			if (sampleLength <= 4)
				return false;

			int start = (int)startOffset;
			int end = start + (int)Math.Min(sampleLength, (uint)(sampleData.Length - start));

			if (sampleData is sbyte[] signedSamples)
			{
				for (int i = start; i < end; i++)
				{
					if (signedSamples[i] != 0)
						return true;
				}
			}
			else if (sampleData is byte[] unsignedSamples)
			{
				for (int i = start; i < end; i++)
				{
					if (unsignedSamples[i] != 0)
						return true;
				}
			}

			return false;
		}
	}
}
