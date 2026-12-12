/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.IO;
using System.Linq;
using System.Text;
using Polycode.NostalgicPlayer.Agent.Player.SynTracker.Containers;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.SynTracker
{
	internal partial class SynTrackerWorker
	{
		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		private AgentResult CheckModule(ModuleStream moduleStream)
		{
			// Check the module size
			if (moduleStream.Length < 0xa14)
				return AgentResult.Unknown;

			// Read the module mark
			moduleStream.Seek(0, SeekOrigin.Begin);
			string mark = moduleStream.ReadMark(16);

			// Check the mark
			if (mark == "SYNTRACKER-SONG:")
				return AgentResult.Ok;

			return AgentResult.Unknown;
		}



		/********************************************************************/
		/// <summary>
		/// Load the module into memory
		/// </summary>
		/********************************************************************/
		private bool LoadModule(ModuleStream moduleStream, out string errorMessage)
		{
			errorMessage = string.Empty;

			try
			{
				if (!LoadSampleInfo(moduleStream, out int[] totalSizes))
				{
					errorMessage = Resources.IDS_SYN_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				if (!LoadPositions(moduleStream))
				{
					errorMessage = Resources.IDS_SYN_ERR_LOADING_POSITION_LISTS;
					return false;
				}

				if (!LoadTracks(moduleStream))
				{
					errorMessage = Resources.IDS_SYN_ERR_LOADING_TRACKS;
					return false;
				}

				long sampleStartOffset = moduleStream.Position;

				if (!LoadInstruments(moduleStream, sampleStartOffset))
				{
					errorMessage = Resources.IDS_SYN_ERR_LOADING_INSTRUMENTS;
					return false;
				}

				if (!LoadSamples(moduleStream, sampleStartOffset, totalSizes))
				{
					errorMessage = Resources.IDS_SYN_ERR_LOADING_SAMPLES;
					return false;
				}
			}
			catch (Exception)
			{
				Cleanup();
				throw;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the sample information
		/// </summary>
		/********************************************************************/
		private bool LoadSampleInfo(ModuleStream moduleStream, out int[] totalSizes)
		{
			totalSizes = new int[32];

			samples = new Sample[32];

			Encoding encoder = EncoderCollection.Amiga;

			moduleStream.Seek(0x14, SeekOrigin.Begin);

			// First read all the sample names
			for (int i = 0; i < 32; i++)
			{
				Sample sample = i < 16 ? new Instrument() : new Sample();

				sample.Name = moduleStream.ReadString(encoder, 32);

				if (moduleStream.EndOfStream)
					return false;

				samples[i] = sample;
			}

			// Now read the sample information
			for (int i = 0; i < 32; i++)
			{
				Sample sample = samples[i];

				sample.SampleOffset = moduleStream.Read_B_INT32();

				sample.Length = moduleStream.Read_B_UINT16();
				sample.Volume = moduleStream.Read_B_UINT16();
				sample.SampleStart = moduleStream.Read_B_UINT16();
				sample.LoopStart = moduleStream.Read_B_UINT16();
				sample.LoopLength = moduleStream.Read_B_UINT16();

				if (moduleStream.EndOfStream)
					return false;

				totalSizes[i] = moduleStream.Read_B_UINT16() * 2;

				if (i < 16)
					totalSizes[i] = 64;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the position lists
		/// </summary>
		/********************************************************************/
		private bool LoadPositions(ModuleStream moduleStream)
		{
			moduleStream.Seek(0x10, SeekOrigin.Begin);
			maxPos = moduleStream.Read_B_UINT16();

			positionLists = ArrayHelper.InitializeArray<SinglePositionInfo>(4, maxPos);

			moduleStream.Seek(0x614, SeekOrigin.Begin);

			// First read the track numbers
			for (int i = 0; i < 4; i++)
			{
				SinglePositionInfo[] posList = positionLists[i];

				for (int j = 0; j < maxPos; j++)
					posList[j].TrackNumber = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				moduleStream.Seek(128 - maxPos, SeekOrigin.Current);
			}

			// Then read the transpose values
			for (int i = 0; i < 4; i++)
			{
				SinglePositionInfo[] posList = positionLists[i];

				for (int j = 0; j < maxPos; j++)
					posList[j].Transpose = moduleStream.Read_INT8();

				if (moduleStream.EndOfStream)
					return false;

				moduleStream.Seek(128 - maxPos, SeekOrigin.Current);
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load all the tracks
		/// </summary>
		/********************************************************************/
		private bool LoadTracks(ModuleStream moduleStream)
		{
			moduleStream.Seek(0x12, SeekOrigin.Begin);
			int numberOfTracks = moduleStream.Read_B_UINT16() + 1;

			tracks = new TrackLine[numberOfTracks][];

			moduleStream.Seek(0xa14, SeekOrigin.Begin);

			for (int i = 0; i < numberOfTracks; i++)
			{
				TrackLine[] track = new TrackLine[32];

				for (int j = 0; j < 32; j++)
				{
					TrackLine line = new TrackLine();

					line.Note = moduleStream.Read_UINT8();
					line.Instrument = moduleStream.Read_UINT8();
					line.Effect = moduleStream.Read_UINT8();
					line.EffectArg = moduleStream.Read_UINT8();

					if (moduleStream.EndOfStream)
						return false;

					track[j] = line;
				}

				tracks[i] = track;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load instruments
		/// </summary>
		/********************************************************************/
		private bool LoadInstruments(ModuleStream moduleStream, long sampleStartOffset)
		{
			for (int i = 0; i < 16; i++)
			{
				Instrument instr = (Instrument)samples[i];

				// Skip waveform data, since it will be loaded into allSamples
				moduleStream.Seek(sampleStartOffset + instr.SampleOffset + 32, SeekOrigin.Begin);

				for (int j = 0; j < 4; j++)
				{
					instr.VolumeEnvelope[j].Duration = moduleStream.Read_UINT8();
					instr.VolumeEnvelope[j].Step = moduleStream.Read_UINT8();
				}

				for (int j = 0; j < 4; j++)
				{
					instr.SmoothEnvelope[j].Duration = moduleStream.Read_UINT8();
					instr.SmoothEnvelope[j].Factor = moduleStream.Read_UINT8();
				}

				instr.Vibrato = moduleStream.Read_UINT8();
				instr.MixSpeed = moduleStream.Read_UINT8();
				instr.VibratoWaveformIndex = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				moduleStream.Seek(1, SeekOrigin.Current);

				instr.MixStartPosition = moduleStream.Read_UINT8();
				instr.MixEndPosition = moduleStream.Read_UINT8();
				instr.MixMode = moduleStream.Read_INT8();

				if (moduleStream.EndOfStream)
					return false;

				moduleStream.Seek(1, SeekOrigin.Current);

				instr.MixWaveformIndex = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load samples
		/// </summary>
		/********************************************************************/
		private bool LoadSamples(ModuleStream moduleStream, long sampleStartOffset, int[] totalSizes)
		{
			moduleStream.Seek(sampleStartOffset, SeekOrigin.Begin);

			int length = totalSizes.Sum();
			allSamples = moduleStream.ReadSampleData(length, out int readBytes);

			if (length != readBytes)
				return false;

			return true;
		}
	}
}
