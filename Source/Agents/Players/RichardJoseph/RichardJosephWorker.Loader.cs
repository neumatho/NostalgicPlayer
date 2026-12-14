/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.RichardJoseph.Containers;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;

namespace Polycode.NostalgicPlayer.Agent.Player.RichardJoseph
{
	internal partial class RichardJosephWorker
	{
		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		private AgentResult CheckModule(ModuleStream moduleStream)
		{
			// Check the module size
			if (moduleStream.Length < 16)
				return AgentResult.Unknown;

			// Read the module mark
			moduleStream.Seek(0, SeekOrigin.Begin);
			string mark = moduleStream.ReadMark(8, false);

			// Check the mark
			if (mark.StartsWith("RJP") && (mark.Substring(4) == "SMOD") && (mark[3] >= '0') && (mark[3] <= '9'))
			{
				// The first sample offset has to be 0. Aquatic Games do not, but it can't be played anyway
				moduleStream.Seek(12, SeekOrigin.Begin);

				if (moduleStream.Read_B_UINT32() == 0)
					return AgentResult.Ok;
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
				ModuleStream moduleStream = fileInfo.ModuleStream;
				moduleStream.Seek(8, SeekOrigin.Begin);

				if (!LoadSampleInfo(moduleStream))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				if (!LoadEnvelopes(moduleStream))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_ENVELOPES;
					return false;
				}

				if (!LoadSubSongs(moduleStream))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_SUBSONGS;
					return false;
				}

				if (!LoadOffsets(moduleStream, out uint[] positionListOffsets, out uint[] trackOffsets))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_OFFSETS;
					return false;
				}

				if (!LoadPositionLists(moduleStream, positionListOffsets))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_POSITION_LISTS;
					return false;
				}

				if (!LoadTracks(moduleStream, trackOffsets))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_TRACKS;
					return false;
				}

				if (!LoadSamples(fileInfo))
				{
					errorMessage = Resources.IDS_RJ_ERR_LOADING_SAMPLES;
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
		private bool LoadSampleInfo(ModuleStream moduleStream)
		{
			uint sectionLength = moduleStream.Read_B_UINT32();
			if ((sectionLength == 0) || ((sectionLength % 32) != 0))
				return false;

			uint numberOfSamples = sectionLength / 32;
			samples = new Sample[numberOfSamples];

			for (uint i = 0; i < numberOfSamples; i++)
			{
				Sample sample = new Sample();

				sample.SampleOffset = moduleStream.Read_B_UINT32();
				sample.VibratoTableOffset = moduleStream.Read_B_UINT32();
				sample.TremoloTableOffset = moduleStream.Read_B_UINT32();
				sample.EnvelopeNumber = moduleStream.Read_B_UINT16();
				sample.Volume = moduleStream.Read_B_INT16();
				sample.SampleStart = moduleStream.Read_B_UINT16();
				sample.SampleLength = moduleStream.Read_B_UINT16();
				sample.LoopStart = moduleStream.Read_B_UINT16();
				sample.LoopLength = moduleStream.Read_B_UINT16();
				sample.VibratoLoopStart = moduleStream.Read_B_UINT16();
				sample.VibratoLength = moduleStream.Read_B_UINT16();
				sample.TremoloLoopStart = moduleStream.Read_B_UINT16();
				sample.TremoloLength = moduleStream.Read_B_UINT16();

				if (moduleStream.EndOfStream)
					return false;

				if ((sample.EnvelopeNumber % 6) != 0)
					return false;

				sample.SampleStart *= 2;
				sample.EnvelopeNumber /= 6;

				samples[i] = sample;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the envelopes
		/// </summary>
		/********************************************************************/
		private bool LoadEnvelopes(ModuleStream moduleStream)
		{
			uint sectionLength = moduleStream.Read_B_UINT32();
			if ((sectionLength == 0) || ((sectionLength % 6) != 0))
				return false;

			uint numberOfEnvelopes = sectionLength / 6;
			envelopes = new Envelope[numberOfEnvelopes];

			for (uint i = 0; i < numberOfEnvelopes; i++)
			{
				Envelope envelope = new Envelope();

				envelope.StartValue = moduleStream.Read_UINT8();
				envelope.AttackValue = moduleStream.Read_UINT8();
				envelope.AttackDuration = moduleStream.Read_UINT8();
				envelope.DecayValue = moduleStream.Read_UINT8();
				envelope.DecayDuration = moduleStream.Read_UINT8();
				envelope.ReleaseDuration = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				envelopes[i] = envelope;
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
			uint sectionLength = moduleStream.Read_B_UINT32();
			if ((sectionLength == 0) || ((sectionLength % 4) != 0))
				return false;

			subSongs = new List<SongInfo>();

			for (uint i = sectionLength, j = 0; i > 0; i -= 4, j++)
			{
				SongInfo songInfo = new SongInfo();

				moduleStream.ReadInto(songInfo.PositionLists, 0, 4);

				if (moduleStream.EndOfStream)
					return false;

				// Just remember all sub-songs. A filter is made later when loading
				// the position lists
				subSongs.Add(songInfo);
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the position list and track offsets
		/// </summary>
		/********************************************************************/
		private bool LoadOffsets(ModuleStream moduleStream, out uint[] positionListOffsets, out uint[] trackOffsets)
		{
			positionListOffsets = LoadOffsetList(moduleStream);
			if (positionListOffsets == null)
			{
				trackOffsets = null;
				return false;
			}

			trackOffsets = LoadOffsetList(moduleStream);
			if (trackOffsets == null)
			{
				positionListOffsets = null;
				return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load a single offset list
		/// </summary>
		/********************************************************************/
		private uint[] LoadOffsetList(ModuleStream moduleStream)
		{
			uint sectionLength = moduleStream.Read_B_UINT32();
			if ((sectionLength == 0) || ((sectionLength % 4) != 0))
				return null;

			uint numberOfOffsets = sectionLength / 4;
			uint[] offsets = new uint[numberOfOffsets];

			moduleStream.ReadArray_B_UINT32s(offsets, 0, (int)numberOfOffsets);

			if (moduleStream.EndOfStream)
				return null;

			return offsets;
		}



		/********************************************************************/
		/// <summary>
		/// Load all the position lists
		/// </summary>
		/********************************************************************/
		private bool LoadPositionLists(ModuleStream moduleStream, uint[] positionListOffsets)
		{
			uint sectionLength = moduleStream.Read_B_UINT32();
			if (sectionLength == 0)
				return false;

			List<byte> extraPositionListsToLoad = new List<byte>();

			positionLists = new Dictionary<byte, byte[]>();
			long startPosition = moduleStream.Position;

			List<SongInfo> newSubSongs = new List<SongInfo>();

			for (int i = 0; i < subSongs.Count; i++)
			{
				SongInfo songInfo = subSongs[i];

				// First make a check for valid position list numbers
				for (int j = 0; j < 4; j++)
				{
					if (songInfo.PositionLists[j] >= positionListOffsets.Length)
						songInfo.PositionLists[j] = 0;
				}

				if (
					// If all position list numbers are the same, it is an empty song
					((songInfo.PositionLists[0] == songInfo.PositionLists[1]) && (songInfo.PositionLists[0] == songInfo.PositionLists[2]) && (songInfo.PositionLists[0] == songInfo.PositionLists[3])) ||
					// Check if the same sub-song has been defined before
					(newSubSongs.Any(x => (songInfo.PositionLists[0] == x.PositionLists[0]) && (songInfo.PositionLists[1] == x.PositionLists[1]) && (songInfo.PositionLists[2] == x.PositionLists[2]) && (songInfo.PositionLists[3] == x.PositionLists[3])))
					)
				{
					continue;
				}

				newSubSongs.Add(songInfo);

				for (int j = 0; j < 4; j++)
				{
					// Only load position lists that's actually in use
					byte listNumber = songInfo.PositionLists[j];
					if (listNumber == 0)	// 0 means channel do not play anything
						continue;

					// Check if the position list already has been loaded
					if (positionLists.ContainsKey(listNumber))
						continue;

					byte[] list = LoadSinglePositionList(moduleStream, startPosition, sectionLength, listNumber, positionListOffsets);
					if (list == null)
						return false;

					positionLists[listNumber] = list;

					// Check if an extra position list needs to be loaded
					if ((list[^3] == 0) && (list[^2] >= 0x80))
						extraPositionListsToLoad.Add(list[^1]);
				}
			}

			// Load extra position lists if any
			for (int i = 0; i < extraPositionListsToLoad.Count; i++)
			{
				byte listNumber = extraPositionListsToLoad[i];

				// Check if the position list already has been loaded
				if (positionLists.ContainsKey(listNumber))
					continue;

				byte[] list = LoadSinglePositionList(moduleStream, startPosition, sectionLength, listNumber, positionListOffsets);
				if (list == null)
					return false;

				positionLists[listNumber] = list;

				// Check if an extra position list needs to be loaded
				if ((list[^3] == 0) && (list[^2] >= 0x80))
					extraPositionListsToLoad.Add(list[^1]);
			}

			subSongs = newSubSongs;

			// Make sure the file pointer is on the next section
			moduleStream.Seek(startPosition + sectionLength, SeekOrigin.Begin);

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load a single position list
		/// </summary>
		/********************************************************************/
		private byte[] LoadSinglePositionList(ModuleStream moduleStream, long startPosition, uint sectionLength, byte listNumber, uint[] positionListOffsets)
		{
			uint startOffset = positionListOffsets[listNumber];
			uint endOffset = uint.MaxValue;

			// In Chaos Engine - World 4, there are two equal position list offsets
			// right after each other. To prevent an empty list, check for this
			byte searchListNumber = listNumber;
			while (searchListNumber < (positionListOffsets.Length - 1))
			{
				if (startOffset != positionListOffsets[searchListNumber + 1])
				{
					endOffset = positionListOffsets[searchListNumber + 1];
					break;
				}

				searchListNumber++;
			}

			if (endOffset == uint.MaxValue)
				endOffset = sectionLength;

			moduleStream.Seek(startPosition + startOffset, SeekOrigin.Begin);

			List<byte> list = new List<byte>();

			uint i;
			for (i = startOffset; i < endOffset; i++)
			{
				byte val = moduleStream.Read_UINT8();
				if (moduleStream.EndOfStream)
					return null;

				list.Add(val);

				if (val == 0)
				{
					// End of list
					uint bytesLeft = endOffset - i - 1;

					// Some modules missing the extra byte after the end-of-list byte,
					// so add that
					if (bytesLeft == 0)
						list.Add(0);
					else
					{
						val = moduleStream.Read_UINT8();
						list.Add(val);
						bytesLeft--;

						if (val >= 0x80)
						{
							if (bytesLeft == 0)
								list.Add(listNumber);
							else
								list.Add(moduleStream.Read_UINT8());
						}
					}

					break;
				}
			}

			if (i == endOffset)
			{
				// No end-of-list byte at all
				list.Add(0);
				list.Add(0);
			}

			return list.ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Load all the tracks
		/// </summary>
		/********************************************************************/
		private bool LoadTracks(ModuleStream moduleStream, uint[] trackOffsets)
		{
			uint sectionLength = moduleStream.Read_B_UINT32();
			if (sectionLength == 0)
				return false;

			tracks = new Dictionary<byte, byte[]>();
			long startPosition = moduleStream.Position;

			foreach (byte[] positionList in positionLists.Values)
			{
				foreach (byte trackNum in positionList)
				{
					if (trackNum == 0)
						break;

					// Check if the track already has been loaded
					if (tracks.ContainsKey(trackNum))
						continue;

					moduleStream.Seek(startPosition + trackOffsets[trackNum], SeekOrigin.Begin);

					byte[] track = LoadSingleTrack(moduleStream);
					if (track == null)
						return false;

					tracks[trackNum] = track;
				}
			}

			// Make sure the file pointer is on the next section
			moduleStream.Seek(startPosition + sectionLength, SeekOrigin.Begin);

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load a single track
		/// </summary>
		/********************************************************************/
		private byte[] LoadSingleTrack(ModuleStream moduleStream)
		{
			List<byte> trackData = new List<byte>();

			for (;;)
			{
				byte val = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return null;

				if (val < 0x80)
				{
					// Notes are byte offsets into the period table
					// which contains 16-bit numbers
					val /= 2;
					trackData.Add(val);
					continue;
				}

				trackData.Add(val);

				if (val == 0x80)
					break;

				switch (val)
				{
					case 0x81:
					case 0x87:
						break;

					case 0x82:
					case 0x83:
					case 0x84:
					{
						trackData.Add(moduleStream.Read_UINT8());
						break;
					}

					case 0x85:
					{
						trackData.Add(moduleStream.Read_UINT8());
						trackData.Add(moduleStream.Read_UINT8());
						break;
					}

					case 0x86:
					{
						trackData.Add(moduleStream.Read_UINT8());
						trackData.Add(moduleStream.Read_UINT8());
						trackData.Add(moduleStream.Read_UINT8());
						trackData.Add(moduleStream.Read_UINT8());
						trackData.Add(moduleStream.Read_UINT8());
						break;
					}

					default:
						return null;
				}
			}

			return trackData.ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Load the sample file
		/// </summary>
		/********************************************************************/
		private bool LoadSamples(PlayerFileInfo fileInfo)
		{
			ModuleStream sampleStream = fileInfo.Loader?.OpenExtraFileByExtension("ins");
			if (sampleStream == null)
				sampleStream = fileInfo.Loader?.OpenExtraFileByExtension("smp");

			if (sampleStream == null)
				return false;

			try
			{
				// Read the samples - the mark
				sampleStream.Seek(4, SeekOrigin.Begin);

				int sampleLen = (int)sampleStream.Length - 4;
				sampleData = sampleStream.ReadSampleData(sampleLen, out int readBytes);

				if (readBytes != sampleLen)
					return false;
			}
			finally
			{
				sampleStream.Dispose();
			}

			return true;
		}
	}
}
