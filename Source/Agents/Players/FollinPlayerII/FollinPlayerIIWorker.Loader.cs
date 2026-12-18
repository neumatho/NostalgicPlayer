/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII.Containers;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;

namespace Polycode.NostalgicPlayer.Agent.Player.FollinPlayerII
{
	internal partial class FollinPlayerIIWorker
	{
		private int startOffset;
		private int baseValue;

		/********************************************************************/
		/// <summary>
		/// Test the file to see if it could be identified
		/// </summary>
		/********************************************************************/
		private AgentResult CheckModule(ModuleStream moduleStream)
		{
			// Check the module size
			if (moduleStream.Length < 0x432)
				return AgentResult.Unknown;

			// Check for format 1
			if (CheckFormat1(moduleStream))
				return AgentResult.Ok;

			// Check for format 2
			if (CheckFormat2(moduleStream))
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
				moduleStream.Seek(startOffset + 4, SeekOrigin.Begin);

				if (!LoadSubSongs(moduleStream, out Dictionary<int, int> subSongMapping, out uint[] sampleListOffsets))
				{
					errorMessage = Resources.IDS_TF_ERR_LOADING_SUBSONGS;
					return false;
				}

				if (!LoadTracks(moduleStream, out byte[] maxSampleNumbers))
				{
					errorMessage = Resources.IDS_TF_ERR_LOADING_TRACKS;
					return false;
				}

				if (!LoadSampleInfoAndData(moduleStream, subSongMapping, sampleListOffsets, maxSampleNumbers, out errorMessage))
					return false;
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
		/// Check for format 1 and set the data start address and delta value
		/// </summary>
		/********************************************************************/
		private bool CheckFormat1(ModuleStream moduleStream)
		{
			moduleStream.Seek(0, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			baseValue = moduleStream.Read_B_INT32();

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			moduleStream.Seek(12, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			moduleStream.Seek(18, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			moduleStream.Seek(24, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			moduleStream.Seek(30, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x4ef9)
				return false;

			startOffset = 0x432;

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Check for format 2 and set the data start address and delta value
		/// </summary>
		/********************************************************************/
		private bool CheckFormat2(ModuleStream moduleStream)
		{
			moduleStream.Seek(0, SeekOrigin.Begin);

			if (moduleStream.Read_B_UINT16() != 0x601a)
				return false;

			moduleStream.Seek(0x1c, SeekOrigin.Begin);

			// Puzznic has 0x1012 here, but that is detected as format 1
			if (moduleStream.Read_B_UINT16() != 0x1010)
				return false;

			startOffset = (int)moduleStream.Position;

			moduleStream.Seek(4, SeekOrigin.Current);

			// The next 4 longs should be equal.
			// These are Amiga addresses and points to the empty track
			uint emptyTrackAddress = moduleStream.Read_B_UINT32();

			for (int i = 0; i < 3; i++)
			{
				if (moduleStream.Read_B_UINT32() != emptyTrackAddress)
					return false;
			}

			// We only have an Amiga address, but we don't know the start
			// address. So to find the offset, we need to scan after the
			// empty track

			// Skip the rest of the header
			moduleStream.Seek(0x194 - 4 - (4 * 4), SeekOrigin.Current);

			for (long i = moduleStream.Position; i < moduleStream.Length - 6; i += 2)
			{
				if (moduleStream.Read_B_UINT16() == 0x8104)
				{
					if (moduleStream.Read_B_UINT32() == 0x32028f00)
					{
						baseValue = (int)(emptyTrackAddress - (moduleStream.Position - 6));
						return true;
					}

					moduleStream.Seek(-4, SeekOrigin.Current);
				}
			}

			return false;
		}



		/********************************************************************/
		/// <summary>
		/// Load the sub-songs
		/// </summary>
		/********************************************************************/
		private bool LoadSubSongs(ModuleStream moduleStream, out Dictionary<int, int> subSongMapping, out uint[] instrumentListOffsets)
		{
			instrumentListOffsets = new uint[16];

			// This mapping is used to map a list sub-song to an index sub-song
			subSongMapping = new Dictionary<int, int>();

			// There are always stored 16 sub-songs in the module, each
			// with 4 pointers to tracks for each channel. Start to read
			// all of them
			uint[,] subSongPointers = new uint[16, 4];

			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 4; j++)
					subSongPointers[i, j] = moduleStream.Read_B_UINT32();

				if (moduleStream.EndOfStream)
					return false;
			}

			subSongs = new List<SongInfo>();

			// Now convert the pointers and only add new sub-songs.
			// The first sub-song is always and dummy silence one, so skip this
			for (int i = 1; i < 16; i++)
			{
				SongInfo songInfo = new SongInfo();

				for (int j = 0; j < 4; j++)
					songInfo.TrackOffsets[j] = (uint)(subSongPointers[i, j] - baseValue);

				// Check if this sub-song has been taken before
				if (subSongs.Any(x => x.TrackOffsets.SequenceEqual(songInfo.TrackOffsets)))
					continue;

				subSongMapping[subSongs.Count] = i;
				subSongs.Add(songInfo);
			}

			// Each sub-song has its own instrument list, but we don't know the count
			// until the track data has been read. So until now, we just read all 16
			// pointers (one per sub-song) and remember them for later use
			for (int i = 0; i < 16; i++)
				instrumentListOffsets[i] = (uint)(moduleStream.Read_B_UINT32() - baseValue);

			if (moduleStream.EndOfStream)
				return false;

			// At last, the number of channels for each sub-song
			byte[] channelCount = new byte[16];
			if (moduleStream.Read(channelCount, 0, 16) != 16)
				return false;

			for (int i = 0; i < subSongs.Count; i++)
			{
				SongInfo songInfo = subSongs[i];

				songInfo.ChannelsUsed = channelCount[subSongMapping[i]];
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load all the tracks
		/// </summary>
		/********************************************************************/
		private bool LoadTracks(ModuleStream moduleStream, out byte[] maxSampleNumbers)
		{
			maxSampleNumbers = new byte[subSongs.Count];

			tracks = new Dictionary<uint, byte[]>();

			for (int i = 0; i < subSongs.Count; i++)
			{
				SongInfo songInfo = subSongs[i];

				if (!LoadSubSongTracks(moduleStream, songInfo, out byte maxSample))
					return false;

				maxSampleNumbers[i] = maxSample;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load tracks for a single sub-song, inclusive gosub tracks
		/// </summary>
		/********************************************************************/
		private bool LoadSubSongTracks(ModuleStream moduleStream, SongInfo songInfo, out byte maxSample)
		{
			maxSample = 0;

			foreach (uint channelTrackOffset in songInfo.TrackOffsets)
			{
				bool fixedDurationEnabled = false;

				if (!LoadSingleTrack(moduleStream, channelTrackOffset, ref fixedDurationEnabled, ref maxSample))
					return false;
			}

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load a single track, inclusive gosub tracks
		/// </summary>
		/********************************************************************/
		private bool LoadSingleTrack(ModuleStream moduleStream, uint trackOffset, ref bool fixedDurationEnabled, ref byte maxSample)
		{
			if (tracks.ContainsKey(trackOffset))
				return true;

			moduleStream.Seek(trackOffset, SeekOrigin.Begin);

			List<byte> trackData = new List<byte>();

			bool trackDone = false;

			do
			{
				byte data = moduleStream.Read_UINT8();

				if (moduleStream.EndOfStream)
					return false;

				trackData.Add(data);

				if (data == 0x00)
					continue;

				if (data <= 0x7f)
				{
					// Note, but if fixed duration is not enabled,
					// a duration byte follows
					if (!fixedDurationEnabled)
						trackData.Add(moduleStream.Read_UINT8());
				}
				else
				{
					switch (data)
					{
						case 0x80:
						case 0x85:
						case 0x91:
							break;

						case 0x84:
						case 0x87:
						case 0x8a:
						case 0x8c:
						case 0x8e:
						case 0x90:
						{
							trackData.Add(moduleStream.Read_UINT8());
							break;
						}

						case 0x86:
						case 0x88:
						{
							trackData.Add(moduleStream.Read_UINT8());
							trackData.Add(moduleStream.Read_UINT8());
							trackData.Add(moduleStream.Read_UINT8());
							break;
						}

						case 0x89:
						{
							trackData.Add(moduleStream.Read_UINT8());
							trackData.Add(moduleStream.Read_UINT8());
							trackData.Add(moduleStream.Read_UINT8());
							trackData.Add(moduleStream.Read_UINT8());
							break;
						}

						case 0x81:
						{
							data = moduleStream.Read_UINT8();
							trackData.Add(data);

							maxSample = Math.Max(maxSample, data);
							break;
						}

						case 0x82:	// Gosub
						{
							// If on odd position, an extra padding byte is added.
							// We need to have it, else goto offsets will be calculated wrongly.
							// We just have our own special value, so we know it is a pad byte
							if ((moduleStream.Position % 2) != 0)
							{
								moduleStream.Seek(1, SeekOrigin.Current);
								trackData.Add(0x88);
							}

							// Convert the address to an offset and store that
							int offset = (int)(moduleStream.Read_B_UINT32() - baseValue);

							// Some modules gosub into it's own list. This should probably
							// be a goto instead (Puzznic have this), so we fix it
							if ((offset >= trackOffset) && (offset < moduleStream.Position))
							{
								offset = (int)-(offset - trackOffset);

								if (trackData[^1] == 0x88)
									trackData[^2] = 0x92;
								else
									trackData[^1] = 0x92;

								trackDone = true;
							}
							else
							{
								// Load the new track
								long currentPosition = moduleStream.Position;

								if (!LoadSingleTrack(moduleStream, (uint)offset, ref fixedDurationEnabled, ref maxSample))
									return false;

								moduleStream.Seek(currentPosition, SeekOrigin.Begin);
							}

							trackData.Add((byte)((offset >> 24) & 0xff));
							trackData.Add((byte)((offset >> 16) & 0xff));
							trackData.Add((byte)((offset >> 8) & 0xff));
							trackData.Add((byte)(offset & 0xff));
							break;
						}

						case 0x83:	// Return
						{
							trackDone = true;
							break;
						}

						case 0x8b:
						{
							data = moduleStream.Read_UINT8();
							trackData.Add(data);

							fixedDurationEnabled = data != 0;
							break;
						}

						case 0x8d:
						{
							data = moduleStream.Read_UINT8();
							trackData.Add(data);

							data &= 0x3f;
							maxSample = Math.Max(maxSample, data);
							break;
						}

						case 0x8f:
						{
							trackDone = true;
							break;
						}

						case 0x92:	// goto
						{
							// If on odd position, an extra padding byte is added.
							// We need to have it, else goto offsets will be calculated wrongly.
							// We just have our own special value, so we know it is a pad byte
							if ((moduleStream.Position % 2) != 0)
							{
								moduleStream.Seek(1, SeekOrigin.Current);
								trackData.Add(0x88);
							}

							// Convert the address to an offset and store that
							int offset = (int)(moduleStream.Read_B_UINT32() - baseValue);

							// Our own converting. If the goto goes inside the current track,
							// we convert it to a negative offset. If not, we keep the offset
							if ((offset >= trackOffset) && (offset < moduleStream.Position))
								offset = (int)-(offset - trackOffset);
							else
							{
								// Load the new track
								if (!LoadSingleTrack(moduleStream, (uint)offset, ref fixedDurationEnabled, ref maxSample))
									return false;
							}

							trackData.Add((byte)((offset >> 24) & 0xff));
							trackData.Add((byte)((offset >> 16) & 0xff));
							trackData.Add((byte)((offset >> 8) & 0xff));
							trackData.Add((byte)(offset & 0xff));

							trackDone = true;
							break;
						}

						default:
							return false;
					}
				}

				if (moduleStream.EndOfStream)
					return false;
			}
			while (!trackDone);

			tracks[trackOffset] = trackData.ToArray();

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Load the sample information and data
		/// </summary>
		/********************************************************************/
		private bool LoadSampleInfoAndData(ModuleStream moduleStream, Dictionary<int, int> subSongMapping, uint[] sampleListOffsets, byte[] maxSampleNumbers, out string errorMessage)
		{
			errorMessage = string.Empty;

			// Load the samples and make a map for each sub-song
			samples = new Dictionary<uint, Sample>();

			for (int i = 0; i < subSongs.Count; i++)
			{
				SongInfo songInfo = subSongs[i];

				int maxSamples = maxSampleNumbers[i] + 1;

				moduleStream.Seek(sampleListOffsets[subSongMapping[i]], SeekOrigin.Begin);

				uint[] sampleOffsets = new uint[maxSamples];
				moduleStream.ReadArray_B_UINT32s(sampleOffsets, 0, maxSamples);

				if (moduleStream.EndOfStream)
				{
					errorMessage = Resources.IDS_TF_ERR_LOADING_SAMPLEINFO;
					return false;
				}

				songInfo.Samples = new uint[maxSamples];

				for (int j = 0; j < maxSamples; j++)
				{
					uint sampleDataOffset = (uint)(sampleOffsets[j] - baseValue);

					songInfo.Samples[j] = sampleDataOffset;

					if (samples.ContainsKey(sampleDataOffset))
						continue;

					Sample sample = new Sample();

					moduleStream.Seek(sampleDataOffset, SeekOrigin.Begin);

					int length = moduleStream.Read_B_UINT16() * 2;

					sample.Type = (byte)(moduleStream.Read_B_UINT16() == 0x601a ? 1 : 0);

					moduleStream.Seek(46, SeekOrigin.Current);

					sample.SampleData = moduleStream.ReadSampleData(length, out int readBytes);

					if (readBytes != length)
					{
						errorMessage = Resources.IDS_TF_ERR_LOADING_SAMPLES;
						return false;
					}

					samples[sampleDataOffset] = sample;
				}
			}

			// Set the sample number matching the sorting order of the offsets
			Sample[] orderedSamples = samples.OrderBy(x => x.Key).Select(x => x.Value).ToArray();
			for (short i = 0; i < orderedSamples.Length; i++)
				orderedSamples[i].SampleNumber = i;

			return true;
		}
	}
}
