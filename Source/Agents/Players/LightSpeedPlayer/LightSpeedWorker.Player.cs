/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer
{
	internal partial class LightSpeedWorker
	{
		/********************************************************************/
		/// <summary>
		/// This is the main player method for standard format
		/// </summary>
		/********************************************************************/
		private void PlayStandardModule()
		{
			if (playingInfo.ByteStreamPosition == byteStreamLoopPoint)
				SetRestartTime();

			for (;;)
			{
				int index = 0;
				byte cmd;

				while ((cmd = byteStream[playingInfo.ByteStreamPosition++]) == 0)
					index += 0x100;

				index += cmd;

				ushort code = commands[index];

				if (code == 0)
					break;

				// Before version 1.11, the special codes could have any index. It was
				// first from version 1.11, the special codes where above 256
				if ((version < 0x010b) || (index >= 256))
				{
					if (code == rewindValue)
					{
						playingInfo.ByteStreamPosition = byteStreamLoopPoint;
						playingInfo.WordStreamPosition = wordStreamLoopPoint / 2;

						endReached = true;
						continue;
					}

					if (code == setBpmValue)
					{
						playingInfo.CurrentBpm = byteStream[playingInfo.ByteStreamPosition++];
						SetBpmTempo(playingInfo.CurrentBpm);

						ShowTempo();
						continue;
					}

					if ((version >= 0x010b) && (code == getPosValue))
					{
						// We do not use this value for anything, so just skip it
						playingInfo.ByteStreamPosition++;
						continue;
					}
				}

				IPaulaChannel[] channels = VirtualChannels.PaulaChannels;

				// Update volume if changed
				for (int i = 3; i >= 0; i--)
				{
					if ((code & (1 << (i + 4))) != 0)
						channels[i].SetVolume(byteStream[playingInfo.ByteStreamPosition++]);
				}

				// Update period if changed
				if ((code & 0x0f) != 0)
				{
					for (int i = 3; i >= 0; i--)
					{
						if ((code & (1 << i)) != 0)
							channels[i].SetPeriod(wordStream[playingInfo.WordStreamPosition++]);
					}
				}

				// Update sample pointer if changed
				if ((code & 0xff00) != 0)
				{
					int cursor = -12;

					for (int i = 3; i >= 0; i--)
					{
						byte bitCode = (byte)((code >> (8 + (i * 2))) & 3);

						if (bitCode == 0x00)
							continue;

						IPaulaChannel channel = channels[i];

						if (bitCode == 0x01)
						{
							// Set loop
							Sample sample = voices[i].CurrentSample;

							if (sample != null)
							{
								channel.SetAddress(-1, sampleData, sample.LoopStartOffset);
								channel.SetLength(sample.LoopLength);
							}
						}
						else
						{
							cursor += (short)wordStream[playingInfo.WordStreamPosition++];

							int offset = cursor;
							cursor += 6;

							// Protect against invalid offsets in e.g. Crackmass
							if ((offset < 0) || (offset >= (samples.Length * 12)))
								continue;

							short sampleNumber = (short)(offset / 12);
							Sample sample = samples[sampleNumber];
							voices[i].CurrentSample = sample;

							if (bitCode == 0x03)
								channel.SetDma(false);

							if ((offset % 12) == 6)
							{
								channel.SetAddress(sampleNumber, sampleData, sample.LoopStartOffset);
								channel.SetLength(sample.LoopLength);
							}
							else
							{
								channel.SetAddress(sampleNumber, sampleData, sample.StartOffset);
								channel.SetLength(sample.Length);
							}

							channel.SetDma(true);
						}
					}
				}

				break;
			}
		}



		/********************************************************************/
		/// <summary>
		/// This is the main player method for micro format
		/// </summary>
		/********************************************************************/
		private void PlayMicroModule()
		{
			for (int i = 0; i < 4; i++)
			{
				VoiceStream voiceStream = voiceStreams[i];
				VoiceInfo voiceInfo = voices[i];
				IPaulaChannel channel = VirtualChannels.PaulaChannels[i];

				if (voiceInfo.SetSampleLoop)
				{
					channel.SetAddress(-1, sampleData, voiceInfo.CurrentSample.LoopStartOffset);
					channel.SetLength(voiceInfo.CurrentSample.LoopLength);

					voiceInfo.SetSampleLoop = false;
				}

				byte cmd = voiceStream.Command[voiceInfo.CommandPosition++];

				if ((cmd & 0x80) != 0)
					channel.SetVolume(voiceStream.Volume[voiceInfo.VolumePosition++]);

				if ((cmd & 0x40) != 0)
					channel.SetPeriod(voiceStream.Period[voiceInfo.PeriodPosition++]);

				if ((cmd & 0x20) != 0)
				{
					byte sampleNumber = voiceStream.Sample[voiceInfo.SamplePosition++];
					voiceInfo.CurrentSample = samples[sampleNumber];
					voiceInfo.SetSampleLoop = true;

					channel.SetDma(false);

					channel.SetAddress(sampleNumber, sampleData, voiceInfo.CurrentSample.StartOffset);
					channel.SetLength(voiceInfo.CurrentSample.Length);

					channel.SetDma(true);
				}

				if ((cmd & 0x10) != 0)
				{
					for (int j = 0; j < 4; j++)
					{
						VoiceInfo workVoiceInfo = voices[j];

						if ((cmd & 0x08) == 0)
						{
							workVoiceInfo.CommandLoopPosition = workVoiceInfo.CommandPosition;
							workVoiceInfo.SampleLoopPosition = workVoiceInfo.SamplePosition;
							workVoiceInfo.VolumeLoopPosition = workVoiceInfo.VolumePosition;
							workVoiceInfo.PeriodLoopPosition = workVoiceInfo.PeriodPosition;

							SetRestartTime();
						}
						else
						{
							workVoiceInfo.CommandPosition = workVoiceInfo.CommandLoopPosition;
							workVoiceInfo.SamplePosition = workVoiceInfo.SampleLoopPosition;
							workVoiceInfo.VolumePosition = workVoiceInfo.VolumeLoopPosition;
							workVoiceInfo.PeriodPosition = workVoiceInfo.PeriodLoopPosition;

							endReached = true;
						}
					}
				}
			}
		}
	}
}
