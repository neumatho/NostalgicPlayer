/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer.Containers;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.LightSpeedPlayer
{
	internal partial class LightSpeedWorker
	{
		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		private AgentResult CheckModule(ModuleStream moduleStream)
		{
			// Check the module size
			if (moduleStream.Length < 24)
				return AgentResult.Unknown;

			moduleStream.Seek(0, SeekOrigin.Begin);
			string mark = moduleStream.ReadMark();

			// Check the mark
			if (currentModuleType == ModuleType.Standard)
			{
				moduleStream.Seek(8, SeekOrigin.Begin);
				ushort ver = moduleStream.Read_B_UINT16();

				return (mark == "LSP1") && (ver >= 0x0100) && (ver <= 0x0121) ? AgentResult.Ok : AgentResult.Unknown;
			}

			if (currentModuleType == ModuleType.Micro)
			{
				ushort ver = moduleStream.Read_B_UINT16();

				return (mark == "LSPm") && (ver >= 0x0114) && (ver <= 0x0121) ? AgentResult.Ok : AgentResult.Unknown;
			}

			return AgentResult.Unknown;
		}



		/********************************************************************/
		/// <summary>
		/// Load the module into memory
		/// </summary>
		/********************************************************************/
		private bool LoadModule(PlayerFileInfo fileInfo, out string errorMessage)
		{
			errorMessage = string.Empty;

			try
			{
				if (currentModuleType == ModuleType.Standard)
					return LoadStandardModule(fileInfo, out errorMessage);

				if (currentModuleType == ModuleType.Micro)
					return LoadMicroModule(fileInfo, out errorMessage);

				return false;
			}
			catch (Exception)
			{
				Cleanup();
				throw;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Load the standard format
		/// </summary>
		/********************************************************************/
		private bool LoadStandardModule(PlayerFileInfo fileInfo, out string errorMessage)
		{
			errorMessage = string.Empty;

			ModuleStream moduleStream = fileInfo.ModuleStream;

			// Skip mark
			moduleStream.Seek(4, SeekOrigin.Begin);

			//
			// Load header
			//
			uint id = moduleStream.Read_B_UINT32();
			version = moduleStream.Read_B_UINT16();

			byte relocFlag = 0;
			byte flags = 0;

			if (version >= 0x010a)
			{
				relocFlag = moduleStream.Read_UINT8();
				flags = moduleStream.Read_UINT8();
			}

			defaultBpm = moduleStream.Read_B_UINT16();

			if (version >= 0x0104)
			{
				rewindValue = moduleStream.Read_B_UINT16();
				setBpmValue = moduleStream.Read_B_UINT16();

				if (version >= 0x010b)
					getPosValue = moduleStream.Read_B_UINT16();

				moduleStream.Read_B_UINT32();		// Music length in ticks
			}

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_HEADER;
				return false;
			}

			AdpcmInfo adpcmInfo = null;

			if ((version >= 0x011e) && ((flags & 0x04) != 0))
			{
				// Samples are ADPCM packed
				adpcmInfo = new AdpcmInfo();

				adpcmInfo.PackedDataOffset = moduleStream.Read_B_UINT32();
				adpcmInfo.LosslessMask = moduleStream.Read_B_UINT32();

				List<ushort> sampleLengths = new List<ushort>();
				ushort value;

				while ((value = moduleStream.Read_B_UINT16()) != 0)
					sampleLengths.Add(value);

				adpcmInfo.SampleLengths = sampleLengths.ToArray();
			}

			//
			// Load sample information
			//
			ushort sampleCount = moduleStream.Read_B_UINT16();
			samples = new Sample[sampleCount];

			uint minOffset = uint.MaxValue;

			for (int i = 0; i < sampleCount; i++)
			{
				Sample sample = new Sample();

				sample.StartOffset = moduleStream.Read_B_UINT32();
				sample.Length = moduleStream.Read_B_UINT16();
				sample.LoopStartOffset = moduleStream.Read_B_UINT32();
				sample.LoopLength = moduleStream.Read_B_UINT16();

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				minOffset = Math.Min(minOffset, Math.Min(sample.StartOffset, sample.LoopStartOffset));

				samples[i] = sample;
			}

			// If the module is ripped from memory, the realloc flag has been set
			// and there are stored memory addresses instead of offsets. Fix that
			if (relocFlag != 0)
			{
				minOffset -= 4;

				for (int i = 0; i < sampleCount; i++)
				{
					Sample sample = samples[i];

					sample.StartOffset -= minOffset;
					sample.LoopStartOffset -= minOffset;
				}
			}

			//
			// Read command table
			//
			ushort commandCount = moduleStream.Read_B_UINT16();
			commands = new ushort[commandCount];

			moduleStream.ReadArray_B_UINT16s(commands, 0, commandCount);

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_COMMANDS;
				return false;
			}

			// Early first versions uses a different command syntax, so convert to the new one
			if (version < 0x0104)
				ConvertOldCommands();

			//
			// Read sequence table
			//
			if (version >= 0x010a)
			{
				ushort sequenceCount = moduleStream.Read_B_UINT16();

				// This table is only used if you want to change the position.
				// NostalgicPlayer has its own way of doing this, so we just skip it
				moduleStream.Seek(sequenceCount * 8, SeekOrigin.Current);
			}

			//
			// Read the streams
			//
			uint wordStreamCount = moduleStream.Read_B_UINT32();	// This is in bytes
			byteStreamLoopPoint = moduleStream.Read_B_UINT32();
			wordStreamLoopPoint = moduleStream.Read_B_UINT32();

			wordStream = new ushort[wordStreamCount / 2];

			moduleStream.ReadArray_B_UINT16s(wordStream, 0, wordStream.Length);

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_STREAM;
				return false;
			}

			// The rest of the file is the byte stream
			byteStream = new byte[moduleStream.Length - moduleStream.Position];

			moduleStream.ReadInto(byteStream, 0, byteStream.Length);

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_STREAM;
				return false;
			}

			//
			// Read sample data
			//
			using (ModuleStream sampleStream = fileInfo.Loader.OpenExtraFileByExtension("lsbank"))
			{
				if (sampleStream == null)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_SAMPLES;
					return false;
				}

				// Check the id
				if (sampleStream.Read_B_UINT32() != id)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_SAMPLE_ID_MISMATCH;
					return false;
				}

				// Read the samples
				sampleStream.Seek(0, SeekOrigin.Begin);

				int sampleLen = (int)sampleStream.Length;
				sampleData = sampleStream.ReadSampleData(sampleLen, out int readBytes);

				if (readBytes != sampleLen)
					return false;

				if (adpcmInfo != null)
					AdpcmDepack(sampleData, adpcmInfo);
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Convert commands from version 1.00 - 1.03 to new format
		/// </summary>
		/********************************************************************/
		private void ConvertOldCommands()
		{
			// Code 2 does not exist in old versions, so these are safe to use
			rewindValue = 0x0200;
			setBpmValue = 0x0201;

			for (int i = 0; i < commands.Length; i++)
			{
				ushort old = commands[i];

				if (old == 0xffff)
					commands[i] = rewindValue;
				else if (old == 0xf00f)
					commands[i] = setBpmValue;
				else
				{
					// Volume amd period are 4 bits higher in old format
					int converted = (old >> 4) & 0xff;

					for (int v = 0; v < 4; v++)
					{
						if ((old & (1 << v)) != 0)
							converted |= 3 << (8 + (v * 2));		// New note
						else if ((old & (1 << (12 + v))) != 0)
							converted |= 1 << (8 + (v * 2));		// Set loop
					}

					commands[i] = (ushort)converted;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Depack the ADPCM samples
		/// </summary>
		/********************************************************************/
		private void AdpcmDepack(sbyte[] data, AdpcmInfo adpcmInfo)
		{
			int sourceOffset = (int)(4 + adpcmInfo.PackedDataOffset);
			int destinationOffset = 4;

			for (int i = 0; i < adpcmInfo.SampleLengths.Length; i++)
			{
				int length = adpcmInfo.SampleLengths[i] + 1;

				if ((adpcmInfo.LosslessMask & (1 << (31 - i))) == 0)
				{
					// Packed
					sbyte sampleValue = 0;

					for (int j = 0; j < length; j++)
					{
						byte value = (byte)data[sourceOffset++];

						sampleValue += Tables.Adpcm[value >> 4];
						data[destinationOffset++] = sampleValue;

						sampleValue += Tables.Adpcm[value & 0x0f];
						data[destinationOffset++] = sampleValue;
					}
				}
				else
				{
					// Raw PCM data
					length *= 2;

					Array.Copy(data, sourceOffset, data, destinationOffset, length);

					sourceOffset += length;
					destinationOffset += length;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Load the micro format
		/// </summary>
		/********************************************************************/
		private bool LoadMicroModule(PlayerFileInfo fileInfo, out string errorMessage)
		{
			errorMessage = string.Empty;

			ModuleStream moduleStream = fileInfo.ModuleStream;

			// Skip mark
			moduleStream.Seek(4, SeekOrigin.Begin);

			//
			// Load header
			//
			version = moduleStream.Read_B_UINT16();

			if (version >= 0x0118)
				defaultBpm = moduleStream.Read_B_UINT16();
			else
				defaultBpm = 125;

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_HEADER;
				return false;
			}

			//
			// Load sample information
			//
			ushort sampleCount = moduleStream.Read_B_UINT16();
			samples = new Sample[sampleCount];

			for (int i = 0; i < sampleCount; i++)
			{
				Sample sample = new Sample();

				sample.StartOffset = moduleStream.Read_B_UINT32();
				sample.Length = moduleStream.Read_B_UINT16();
				sample.LoopStartOffset = moduleStream.Read_B_UINT32();
				sample.LoopLength = moduleStream.Read_B_UINT16();

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				samples[i] = sample;
			}

			//
			// Read stream offset table
			//
			uint[] offsets = new uint[16];

			moduleStream.ReadArray_B_UINT32s(offsets, 0, 16);

			if (moduleStream.EndOfStream)
			{
				errorMessage = Resources.IDS_LS_ERR_LOADING_STREAM;
				return false;
			}

			//
			// Read the streams
			//
			SortedDictionary<uint, int> sortedStreams = new SortedDictionary<uint, int>(offsets
				.Select((offset, idx) => new { offset, idx })
				.ToDictionary(x => x.offset, x => x.idx),
					Comparer<uint>.Create((x, y) => y.CompareTo(x)));

			voiceStreams = ArrayHelper.InitializeArray<VoiceStream>(4);

			long startPosition = moduleStream.Position;
			uint lastOffset = (uint)(moduleStream.Length - startPosition);

			foreach (KeyValuePair<uint, int> pair in sortedStreams)
			{
				int voiceNumber = 3 - (pair.Value % 4);
				int streamType = pair.Value / 4;
				uint streamOffset = pair.Key;
				uint streamLength = lastOffset - streamOffset;

				lastOffset = streamOffset;

				VoiceStream voiceStream = voiceStreams[voiceNumber];

				moduleStream.Seek(startPosition + streamOffset, SeekOrigin.Begin);

				switch (streamType)
				{
					case 0:
					{
						voiceStream.Command = new byte[streamLength];
						moduleStream.ReadInto(voiceStream.Command, 0, (int)streamLength);
						break;
					}

					case 1:
					{
						voiceStream.Volume = new byte[streamLength];
						moduleStream.ReadInto(voiceStream.Volume, 0, (int)streamLength);
						break;
					}

					case 2:
					{
						streamLength /= 2;

						voiceStream.Period = new ushort[streamLength];
						moduleStream.ReadArray_B_UINT16s(voiceStream.Period, 0, (int)streamLength);
						break;
					}

					case 3:
					{
						voiceStream.Sample = new byte[streamLength];
						moduleStream.ReadInto(voiceStream.Sample, 0, (int)streamLength);
						break;
					}
				}

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_STREAM;
					return false;
				}
			}

			//
			// Read sample data
			//
			using (ModuleStream sampleStream = fileInfo.Loader.OpenExtraFileByExtension("lsbank"))
			{
				if (sampleStream == null)
				{
					errorMessage = Resources.IDS_LS_ERR_LOADING_SAMPLES;
					return false;
				}

				// Read the samples
				sampleStream.Seek(0, SeekOrigin.Begin);

				int sampleLen = (int)sampleStream.Length;
				sampleData = sampleStream.ReadSampleData(sampleLen, out int readBytes);

				if (readBytes != sampleLen)
					return false;
			}

			return true;
		}
	}
}
