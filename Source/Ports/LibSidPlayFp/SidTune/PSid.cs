/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Security.Cryptography;
using System.Text;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Kit.C.Std;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.Exceptions;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidPlayFp;

namespace Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidTune
{
	/// <summary>
	/// Handle loading of the PSID file format
	/// </summary>
	internal sealed class PSid : SidTuneBase
	{
		private const int PSid_MaxStrLen = 32;

		/// <summary>
		/// Version 5 name, author and released share one area
		/// </summary>
		private const int PSid_V5_MetadataLen = 3 * PSid_MaxStrLen;

		/// <summary>
		/// Header has been extended for 'RSID' format
		/// The following changes are present:
		///     Id = 'RSID'
		///     Version = 2, 3, 4 or 5
		///     Play, Load and Speed reserved 0
		///     PSidSpecific flag is called C64BASIC flag
		///     Init cannot be under ROMS/IO memory area
		///     Load address cannot be less than 0x07E8
		///     Info strings may be 32 characters long without trailing zero
		/// </summary>
		private class PSidHeader
		{
			public uint32_t Id;									// 'PSID' or 'RSID' (ASCII)
			public uint16_t Version;							// 1, 2, 3, 4 or 5
			public uint16_t Data;								// 16-bit offset to binary data in file
			public uint16_t Load;								// 16-bit C64 address to load file to
			public uint16_t Init;								// 16-bit C64 address of init subroutine
			public uint16_t Play;								// 16-bit C64 address of play subroutine
			public uint16_t Songs;								// Number of songs
			public uint16_t Start;								// Start song out of [1..256]
			public uint32_t Speed;								// 32-bit speed info
																// bit: 0=50 Hz, 1=CIA 1 Timer A (default: 60 Hz)
			public readonly byte[] Name = new byte[PSid_MaxStrLen];		// ASCII strings, 31 characters long and
			public readonly byte[] Author = new byte[PSid_MaxStrLen];	// terminated by a trailing zero
			public readonly byte[] Released = new byte[PSid_MaxStrLen];
			public uint16_t Flags;								// Only version >= 2
			public uint8_t RelocStartPage;						// Only version >= 2ng
			public uint8_t RelocPages;							// Only version >= 2ng
			public uint8_t SidChipBase2;						// Only version >= 3
			public uint8_t SidChipBase3;						// Only version >= 4
																// Version 5: multiSidConfig and sidAddressConfigStart
			public readonly uint8_t[] Metadata = new uint8_t[PSid_V5_MetadataLen];	// Version 5: name, author and released as one area, same bytes as the fields above
		}

		private const uint PSID_MUS = 1 << 0;
		private const uint PSID_SPECIFIC = 1 << 1;				// These two are mutually exclusive
		private const uint PSID_BASIC = 1 << 1;
		private const uint PSID_CLOCK = 3 << 2;
		private const uint PSID_SIDMODEL = 3 << 4;
		private const uint PSID_PANLAYOUT = 3 << 6;				// Version 5 only
		private const uint PSID_PANMODE = 3 << 8;				// Version 5 only
		private const uint PSID_SONGLENGTHS = 1 << 10;			// Version 5 only
		private const uint PSID_FMOPL = 1 << 11;				// Version 5 only

		private const uint PSID_CLOCK_UNKNOWN = 0;
		private const uint PSID_CLOCK_PAL = 1 << 2;
		private const uint PSID_CLOCK_NTSC = 1 << 3;
		private const uint PSID_CLOCK_ANY = PSID_CLOCK_PAL | PSID_CLOCK_NTSC;

		private const uint PSID_SIDMODEL_UNKNOWN = 0;
		private const uint PSID_SIDMODEL_6581 = 1;
		private const uint PSID_SIDMODEL_8580 = 2;
		private const uint PSID_SIDMODEL_ANY = PSID_SIDMODEL_6581 | PSID_SIDMODEL_8580;

		private const int PSid_HeaderSize = 118;
		private const int PSidV2_HeaderSize = PSid_HeaderSize + 6;

		// Magic fields
		private const uint PSID_ID = 0x50534944;
		private const uint RSID_ID = 0x52534944;

		private static readonly c_uint[][] steps =
		[
			[ 0x0020, 0x0020 ],
			[ 0x0040, 0x0040 ],
			[ 0x0080, 0x0080 ],
			[ 0x0100, 0x0100 ],
			[ 0x0020, 0x0060 ],
			[ 0x0020, 0x00e0 ],
			[ 0x0100, 0x0300 ]
		];

		/********************************************************************/
		/// <summary>
		/// Will try to load the file as a PSID file. Return an object if
		/// recognized as a PSID file, else NULL. If any errors occurred
		/// while loading, an LoadErrorException is thrown
		/// </summary>
		/********************************************************************/
		public static SidTuneBase Load(buffer_t dataBuf)
		{
			// File format check
			if (dataBuf.Length < 4)
				return null;

			uint32_t magic = SidEndian.Endian_Big32(dataBuf);
			if ((magic != PSID_ID) && (magic != RSID_ID))
				return null;

			PSidHeader header = ReadHeader(dataBuf);

			PSid tune = new PSid();
			tune.TryLoad(header, dataBuf);

			return tune;
		}



		/********************************************************************/
		/// <summary>
		/// Calculates the MD5 hash of the tune
		/// </summary>
		/********************************************************************/
		public override byte[] CreateMD5New()
		{
			using (MD5 md5 = MD5.Create())
			{
				// The calculation is now simplified.
				// All the header + all the data
				return md5.ComputeHash(m_cache.ToArray(), 0, m_cache.Length);
			}
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Decode SID model flags
		/// </summary>
		/********************************************************************/
		private SidTuneInfo.model_t GetSidModel(uint_least16_t modelFlag)
		{
			if ((modelFlag & PSID_SIDMODEL_ANY) == PSID_SIDMODEL_ANY)
				return SidTuneInfo.model_t.SIDMODEL_ANY;

			if ((modelFlag & PSID_SIDMODEL_6581) != 0)
				return SidTuneInfo.model_t.SIDMODEL_6581;

			if ((modelFlag & PSID_SIDMODEL_8580) != 0)
				return SidTuneInfo.model_t.SIDMODEL_8580;

			return SidTuneInfo.model_t.SIDMODEL_UNKNOWN;
		}



		/********************************************************************/
		/// <summary>
		/// Check if extra SID address is valid for PSID specs.
		/// </summary>
		/********************************************************************/
		private bool ValidateAddress(uint_least8_t address)
		{
			// Only even values are valid
			if ((address & 1) != 0)
				return false;

			// Ranges $00-$41 ($D000-$D410) and $80-$DF ($D800-$DDF0) are invalid.
			// Any invalid value means that no second SID is used, like $00
			if ((address <= 0x41) || ((address >= 0x80) && (address <= 0xdf)))
				return false;

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Generate the SID addresses of a version 5 file
		/// </summary>
		/********************************************************************/
		private void GenerateSidAddresses(uint_least8_t multiSidConfig, uint_least8_t startByte, bool fmOpl, vector<uint_least16_t> addresses)
		{
			c_uint count = (c_uint)(multiSidConfig & 0x0f);
			if (count < 2)
				return;

			c_uint config = (c_uint)(multiSidConfig >> 4);
			if (config > 6)
				throw new LoadErrorException(Resources.IDS_SID_ERR_V5_RESERVED_SID_CONFIG);

			// An invalid start byte means the standard start address
			bool hasStart = ValidateAddress(startByte);

			c_uint address = 0xd400;

			for (c_uint i = 1; i < count; i++)
			{
				if ((i == 1) && hasStart)
					address = (c_uint)(0xd000 | (startByte << 4));
				else
				{
					// With a start byte the first step goes from SID #2 to SID #3
					c_uint stepIdx = (c_uint)((i - (hasStart ? 2 : 1)) & 1);
					address += steps[config][stepIdx];

					// Resume at $DE00 keeping the overshoot past $D7E0
					if ((address >= 0xd800) && (address < 0xde00))
						address += 0xde00 - 0xd800;
				}

				if (address > 0xdfe0)
					break;

				if (fmOpl && (address >= 0xdf00))
					throw new LoadErrorException(Resources.IDS_SID_ERR_V5_FMOPL_OVERLAP);

				addresses.push_back((uint_least16_t)address);
			}

			if (addresses.size() < count)
				throw new LoadErrorException(Resources.IDS_SID_ERR_V5_TOO_MANY_SIDS);
		}



		/********************************************************************/
		/// <summary>
		/// Decode the version 5 metadata area
		/// </summary>
		/********************************************************************/
		private bool ParseMetadataV5(CPointer<uint8_t> area, vector<StdString> strings)
		{
			c_int len = PSid_V5_MetadataLen;

			// Name
			c_int nameEnd = 0;

			while ((nameEnd < len) && (area[nameEnd] != 0))
				nameEnd++;

			if ((nameEnd == 0) || (nameEnd == len))
				return false;

			// Author, skip the padding
			c_int authorStart = nameEnd + 1;

			while ((authorStart < len) && (area[authorStart] == 0))
				authorStart++;

			c_int authorEnd = authorStart;

			while ((authorEnd < len) && (area[authorEnd] != 0))
				authorEnd++;

			if ((authorStart == len) || (authorEnd == len))
				return false;

			// Released, a terminator is not needed if it fills the area
			c_int releasedStart = authorEnd + 1;

			while ((releasedStart < len) && (area[releasedStart] == 0))
				releasedStart++;

			c_int releasedEnd = releasedStart;

			while ((releasedEnd < len) && (area[releasedEnd] != 0))
				releasedEnd++;

			if (releasedStart == len)
				return false;

			CPointer<byte> chars = area.Cast<byte>();
			strings.push_back(new StdString(chars, (size_t)nameEnd));
			strings.push_back(new StdString(chars + authorStart, (size_t)(authorEnd - authorStart)));
			strings.push_back(new StdString(chars + releasedStart, (size_t)(releasedEnd - releasedStart)));

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Compute the version 5 panning of every SID
		/// </summary>
		/********************************************************************/
		private vector<SidTuneInfo.pan_t> ComputePanning(c_uint layout, c_uint mode, c_uint n)
		{
			vector<SidTuneInfo.pan_t> pan = new vector<SidTuneInfo.pan_t>(n, SidTuneInfo.pan_t.PAN_CENTER);

			if ((n < 2) || (layout == 3))
				return pan;

			c_uint centerFirstCount = n - ((n / 3) * 2);

			switch (mode)
			{
				// Direct
				// Reverse
				case 0:
				case 1:
				{
					for (c_uint i = 0; i < n; i++)
					{
						switch (layout)
						{
							case 0:
							{
								pan[i] = (i % 2) == 0 ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;
								break;
							}

							case 1:
							{
								pan[i] = (i % 3) == 0 ? SidTuneInfo.pan_t.PAN_LEFT : (i % 3) == 1 ? SidTuneInfo.pan_t.PAN_CENTER : SidTuneInfo.pan_t.PAN_RIGHT;
								break;
							}

							default:
							{
								pan[i] = i < centerFirstCount ? SidTuneInfo.pan_t.PAN_CENTER : ((i - centerFirstCount) % 2) == 0 ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;
								break;
							}
						}
					}

					if (mode == 1)
					{
						// Swap left and right
						for (c_uint i = 0; i < n; i++)
						{
							if (pan[i] == SidTuneInfo.pan_t.PAN_LEFT)
								pan[i] = SidTuneInfo.pan_t.PAN_RIGHT;
							else if (pan[i] == SidTuneInfo.pan_t.PAN_RIGHT)
								pan[i] = SidTuneInfo.pan_t.PAN_LEFT;
						}

						// Center first: move the center assignments to the end
						if (layout == 2)
						{
							vector<SidTuneInfo.pan_t> moved = new vector<SidTuneInfo.pan_t>();

							for (c_uint i = 0; i < n; i++)
							{
								if (pan[i] != SidTuneInfo.pan_t.PAN_CENTER)
									moved.push_back(pan[i]);
							}

							moved.resize(n, SidTuneInfo.pan_t.PAN_CENTER);
							pan.swap(moved);
						}
					}

					break;
				}

				// Group
				case 2:
				{
					if (layout == 0)
					{
						// Groups of two, alternating left and right, two SIDs are split
						c_uint groupSize = n == 2 ? 1U : 2U;

						for (c_uint i = 0; i < n; i++)
							pan[i] = ((i / groupSize) % 2) == 0 ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;
					}
					else if (layout == 1)
					{
						// One group of up to 9 SIDs or a group of 6 and the remaining ones
						c_uint first = n <= 9 ? n : 6;
						c_uint pos = 0;

						for (c_uint g = 0; g < 2; g++)
						{
							c_uint size = g == 0 ? first : n - first;
							c_uint sides = (size + 1) / 3;

							for (c_uint i = 0; i < size; i++, pos++)
								pan[pos] = i < sides ? SidTuneInfo.pan_t.PAN_LEFT : i < (size - sides) ? SidTuneInfo.pan_t.PAN_CENTER : SidTuneInfo.pan_t.PAN_RIGHT;
						}
					}
					else
					{
						c_uint sides = n / 3;
						c_uint centers = n - (sides * 2);
						c_uint pos = centers;

						if (sides == 1)
						{
							pan[pos++] = SidTuneInfo.pan_t.PAN_LEFT;
							pan[pos++] = SidTuneInfo.pan_t.PAN_RIGHT;
						}
						else if (sides > 1)
						{
							c_uint remaining = sides;

							if ((sides % 2) != 0)
							{
								// Odd: three on each side first
								for (c_uint i = 0; i < 3; i++)
									pan[pos++] = SidTuneInfo.pan_t.PAN_LEFT;

								for (c_uint i = 0; i < 3; i++)
									pan[pos++] = SidTuneInfo.pan_t.PAN_RIGHT;

								remaining -= 3;
							}

							// Alternate pairs, left first, remaining is even
							for (bool left = true; remaining > 0; left = !left)
							{
								SidTuneInfo.pan_t side = left ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;

								pan[pos++] = side;
								pan[pos++] = side;

								if (!left)
									remaining -= 2;
							}
						}
					}

					break;
				}

				// Spread
				default:
				{
					if (layout == 0)
					{
						// An odd total adds one to the left
						c_uint left = (n + 1) / 2;

						for (c_uint i = 0; i < n; i++)
							pan[i] = i < left ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;
					}
					else
					{
						c_uint sides = n / 3;
						c_uint centers = n - (sides * 2);

						for (c_uint i = 0; i < n; i++)
						{
							if (layout == 1)    // Left, center, right
								pan[i] = i < sides ? SidTuneInfo.pan_t.PAN_LEFT : i < (sides + centers) ? SidTuneInfo.pan_t.PAN_CENTER : SidTuneInfo.pan_t.PAN_RIGHT;
							else    // Center, left, right
								pan[i] = i < centers ? SidTuneInfo.pan_t.PAN_CENTER : i < (centers + sides) ? SidTuneInfo.pan_t.PAN_LEFT : SidTuneInfo.pan_t.PAN_RIGHT;
						}
					}

					break;
				}
			}

			return pan;
		}



		/********************************************************************/
		/// <summary>
		/// Decode an embedded song length entry to milliseconds.
		/// Two BCD words, MM:SS and 0MMM
		/// </summary>
		/********************************************************************/
		private uint_least32_t DecodeSongLength(CPointer<uint8_t> entry)
		{
			// Every nibble must be a decimal digit and the milliseconds
			// most significant digit must be zero
			for (c_int i = 0; i < 4; i++)
			{
				if (((entry[i] >> 4) > 9) || ((entry[i] & 0x0f) > 9))
					return 0;
			}

			if ((entry[2] >> 4) != 0)
				return 0;

			c_uint minutes = (c_uint)(((entry[0] >> 4) * 10) + (entry[0] & 0x0f));
			c_uint seconds = (c_uint)(((entry[1] >> 4) * 10) + (entry[1] & 0x0f));

			if (seconds > 59)
				return 0;

			c_uint millis = (c_uint)(((entry[2] & 0x0f) * 100) + ((entry[3] >> 4) * 10) + (entry[3] & 0x0f));

			return (((minutes * 60) + seconds) * 1000) + millis;
		}



		/********************************************************************/
		/// <summary>
		/// Read PSID file header
		/// </summary>
		/********************************************************************/
		private static PSidHeader ReadHeader(buffer_t dataBuf)
		{
			// Due to security concerns, input must be at least as long as version 1
			// header plus 16-bit C64 load address. That is the area which will be
			// accessed
			if (dataBuf.Size() < (PSid_HeaderSize + 2))
				throw new LoadErrorException(Resources.IDS_SID_ERR_TRUNCATED);

			PSidHeader hdr = new PSidHeader();

			// Read v1 fields
			hdr.Id = SidEndian.Endian_Big32(dataBuf);
			hdr.Version = SidEndian.Endian_Big16(dataBuf + 4);
			hdr.Data = SidEndian.Endian_Big16(dataBuf + 6);
			hdr.Load = SidEndian.Endian_Big16(dataBuf + 8);
			hdr.Init = SidEndian.Endian_Big16(dataBuf + 10);
			hdr.Play = SidEndian.Endian_Big16(dataBuf + 12);
			hdr.Songs = SidEndian.Endian_Big16(dataBuf + 14);
			hdr.Start = SidEndian.Endian_Big16(dataBuf + 16);
			hdr.Speed = SidEndian.Endian_Big32(dataBuf + 18);

			CMemory.memcpy(hdr.Name, dataBuf + 22, PSid_MaxStrLen);
			CMemory.memcpy(hdr.Author, dataBuf + 54, PSid_MaxStrLen);
			CMemory.memcpy(hdr.Released, dataBuf + 86, PSid_MaxStrLen);
			CMemory.memcpy(hdr.Metadata, dataBuf + 22, PSid_V5_MetadataLen);

			if (hdr.Version >= 2)
			{
				if (dataBuf.Size() < (PSidV2_HeaderSize + 2))
					throw new LoadErrorException(Resources.IDS_SID_ERR_TRUNCATED);

				// Read v2/3/4 fields
				hdr.Flags = SidEndian.Endian_Big16(dataBuf + 118);
				hdr.RelocStartPage = dataBuf[120];
				hdr.RelocPages = dataBuf[121];
				hdr.SidChipBase2 = dataBuf[122];
				hdr.SidChipBase3 = dataBuf[123];
			}

			return hdr;
		}



		/********************************************************************/
		/// <summary>
		/// Load PSID file
		/// </summary>
		/********************************************************************/
		private void TryLoad(PSidHeader header, buffer_t dataBuf)
		{
			SidTuneInfo.compatibility_t compatibility = SidTuneInfo.compatibility_t.COMPATIBILITY_C64;

			// Require a valid ID and version number
			if (header.Id == PSID_ID)
			{
				switch (header.Version)
				{
					case 1:
					{
						compatibility = SidTuneInfo.compatibility_t.COMPATIBILITY_PSID;
						break;
					}

					case 2:
					case 3:
					case 4:
					case 5:
						break;

					default:
						throw new LoadErrorException(Resources.IDS_SID_ERR_UNKNOWN_PSID);
				}

				info.formatString = Resources.IDS_SID_FORMAT_PSID;
			}
			else if (header.Id == RSID_ID)
			{
				switch (header.Version)
				{
					case 2:
					case 3:
					case 4:
					case 5:
						break;

					default:
						throw new LoadErrorException(Resources.IDS_SID_ERR_UNKNOWN_RSID);
				}

				info.formatString = Resources.IDS_SID_FORMAT_RSID;
				compatibility = SidTuneInfo.compatibility_t.COMPATIBILITY_R64;
			}

			m_fileOffset = header.Data;
			info.loadAddr = header.Load;
			info.initAddr = header.Init;
			info.playAddr = header.Play;
			info.songs = header.Songs;
			info.startSong = header.Start;
			info.compatibility = compatibility;
			info.relocPages = 0;
			info.relocStartPage = 0;

			uint_least32_t speed = header.Speed;
			SidTuneInfo.clock_t clock = SidTuneInfo.clock_t.CLOCK_UNKNOWN;

			bool musPlayer = false;

			if (header.Version >= 2)
			{
				uint_least16_t flags = header.Flags;

				// Check clock
				if ((flags & PSID_MUS) != 0)
				{
					// MUS tunes run at any speed
					clock = SidTuneInfo.clock_t.CLOCK_ANY;
					musPlayer = true;
				}
				else
				{
					switch (flags & PSID_CLOCK)
					{
						case PSID_CLOCK_ANY:
						{
							clock = SidTuneInfo.clock_t.CLOCK_ANY;
							break;
						}

						case PSID_CLOCK_PAL:
						{
							clock = SidTuneInfo.clock_t.CLOCK_PAL;
							break;
						}

						case PSID_CLOCK_NTSC:
						{
							clock = SidTuneInfo.clock_t.CLOCK_NTSC;
							break;
						}
					}
				}

				// These flags is only available for the appropriate
				// file formats
				switch (compatibility)
				{
					case SidTuneInfo.compatibility_t.COMPATIBILITY_C64:
					{
						if ((flags & PSID_SPECIFIC) != 0)
							info.compatibility = SidTuneInfo.compatibility_t.COMPATIBILITY_PSID;

						break;
					}

					case SidTuneInfo.compatibility_t.COMPATIBILITY_R64:
					{
						if ((flags & PSID_BASIC) != 0)
							info.compatibility = SidTuneInfo.compatibility_t.COMPATIBILITY_BASIC;

						break;
					}
				}

				info.clockSpeed = clock;

				info.sidModels[0] = GetSidModel((uint_least16_t)(flags >> 4));

				info.relocStartPage = header.RelocStartPage;
				info.relocPages = header.RelocPages;

				if (header.Version == 5)
				{
					// The bits 6-9 and the offsets 122 and 123 have another meaning
					// in version 5, all SIDs use the model of the first one
					GenerateSidAddresses(header.SidChipBase2, header.SidChipBase3, (flags & PSID_FMOPL) != 0, info.sidChipAddresses);

					c_uint sids = (c_uint)info.sidChipAddresses.size();
					SidTuneInfo.model_t model = info.sidModels[0];
					info.sidModels.assign(sids, model);

					info.hasPanning = true;
					info.panLayout = (SidTuneInfo.panlayout_t)((flags & PSID_PANLAYOUT) >> 6);
					info.panMode = (SidTuneInfo.panmode_t)((flags & PSID_PANMODE) >> 8);
					info.sidPannings = ComputePanning((flags & PSID_PANLAYOUT) >> 6, (flags & PSID_PANMODE) >> 8, sids);

					info.fmOpl = (flags & PSID_FMOPL) != 0;

					if ((flags & PSID_SONGLENGTHS) != 0)
					{
						// The table has one entry per song and ends the file
						size_t songs = header.Songs != 0 ? header.Songs : 1U;
						size_t tableLen = songs * 4;

						if ((dataBuf.Size() < header.Data) || ((dataBuf.Size() - header.Data) < tableLen))
							throw new LoadErrorException(Resources.IDS_SID_ERR_V5_SONGLENGTHS_TRUNCATED);

						CPointer<uint8_t> table = dataBuf + dataBuf.Size() - tableLen;
						size_t entries = songs < MAX_SONGS ? songs : MAX_SONGS;

						for (size_t i = 0; i < entries; i++)
							info.songLengths.push_back(DecodeSongLength(table + (i * 4)));

						m_trailerLen = (uint_least32_t)tableLen;
					}
				}
				else if (header.Version >= 3)
				{
					if (ValidateAddress(header.SidChipBase2))
					{
						info.sidChipAddresses.push_back((uint_least16_t)(0xd000 | (header.SidChipBase2 << 4)));
						info.sidModels.push_back(GetSidModel((uint_least16_t)(flags >> 6)));
					}

					if (header.Version >= 4)
					{
						if ((header.SidChipBase3 != header.SidChipBase2) && ValidateAddress(header.SidChipBase3))
						{
							info.sidChipAddresses.push_back((uint_least16_t)(0xd000 | (header.SidChipBase3 << 4)));
							info.sidModels.push_back(GetSidModel((uint_least16_t)(flags >> 8)));
						}
					}
				}
			}

			// Check reserved fields to force real C64 compliance
			// as required by the RSID specification
			if (compatibility == SidTuneInfo.compatibility_t.COMPATIBILITY_R64)
			{
				if ((info.loadAddr != 0) || (info.playAddr != 0) || (speed != 0))
					throw new LoadErrorException(Resources.IDS_SID_ERR_INVALID);

				// Real C64 tunes appear as CIA
				speed = ~(uint_least32_t)0;
			}

			// Create the speed/clock setting table
			ConvertOldStyleSpeedToTables(speed, clock);

			// Copy the info strings
			// Version 5 falls back to the fixed size fields if the
			// variable length ones are not valid
			if ((header.Version != 5) || !ParseMetadataV5(header.Metadata, info.infoString))
			{
				info.infoString.push_back(new StdString(header.Name, PSid_MaxStrLen));
				info.infoString.push_back(new StdString(header.Author, PSid_MaxStrLen));
				info.infoString.push_back(new StdString(header.Released, PSid_MaxStrLen));
			}

			if (musPlayer)
				throw new LoadErrorException(Resources.IDS_SID_ERR_PSID_MUS);
		}
		#endregion
	}
}
