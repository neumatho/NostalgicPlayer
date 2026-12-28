/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment.Containers;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Kit.Utility;

namespace Polycode.NostalgicPlayer.Agent.Player.TheMusicalEnlightenment
{
	internal partial class TheMusicalEnlightenmentWorker
	{
		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		private AgentResult CheckModule(ModuleStream moduleStream)
		{
			// Check the module size
			if (moduleStream.Length < 6826)
				return AgentResult.Unknown;

			// The only way to detect this module format, is try to calculate
			// the size of the module and see if it matches the real size
			//
			// Skip fixed sized information
			moduleStream.Seek(6788, SeekOrigin.Begin);

			ushort numberOfPositions = moduleStream.Read_B_UINT16();
			ushort numberOfTrackRows = moduleStream.Read_B_UINT16();

			uint calculatedSize = 6826U + (numberOfPositions * 12U) + (numberOfTrackRows * 6U);

			if (calculatedSize >= moduleStream.Length)
				return AgentResult.Unknown;

			// Traverse all the FX tables
			moduleStream.Seek(calculatedSize, SeekOrigin.Begin);

			for (int i = 0; i < 256; i++)
			{
				ulong fx;

				do
				{
					fx = moduleStream.Read_B_UINT32();
					calculatedSize += 4;

					if (calculatedSize > moduleStream.Length)
						return AgentResult.Unknown;
				}
				while ((fx & 0xff000000) != 0);
			}

			// Add sample data sizes
			moduleStream.Seek(68 + 4, SeekOrigin.Begin);

			for (int i = 0; i < 32; i++)
			{
				uint sampleLength = moduleStream.Read_B_UINT32();

				moduleStream.Seek(16, SeekOrigin.Current);

				byte firstCharInName = moduleStream.Read_UINT8();
				if (firstCharInName != 0)
					calculatedSize += sampleLength;

				moduleStream.Seek(103 + 4, SeekOrigin.Current);
			}

			if (moduleStream.Length == calculatedSize)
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
				moduleStream.Seek(4, SeekOrigin.Begin);

				Encoding encoder = EncoderCollection.Amiga;

				if (!LoadSubSongs(moduleStream))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_SUBSONGS;
					return false;
				}

				if (!LoadSampleInfo(moduleStream, encoder, out int[] totalSizes))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				if (!LoadArpeggios(moduleStream))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_ARPEGGIOS;
					return false;
				}

				if (!LoadLfos(moduleStream))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_LFOS;
					return false;
				}

				ushort numberOfPositions = moduleStream.Read_B_UINT16();
				ushort numberOfTrackRows = moduleStream.Read_B_UINT16();

				// Skip number of FXs, since it can't be trusted
				moduleStream.Seek(2, SeekOrigin.Current);

				songName = moduleStream.ReadString(encoder, 32);

				if (!LoadPositionList(moduleStream, numberOfPositions))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_POSITION_LIST;
					return false;
				}

				if (!LoadTracks(moduleStream, numberOfTrackRows))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_TRACKS;
					return false;
				}

				if (!LoadFxs(moduleStream))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_FXS;
					return false;
				}

				if (!LoadSamples(moduleStream, totalSizes))
				{
					errorMessage = Resources.IDS_TME_ERR_LOADING_SAMPLES;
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
		/// Load the sub-songs
		/// </summary>
		/********************************************************************/
		private bool LoadSubSongs(ModuleStream moduleStream)
		{
			subSongs = new List<SongInfo>();

			for (int i = 0; i < 16; i++)
			{
				byte start = moduleStream.Read_UINT8();
				byte end = moduleStream.Read_UINT8();
				byte speed = moduleStream.Read_UINT8();
				byte mask = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				if ((start != 0) || (end != 0))
				{
					SongInfo song = new SongInfo
					{
						StartPosition = start,
						EndPosition = end,
						Speed = speed,
						EnableFilter = (mask & 0x10) == 0
					};

					for (int j = 0; j < 4; j++)
						song.ActiveChannels[j] = (mask & (1 << j)) != 0;

					subSongs.Add(song);
				}
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the sample information
		/// </summary>
		/********************************************************************/
		private bool LoadSampleInfo(ModuleStream moduleStream, Encoding encoder, out int[] totalSizes)
		{
			totalSizes = new int[32];
			samples = new Sample[32];

			for (int i = 0; i < 32; i++)
			{
				Sample sample = new Sample();

				// Seek to the start of the sample information + skip address to sample data
				moduleStream.Seek(68 + (i * 128) + 4, SeekOrigin.Begin);

				totalSizes[i] = moduleStream.Read_B_INT32();

				sample.Length = (ushort)moduleStream.Read_B_UINT32();
				sample.LoopStart = moduleStream.Read_B_UINT32();
				sample.LoopLength = (ushort)moduleStream.Read_B_UINT32();

				if (moduleStream.EndOfStream)
					return false;

				// Skip unused values
				moduleStream.Seek(4, SeekOrigin.Current);

				sample.Name = moduleStream.ReadString(encoder, 32);
				sample.Volume = (byte)(moduleStream.Read_B_UINT16() >> 8);

				sample.Envelope[0].Rate = moduleStream.Read_UINT8();
				sample.Envelope[1].Rate = moduleStream.Read_UINT8();
				sample.Envelope[2].Rate = moduleStream.Read_UINT8();
				sample.Envelope[0].Level = moduleStream.Read_UINT8();
				sample.Envelope[1].Level = moduleStream.Read_UINT8();
				sample.Envelope[2].Level = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				sample.DefaultFx = LoadSingleFx(moduleStream);
				if (sample.DefaultFx == null)
					return false;

				if (string.IsNullOrEmpty(sample.Name))
					totalSizes[i] = 0;

				samples[i] = sample;
			}

			// Make sure the position is right after the sample information
			moduleStream.Seek(4164, SeekOrigin.Begin);

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load arpeggio tables
		/// </summary>
		/********************************************************************/
		private bool LoadArpeggios(ModuleStream moduleStream)
		{
			arpeggios = new Arpeggio[64];

			for (int i = 0; i < 64; i++)
			{
				Arpeggio arp = new Arpeggio();

				byte info = moduleStream.Read_UINT8();

				arp.Speed = (byte)(info & 0x0f);
				arp.Length = (byte)(info >> 4);

				moduleStream.ReadSigned(arp.Values, 0, 8);

				if (moduleStream.EndOfStream)
					return false;

				arpeggios[i] = arp;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load LFO tables
		/// </summary>
		/********************************************************************/
		private bool LoadLfos(ModuleStream moduleStream)
		{
			lfos = ArrayHelper.Initialize2Arrays<sbyte>(16, 128);

			for (int i = 0; i < 16; i++)
			{
				moduleStream.ReadSigned(lfos[i], 0, 128);

				if (moduleStream.EndOfStream)
					return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load position list
		/// </summary>
		/********************************************************************/
		private bool LoadPositionList(ModuleStream moduleStream, ushort count)
		{
			positionList = new Position[count];

			for (int i = 0; i < count; i++)
			{
				Position posInfo = new Position();

				for (int j = 0; j < 4; j++)
				{
					SinglePositionInfo pos = posInfo.PositionInfo[j];

					pos.Track = moduleStream.Read_UINT8();
					pos.SampleTranspose = moduleStream.Read_INT8();
					pos.NoteTranspose = moduleStream.Read_INT8();
				}

				if (moduleStream.EndOfStream)
					return false;

				positionList[i] = posInfo;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load all the tracks
		/// </summary>
		/********************************************************************/
		private bool LoadTracks(ModuleStream moduleStream, ushort count)
		{
			tracks = new Track[count / 32];

			for (int i = 0; i < tracks.Length; i++)
			{
				Track track = new Track();

				for (int j = 0; j < 32; j++)
				{
					TrackLine line = track.Lines[j];

					line.Note = moduleStream.Read_UINT8();
					line.Sample = moduleStream.Read_UINT8();
					line.Fx = moduleStream.Read_UINT8();
					line.VolumeTranspose = moduleStream.Read_INT8();
					line.Flags = (TrackFlag)moduleStream.Read_UINT8();
					line.FlagArgument = moduleStream.Read_UINT8();

					if (moduleStream.EndOfStream)
						return false;
				}

				tracks[i] = track;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load all FX programs
		/// </summary>
		/********************************************************************/
		private bool LoadFxs(ModuleStream moduleStream)
		{
			fxs = new FxLine[256][];

			for (int i = 0; i < 256; i++)
			{
				fxs[i] = LoadSingleFx(moduleStream);
				if (fxs[i] == null)
					return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load a single FX program
		/// </summary>
		/********************************************************************/
		private FxLine[] LoadSingleFx(ModuleStream moduleStream)
		{
			List<FxLine> lines = new List<FxLine>();

			uint fx;

			do
			{
				fx = moduleStream.Read_B_UINT32();

				if (moduleStream.EndOfStream)
					return null;

				lines.Add(new FxLine
				{
					Opcode = (FxOpcode)(fx >> 28),
					Lfo = (byte)((fx >> 24) & 0x0f),
					Value = (byte)((fx >> 16) & 0xff),
					Time = (ushort)(fx & 0xffff)
				});
			}
			while ((fx & 0xff000000) != 0);

			return lines.ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Load samples
		/// </summary>
		/********************************************************************/
		private bool LoadSamples(ModuleStream moduleStream, int[] totalSizes)
		{
			for (int i = 0; i < 32; i++)
			{
				if (totalSizes[i] == 0)
					continue;

				Sample sample = samples[i];

				sample.SampleData = moduleStream.ReadSampleData(totalSizes[i], out int readBytes);

				if (readBytes != totalSizes[i])
					return false;
			}

			return true;
		}
	}
}
