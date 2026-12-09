/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Kit.C.Std;
using Polycode.NostalgicPlayer.Ports.LibSidPlayFp.SidPlayFp;
using Buffer = Polycode.NostalgicPlayer.Kit.C.Std.vector<byte>;

namespace Polycode.NostalgicPlayer.Ports.Tests.LibSidPlayFp.Test
{
	/// <summary>
	/// 
	/// </summary>
	[TestClass]
	public class TestPSidv5
	{
		private const int HEADERSIZE = 124;
		private const int METADATA = 22;
		private const int METADATALEN = 96;
		private const int FLAGS_HI = 118;
		private const int FLAGS_LO = 119;
		private const int MULTISIDCONFIG = 122;
		private const int SIDADDRESSSTART = 123;

		private const int FLAG_FMOPL = 0x0800;
		private const int FLAG_SONGLENGTHS = 0x0400;

		private const string Err_Reserved = "Reserved SID address configuration";
		private const string Err_TooMany = "SID count exceeds the generated SID addresses";
		private const string Err_FmOpl = "SID address overlaps the FM OPL range";
		private const string Err_Truncated = "Song length table does not fit in the file";

		/********************************************************************/
		/// <summary>
		/// A version 5 file without extra SIDs loads like a version 2 file
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestLoadOk()
		{
			Buffer data = MakeV5(0, 0, 0);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual("No errors", tune.StatusString());

			SidTuneInfo info = tune.GetInfo();
			Assert.AreEqual(1, info.SidChips());
			Assert.AreEqual(0xd400, info.SidChipBase(0));
			Assert.AreEqual(4U, info.C64DataLen());
			Assert.AreEqual((uint_least32_t)data.size(), info.DataFileLen());
			Assert.AreEqual("N", info.InfoString(0));
			Assert.AreEqual("A", info.InfoString(1));
			Assert.AreEqual("R", info.InfoString(2));
			Assert.IsTrue(info.HasPanning());
			Assert.AreEqual("C", Panning(info));
			Assert.IsFalse(info.FmOpl());
			Assert.AreEqual(0U, info.SongLength(1));
		}



		/********************************************************************/
		/// <summary>
		/// RSID accepts version 5 too
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestLoadRSidOk()
		{
			Buffer data = MakeV5(0, Multi(0, 2), 0);
			CMemory.memcpy(data.data(), "RSID".ToPointer(), 4);

			data[8] = data[9] = 0;		// loadAddress
			data[10] = data[11] = 0;    // initAddress
			data[12] = data[13] = 0;    // playAddress
			data[HEADERSIZE] = 0xe8;    // Actual load address
			data[HEADERSIZE + 1] = 0x07;

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());

			Assert.AreEqual(2, tune.GetInfo().SidChips());
			Assert.AreEqual(0xd420, tune.GetInfo().SidChipBase(1));
		}



		/********************************************************************/
		/// <summary>
		/// Version 6 is not supported
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestUnsupportedVersion()
		{
			Assert.AreEqual("Unsupported PSID version", Status(MakeHeader(6, 0, 0, 0)));
		}



		/********************************************************************/
		/// <summary>
		/// Strings longer than 32 characters use the variable length layout
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestLongMetadata()
		{
			Buffer data = MakeV5(0, 0, 0);
			StdString name = new StdString(40, (uint8_t)'n');
			StdString author = new StdString(35, (uint8_t)'a');
			StdString released = new StdString(10, (uint8_t)'r');
			SetMetadata(data, name, author, released);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(3U, tune.GetInfo().NumberOfInfoStrings());
			Assert.AreEqual(EncoderCollection.Amiga.GetString(name.c_str().AsSpan()), tune.GetInfo().InfoString(0));
			Assert.AreEqual(EncoderCollection.Amiga.GetString(author.c_str().AsSpan()), tune.GetInfo().InfoString(1));
			Assert.AreEqual(EncoderCollection.Amiga.GetString(released.c_str().AsSpan()), tune.GetInfo().InfoString(2));
		}



		/********************************************************************/
		/// <summary>
		/// Padding after the terminators is skipped
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataPadding()
		{
			Buffer data = MakeV5(0, 0, 0);
			SetMetadata(data, new StdString(33, (uint8_t)'n'), "Author", "Released", 7);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.AreEqual(new string('n', 33), tune.GetInfo().InfoString(0));
			Assert.AreEqual("Author", tune.GetInfo().InfoString(1));
			Assert.AreEqual("Released", tune.GetInfo().InfoString(2));
		}



		/********************************************************************/
		/// <summary>
		/// The released string needs no terminator if it fills the area
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataReleasedFillsArea()
		{
			Buffer data = MakeV5(0, 0, 0);
			StdString name = new StdString(30, (uint8_t)'n');
			StdString author = new StdString(30, (uint8_t)'a');
			// 96 - 31 - 31 = 34
			StdString released = new StdString(34, (uint8_t)'r');
			SetMetadata(data, name, author, released);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.AreEqual(EncoderCollection.Amiga.GetString(released.c_str().AsSpan()), tune.GetInfo().InfoString(2));
		}



		/********************************************************************/
		/// <summary>
		/// Three fields of 32 bytes without terminator for the name fall
		/// back to the fixed layout, the example of the specification
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataFallback()
		{
			Buffer data = MakeV5(0, 0, 0);
			CMemory.memset<uint8_t>(data.data() + METADATA, 0, METADATALEN);
			CMemory.memcpy(data.data() + METADATA, "TitleThatIsExactly32OfCharacters".ToPointer(), 32);
			CMemory.memcpy(data.data() + METADATA + 32, "Author".ToPointer(), 6);
			CMemory.memcpy(data.data() + METADATA + 64, "Released".ToPointer(), 8);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual("TitleThatIsExactly32OfCharacters", tune.GetInfo().InfoString(0));
			Assert.AreEqual("Author", tune.GetInfo().InfoString(1));
			Assert.AreEqual("Released", tune.GetInfo().InfoString(2));
		}



		/********************************************************************/
		/// <summary>
		/// An empty field makes the variable length layout invalid, the file
		/// loads with the fixed layout and is never rejected
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataFallbackEmptyField()
		{
			Buffer data = MakeV5(0, 0, 0);
			CMemory.memset<uint8_t>(data.data() + METADATA, 0, METADATALEN);
			CMemory.memcpy(data.data() + METADATA, "Name".ToPointer(), 4);
			CMemory.memcpy(data.data() + METADATA + 64, "Released".ToPointer(), 8);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual("Name", tune.GetInfo().InfoString(0));
			Assert.AreEqual(string.Empty, tune.GetInfo().InfoString(1));
			Assert.AreEqual("Released", tune.GetInfo().InfoString(2));
		}



		/********************************************************************/
		/// <summary>
		/// An unterminated author makes the variable length layout invalid
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataFallbackUnterminatedAuthor()
		{
			Buffer data = MakeV5(0, 0, 0);
			CMemory.memset<uint8_t>(data.data() + METADATA, 0, METADATALEN);
			CMemory.memcpy(data.data() + METADATA, "Name".ToPointer(), 4);
			CMemory.memset(data.data() + METADATA + 5, (uint8_t)'a', METADATALEN - 5);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual("Name", tune.GetInfo().InfoString(0));
			Assert.AreEqual(new string('a', 32), tune.GetInfo().InfoString(1));
		}



		/********************************************************************/
		/// <summary>
		/// An all zero area gives empty strings
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestMetadataAllZero()
		{
			Buffer data = MakeV5(0, 0, 0);
			CMemory.memset<uint8_t>(data.data() + METADATA, 0, METADATALEN);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(3U, tune.GetInfo().NumberOfInfoStrings());
			Assert.AreEqual(string.Empty, tune.GetInfo().InfoString(0));
		}



		/********************************************************************/
		/// <summary>
		/// Single step configurations
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressConfigSingleStep()
		{
			Assert.AreEqual("d400 d420 d440 d460", AddrOf(0, 0, 4, 0));
			Assert.AreEqual("d400 d440 d480 d4c0", AddrOf(0, 1, 4, 0));
			Assert.AreEqual("d400 d480 d500 d580", AddrOf(0, 2, 4, 0));
			Assert.AreEqual("d400 d500 d600 d700 de00 df00", AddrOf(0, 3, 6, 0));
		}



		/********************************************************************/
		/// <summary>
		/// Alternating step configurations
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressConfigAlternating()
		{
			Assert.AreEqual("d400 d420 d480 d4a0 d500", AddrOf(0, 4, 5, 0));
			Assert.AreEqual("d400 d420 d500 d520 d600", AddrOf(0, 5, 5, 0));
			Assert.AreEqual("d400 d500 de00 df00", AddrOf(0, 6, 4, 0));
		}



		/********************************************************************/
		/// <summary>
		/// Maximum SID counts of the configurations, one more is rejected
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressMaxCounts()
		{
			c_uint[] maxCount = [ 15, 15, 12, 6, 15, 12, 4 ];

			for (c_uint config = 0; config < 7; config++)
			{
				Assert.AreEqual("ok", Status(MakeV5(0, Multi(config, maxCount[config]), 0)));

				if (maxCount[config] < 15)
					Assert.AreEqual(Err_TooMany, Status(MakeV5(0, Multi(config, maxCount[config] + 1), 0)));
			}
		}



		/********************************************************************/
		/// <summary>
		/// The last of 15 SIDs in configuration 0 is at $D5C0
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressFifteenSids()
		{
			Buffer data = MakeV5(0, Multi(0, 15), 0);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(15, tune.GetInfo().SidChips());
			Assert.AreEqual(0xd5c0, tune.GetInfo().SidChipBase(14));
			Assert.AreEqual(0, tune.GetInfo().SidChipBase(15));
		}



		/********************************************************************/
		/// <summary>
		/// A valid start byte replaces the address of SID #2
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressStartOverride()
		{
			// Examples of the specification
			Assert.AreEqual("d400 d600 d620 d640", AddrOf(0, 0, 4, 0x60));
			Assert.AreEqual("d400 de00 df00", AddrOf(0, 3, 3, 0xe0));
			Assert.AreEqual(Err_TooMany, Status(MakeV5(0, Multi(3, 4), 0xe0)));

			// Lowest and highest valid values
			Assert.AreEqual("d400 d420", AddrOf(0, 0, 2, 0x42));
			Assert.AreEqual("d400 dfe0", AddrOf(0, 0, 2, 0xfe));
		}



		/********************************************************************/
		/// <summary>
		/// With a start byte the first step of an alternating configuration
		/// goes from SID #2 to SID #3
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressStartOverrideAlternating()
		{
			Assert.AreEqual("d400 d600 d620 d680 d6a0", AddrOf(0, 4, 5, 0x60));
			Assert.AreEqual("d400 d600 d620 d700 d720", AddrOf(0, 5, 5, 0x60));
			Assert.AreEqual("d400 d500 d600 df00", AddrOf(0, 6, 4, 0x50));
		}



		/********************************************************************/
		/// <summary>
		/// A start byte outside the valid ranges or odd is the standard
		/// start
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressInvalidStartByte()
		{
			c_uint[] invalid = [ 0x01, 0x40, 0x41, 0x43, 0x80, 0xa0, 0xdf, 0xe1, 0xff ];

			for (size_t i = 0; i < (size_t)invalid.Length; i++)
			{
				Buffer data = MakeV5(0, Multi(0, 3), invalid[i]);

				SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
				Assert.AreEqual("d400 d420 d440", Addresses(tune.GetInfo()));
			}
		}



		/********************************************************************/
		/// <summary>
		/// A step past $D7E0 resumes at $DE00 keeping the overshoot
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressWrap()
		{
			// $D700 + $0100 = $D800
			Assert.AreEqual("d400 d500 d600 d700 de00", AddrOf(0, 3, 5, 0));

			// $D7E0 + $0080 = $D860
			Assert.AreEqual("d400 d7e0 de60", AddrOf(0, 2, 3, 0x7e));

			// $D7E0 + $0040 = $D820
			Assert.AreEqual("d400 d7e0 de20 de60", AddrOf(0, 1, 4, 0x7e));

			// $D7E0 + $0020 = $D800
			Assert.AreEqual("d400 d7e0 de00 de20", AddrOf(0, 0, 4, 0x7e));
		}



		/********************************************************************/
		/// <summary>
		/// No addresses are generated past $DFE0
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressPastEnd()
		{
			Assert.AreEqual("d400 dfe0", AddrOf(0, 0, 2, 0xfe));
			Assert.AreEqual(Err_TooMany, Status(MakeV5(0, Multi(0, 3), 0xfe)));
			Assert.AreEqual(Err_TooMany, Status(MakeV5(0, Multi(3, 3), 0xfe)));
		}



		/********************************************************************/
		/// <summary>
		/// A count of 0 or 1 is a single SID whatever the configuration
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressSingleSid()
		{
			for (c_uint count = 0; count < 2; count++)
			{
				Buffer data = MakeV5(0, Multi(3, count), 0x60);

				SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
				Assert.IsTrue(tune.GetStatus());
				Assert.AreEqual(1, tune.GetInfo().SidChips());
				Assert.AreEqual("d400", Addresses(tune.GetInfo()));
			}
		}



		/********************************************************************/
		/// <summary>
		/// Configurations 7 to 15 must not be used with more than one SID
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestAddressReservedConfig()
		{
			for (c_uint config = 7; config < 16; config++)
			{
				Assert.AreEqual(Err_Reserved, Status(MakeV5(0, Multi(config, 2), 0)));
				Assert.AreEqual(Err_Reserved, Status(MakeV5(0, Multi(config, 15), 0)));
				Assert.AreEqual("ok", Status(MakeV5(0, Multi(config, 0), 0)));
				Assert.AreEqual("ok", Status(MakeV5(0, Multi(config, 1), 0)));
			}
		}



		/********************************************************************/
		/// <summary>
		/// All SIDs use the model of bits 4-5, the version 3 and 4 bits 6-9
		/// are ignored
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSidModels()
		{
			SidTuneInfo.model_t[] models = [ SidTuneInfo.model_t.SIDMODEL_UNKNOWN, SidTuneInfo.model_t.SIDMODEL_6581, SidTuneInfo.model_t.SIDMODEL_8580, SidTuneInfo.model_t.SIDMODEL_ANY ];

			for (c_uint i = 0; i < 4; i++)
			{
				for (c_uint others = 0; others < 16; others++)
				{
					Buffer data = MakeV5((i << 4) | (others << 6), Multi(0, 5), 0);
					SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());

					for (c_uint chip = 0; chip < 5; chip++)
						Assert.AreEqual(models[i], tune.GetInfo().SidModel(chip));
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Flags other than the model do not change the SID count and
		/// addresses, the reserved bits 12-15 are ignored
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestReservedFlagsIgnored()
		{
			Buffer data = MakeV5(0xf000, Multi(0, 3), 0);
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual("d400 d420 d440", Addresses(tune.GetInfo()));
			Assert.IsFalse(tune.GetInfo().FmOpl());
			Assert.AreEqual(4U, tune.GetInfo().C64DataLen());
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestPanningFields()
		{
			for (c_uint layout = 0; layout < 4; layout++)
			{
				for (c_uint mode = 0; mode < 4; mode++)
				{
					Buffer data = MakeV5(Pan(layout, mode), Multi(0, 3), 0);
					SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
					Assert.IsTrue(tune.GetInfo().HasPanning());
					Assert.AreEqual(layout, (c_uint)tune.GetInfo().PanLayout());
					Assert.AreEqual(mode, (c_uint)tune.GetInfo().PanMode());
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Rows of the tables of the specification
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestPanningTables()
		{
			// Layout 0 standard, 1 L/C/R, 2 center first, 3 fully centered
			// Mode 0 direct, 1 reverse, 2 group, 3 spread
			Assert.AreEqual("C", PanOf(0, 0, 1));
			Assert.AreEqual("LRL", PanOf(0, 0, 3));
			Assert.AreEqual("LCRL", PanOf(1, 0, 4));
			Assert.AreEqual("CCLRLR", PanOf(2, 0, 6));
			Assert.AreEqual("CCCLRLR", PanOf(2, 0, 7));
			Assert.AreEqual("CCCCC", PanOf(3, 0, 5));

			Assert.AreEqual("RLR", PanOf(0, 1, 3));
			Assert.AreEqual("RCLRC", PanOf(1, 1, 5));
			Assert.AreEqual("RLC", PanOf(2, 1, 3));
			Assert.AreEqual("RLRLCC", PanOf(2, 1, 6));
			Assert.AreEqual("RLRLRLRLRLCCCCC", PanOf(2, 1, 15));
			Assert.AreEqual("CCCC", PanOf(3, 1, 4));

			Assert.AreEqual("LR", PanOf(0, 2, 2));
			Assert.AreEqual("LLRRL", PanOf(0, 2, 5));
			Assert.AreEqual("LCR", PanOf(1, 2, 3));
			Assert.AreEqual("LLCCRRLCCR", PanOf(1, 2, 10));
			Assert.AreEqual("LLCCRRLLLCCCRRR", PanOf(1, 2, 15));
			Assert.AreEqual("CLR", PanOf(2, 2, 3));
			Assert.AreEqual("CCLLRR", PanOf(2, 2, 6));
			Assert.AreEqual("CCCLLLRRR", PanOf(2, 2, 9));
			Assert.AreEqual("CCCCLLRRLLRR", PanOf(2, 2, 12));
			Assert.AreEqual("CCCCCLLLRRRLLRR", PanOf(2, 2, 15));
			Assert.AreEqual("CCC", PanOf(3, 2, 3));

			Assert.AreEqual("LR", PanOf(0, 3, 2));
			Assert.AreEqual("LLLRR", PanOf(0, 3, 5));
			Assert.AreEqual("CC", PanOf(1, 3, 2));
			Assert.AreEqual("LLCCRR", PanOf(1, 3, 6));
			Assert.AreEqual("LLLLLCCCCCRRRRR", PanOf(1, 3, 15));
			Assert.AreEqual("CCCCLLLLRRRR", PanOf(2, 3, 12));
			Assert.AreEqual("CCCCCCCC", PanOf(3, 3, 8));
		}



		/********************************************************************/
		/// <summary>
		/// The position of a SID that does not exist is center
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestPanningOutOfRange()
		{
			Buffer data = MakeV5(Pan(0, 0), Multi(0, 2), 0);
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.AreEqual(SidTuneInfo.pan_t.PAN_CENTER, tune.GetInfo().SidPanning(2));
			Assert.AreEqual(SidTuneInfo.pan_t.PAN_CENTER, tune.GetInfo().SidPanning(100));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestFmOpl()
		{
			Buffer data = MakeV5(FLAG_FMOPL, Multi(0, 2), 0);
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.IsTrue(tune.GetInfo().FmOpl());

			// SID chips below $DF00 are fine
			Assert.AreEqual("ok", Status(MakeV5(FLAG_FMOPL, Multi(3, 5), 0)));
			Assert.AreEqual("ok", Status(MakeV5(FLAG_FMOPL, Multi(0, 2), 0xe0)));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestFmOplOverlap()
		{
			Assert.AreEqual(Err_FmOpl, Status(MakeV5(FLAG_FMOPL, Multi(3, 6), 0)));
			Assert.AreEqual(Err_FmOpl, Status(MakeV5(FLAG_FMOPL, Multi(6, 4), 0)));
			Assert.AreEqual(Err_FmOpl, Status(MakeV5(FLAG_FMOPL, Multi(0, 2), 0xfe)));
			Assert.AreEqual(Err_FmOpl, Status(MakeV5(FLAG_FMOPL, Multi(0, 2), 0xf0)));

			// Without the flag the same files load
			Assert.AreEqual("ok", Status(MakeV5(0, Multi(3, 6), 0)));
		}



		/********************************************************************/
		/// <summary>
		/// The table is stripped from the C64 data and decoded
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengths()
		{
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 3);

			uint8_t[][] table =
			[
				[ 0x02, 0x34, 0x05, 0x00 ],		// 2:34.500
				[ 0x99, 0x59, 0x09, 0x99 ],		// 99:59:999
				[ 0x00, 0x00, 0x00, 0x00 ]		// Unknown
			];

			AppendLengths(data, table, 3);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());

			SidTuneInfo info = tune.GetInfo();
			Assert.AreEqual(4U, info.C64DataLen());
			Assert.AreEqual((uint_least32_t)data.size(), info.DataFileLen());
			Assert.AreEqual(3U, info.Songs());
			Assert.AreEqual(154500U, info.SongLength(1));
			Assert.AreEqual(5999999U, info.SongLength(2));
			Assert.AreEqual(0U, info.SongLength(3));
			Assert.AreEqual(0U, info.SongLength(0));
			Assert.AreEqual(0U, info.SongLength(4));
			Assert.IsTrue(tune.GetStatus());
		}



		/********************************************************************/
		/// <summary>
		/// The example of the specification
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsExample()
		{
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 6);

			uint8_t[][] table =
			[
				[ 0x02, 0x44, 0x05, 0x54 ], [ 0x01, 0x16, 0x08, 0x10 ],
				[ 0x01, 0x04, 0x01, 0x58 ], [ 0x02, 0x59, 0x04, 0x22 ],
				[ 0x01, 0x43, 0x04, 0x23 ], [ 0x02, 0x09, 0x06, 0x17 ]
			];

			AppendLengths(data, table, 6);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());

			Assert.AreEqual(164554U, tune.GetInfo().SongLength(1));
			Assert.AreEqual(76810U, tune.GetInfo().SongLength(2));
			Assert.AreEqual(64158U, tune.GetInfo().SongLength(3));
			Assert.AreEqual(179422U, tune.GetInfo().SongLength(4));
			Assert.AreEqual(103423U, tune.GetInfo().SongLength(5));
			Assert.AreEqual(129617U, tune.GetInfo().SongLength(6));
			Assert.AreEqual(4U, tune.GetInfo().C64DataLen());
		}



		/********************************************************************/
		/// <summary>
		/// An invalid entry is unknown, the file still loads
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsBadBcd()
		{
			uint8_t[][] bad =
			[
				[ 0x0a, 0x00, 0x00, 0x00 ],		// Minutes digit
				[ 0xa0, 0x00, 0x00, 0x00 ],
				[ 0x00, 0x0a, 0x00, 0x00 ],		// Seconds digit
				[ 0x00, 0x60, 0x00, 0x00 ],		// Seconds above 59
				[ 0x00, 0x99, 0x00, 0x00 ],
				[ 0x01, 0x00, 0x10, 0x00 ],		// Milliseconds most significant digit
				[ 0x01, 0x00, 0x0a, 0x00 ],		// Milliseconds digits
				[ 0x01, 0x00, 0x00, 0x0a ],
				[ 0x01, 0x00, 0x00, 0xa0 ]
			];

			for (size_t i = 0; i < (size_t)bad.Length; i++)
			{
				Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 1);
				AppendLengths(data, new CPointer<uint8_t[]>(bad, (int)i), 1);

				SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
				Assert.IsTrue(tune.GetStatus());

				Assert.AreEqual(0U, tune.GetInfo().SongLength(1));
				Assert.AreEqual(4U, tune.GetInfo().C64DataLen());
			}
		}



		/********************************************************************/
		/// <summary>
		/// 59 seconds and 999 milliseconds are valid
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsLimits()
		{
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 1);

			uint8_t[][] table =
			[
				[ 0x00, 0x59, 0x09, 0x99 ]
			];

			AppendLengths(data, table, 1);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.AreEqual(59999U, tune.GetInfo().SongLength(1));
		}



		/********************************************************************/
		/// <summary>
		/// A table that does not fit is invalid
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsTruncated()
		{
			// No table at all
			Assert.AreEqual(Err_Truncated, Status(MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 2)));

			// Two entries for four songs
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 4);

			uint8_t[][] table =
			[
				[ 0x00, 0x30, 0x00, 0x00 ],
				[ 0x00, 0x30, 0x00, 0x00 ]
			];

			AppendLengths(data, table, 2);

			Assert.AreEqual(Err_Truncated, Status(data));
		}



		/********************************************************************/
		/// <summary>
		/// The table is never part of the C64 data: a file that is a header
		/// plus a table only has no C64 data
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsNoData()
		{
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 1);
			data.resize(HEADERSIZE);

			uint8_t[][] table =
			[
				[ 0x00, 0x30, 0x00, 0x00 ]
			];

			AppendLengths(data, table, 1);

			Assert.AreEqual("No data to load", Status(data));
		}



		/********************************************************************/
		/// <summary>
		/// Without the flag the bytes after the data are C64 data
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsFlagClear()
		{
			Buffer data = MakeHeader(5, 0, 0, 0, 1);

			uint8_t[][] table =
			[
				[ 0x00, 0x30, 0x00, 0x00 ]
			];

			AppendLengths(data, table, 1);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.AreEqual(8U, tune.GetInfo().C64DataLen());
			Assert.AreEqual(0U, tune.GetInfo().SongLength(1));
		}



		/********************************************************************/
		/// <summary>
		/// The table of 256 songs fits in a buffer
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestSongLengthsMaxSongs()
		{
			Buffer data = MakeHeader(5, FLAG_SONGLENGTHS, 0, 0, 256);

			for (c_int i = 0; i < 256; i++)
			{
				uint8_t[][] entry =
				[
					[ 0x00, 0x01, 0x00, 0x00 ]
				];

				AppendLengths(data, entry, 1);
			}

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(256U, tune.GetInfo().Songs());
			Assert.AreEqual(1000U, tune.GetInfo().SongLength(256));
			Assert.AreEqual(4U, tune.GetInfo().C64DataLen());
		}



		/********************************************************************/
		/// <summary>
		/// Version 4 ignores the bits and fields that only exist in version
		/// 5
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestV4IgnoresV5Fields()
		{
			// Bits 6-9 are the models of SID #2 and #3, the song length
			// and FM OPL bits are not defined
			Buffer data = MakeHeader(4, FLAG_SONGLENGTHS | FLAG_FMOPL | (1 << 4) | (2 << 6) | (1 << 8), 0x42, 0x50);

			uint8_t[][] table =
			[
				[ 0x00, 0x30, 0x00, 0x00 ]
			];

			AppendLengths(data, table, 1);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());

			SidTuneInfo info = tune.GetInfo();
			Assert.AreEqual(3, info.SidChips());
			Assert.AreEqual("d400 d420 d500", Addresses(info));
			Assert.AreEqual(SidTuneInfo.model_t.SIDMODEL_6581, info.SidModel(0));
			Assert.AreEqual(SidTuneInfo.model_t.SIDMODEL_8580, info.SidModel(1));
			Assert.AreEqual(SidTuneInfo.model_t.SIDMODEL_6581, info.SidModel(2));
			Assert.AreEqual(8U, info.C64DataLen());
			Assert.AreEqual(0U, info.SongLength(1));
			Assert.IsFalse(info.HasPanning());
			Assert.IsFalse(info.FmOpl());
			Assert.AreEqual(SidTuneInfo.panlayout_t.PANLAYOUT_STANDARD, info.PanLayout());
			Assert.AreEqual(SidTuneInfo.panmode_t.PANMODE_DIRECT, info.PanMode());
			Assert.AreEqual(SidTuneInfo.pan_t.PAN_CENTER, info.SidPanning(0));
		}



		/********************************************************************/
		/// <summary>
		/// Version 4 keeps the fixed size string fields and does not parse
		/// the variable length layout
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestV4FixedStrings()
		{
			Buffer data = MakeHeader(4, 0, 0, 0);
			SetMetadata(data, new StdString(40, (uint8_t)'n'), "Author", "Released");

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(new string('n', 32), tune.GetInfo().InfoString(0));
			Assert.AreEqual(new string('n', 8), tune.GetInfo().InfoString(1));
		}



		/********************************************************************/
		/// <summary>
		/// The multi SID bytes of version 4 are addresses, not a
		/// configuration
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestV4MultiSidBytes()
		{
			// 0x23 would be the reserved configuration 2 with 3 SIDs in version 5
			// and an invalid address in version 4
			Buffer data = MakeHeader(4, 0, 0x23, 0x00);

			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());
			Assert.IsTrue(tune.GetStatus());
			Assert.AreEqual(1, tune.GetInfo().SidChips());

			// Configuration 7 has no meaning in version 3
			Assert.AreEqual("ok", Status(MakeHeader(3, 0, 0x72, 0x00)));
		}



		/********************************************************************/
		/// <summary>
		/// A version 4 file longer than the limit for a buffer is still
		/// rejected
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void TestV4LongBuffer()
		{
			Buffer data = MakeHeader(4, 0, 0, 0);
			data.resize(65536 + 2 + 0x7c + 1, 0x60);

			Assert.AreEqual("Input data too long", Status(data));
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// A version 5 header with four bytes of C64 data.
		/// The metadata area holds the fixed size fields "N", "A" and "R"
		/// </summary>
		/********************************************************************/
		private Buffer MakeHeader(c_uint version, c_uint flags, c_uint multiSidConfig, c_uint sidAddressStart, c_uint songs = 1)
		{
			uint8_t[] _header =
			[
				(uint8_t)'P', (uint8_t)'S', (uint8_t)'I', (uint8_t)'D',
				0x00, (uint8_t)version,
				0x00, 0x7c,					// dataOffset
				0x10, 0x00,					// loadAddress
				0x10, 0x00,					// initAddress
				0x10, 0x03,					// playAddress
				(uint8_t)(songs >> 8), (uint8_t)(songs),
				0x00, 0x01,					// startSong
				0x00, 0x00, 0x00, 0x00		// speed
			];
			CPointer<uint8_t> header = new CPointer<uint8_t>(_header);

			Buffer data = new Buffer(header, header + 22);
			data.resize(HEADERSIZE, 0);

			data[METADATA] = (uint8_t)'N';
			data[METADATA + 32] = (uint8_t)'A';
			data[METADATA + 64] = (uint8_t)'R';
			data[FLAGS_HI] = (uint8_t)(flags >> 8);
			data[FLAGS_LO] = (uint8_t)flags;
			data[MULTISIDCONFIG] = (uint8_t)multiSidConfig;
			data[SIDADDRESSSTART] = (uint8_t)sidAddressStart;

			// C64 data
			data.push_back(0xea);
			data.push_back(0xea);
			data.push_back(0xea);
			data.push_back(0x60);

			return data;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private Buffer MakeV5(c_uint flags, c_uint multiSidConfig, c_uint sidAddressStart)
		{
			return MakeHeader(5, flags, multiSidConfig, sidAddressStart);
		}



		/********************************************************************/
		/// <summary>
		/// Put the three strings in the metadata area.
		/// The area is cleared first, each string is followed by padding
		/// bytes
		/// </summary>
		/********************************************************************/
		private void SetMetadata(Buffer data, StdString name, StdString author, StdString released, size_t padding = 0)
		{
			CMemory.memset<uint8_t>(data.data() + METADATA, 0, METADATALEN);
			size_t pos = 0;

			StdString[] strings = [ name, author, released ];

			for (c_int i = 0; i < 3; i++)
			{
				CMemory.memcpy(data.data() + METADATA + pos, strings[i].data(), strings[i].size());
				pos += strings[i].size() + 1 + padding;
			}
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void AppendLengths(Buffer data, CPointer<uint8_t[]> entries, size_t count)
		{
			for (size_t i = 0; i < count; i++)
				data.insert(data.end(), entries[i], new CPointer<uint8_t>(entries[i]) + 4);
		}



		/********************************************************************/
		/// <summary>
		/// Panning as a string of L, C and R
		/// </summary>
		/********************************************************************/
		private string Panning(SidTuneInfo info)
		{
			string result = string.Empty;

			for (c_int i = 0; i < info.SidChips(); i++)
			{
				switch (info.SidPanning((c_uint)i))
				{
					case SidTuneInfo.pan_t.PAN_LEFT:
					{
						result += 'L';
						break;
					}

					case SidTuneInfo.pan_t.PAN_RIGHT:
					{
						result += 'R';
						break;
					}

					default:
					{
						result += 'C';
						break;
					}
				}
			}

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// SID addresses as a space separated list of hexadecimal values
		/// </summary>
		/********************************************************************/
		private string Addresses(SidTuneInfo info)
		{
			string result = string.Empty;
			CPointer<char> buf = new CPointer<char>(16);

			for (c_int i = 0; i < info.SidChips(); i++)
			{
				CString.snprintf(buf, buf.Size(), i != 0 ? " %04x" : "%04x", info.SidChipBase((c_uint)i));
				result += buf;
			}

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Addresses of a file with count SIDs
		/// </summary>
		/********************************************************************/
		private string AddrOf(c_uint flags, c_uint config, c_uint count, c_uint start)
		{
			Buffer data = MakeV5(flags, (config << 4) | count, start);
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());

			return Addresses(tune.GetInfo());
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private string Status(Buffer data)
		{
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());

			return tune.GetStatus() ? "ok" : tune.StatusString();
		}



		/********************************************************************/
		/// <summary>
		/// multiSidConfig from count and configuration
		/// </summary>
		/********************************************************************/
		private c_uint Multi(c_uint config, c_uint count)
		{
			return (config << 4) | count;
		}



		/********************************************************************/
		/// <summary>
		/// Flags from panning layout and mode
		/// </summary>
		/********************************************************************/
		private c_uint Pan(c_uint layout, c_uint mode)
		{
			return (layout << 6) | (mode << 8);
		}



		/********************************************************************/
		/// <summary>
		/// Panning of a file with n SIDs
		/// </summary>
		/********************************************************************/
		private string PanOf(c_uint layout, c_uint mode, c_uint n)
		{
			Buffer data = MakeV5(Pan(layout, mode), Multi(0, n), 0);
			SidTune tune = new SidTune(data.data(), (uint_least32_t)data.size());

			return Panning(tune.GetInfo());
		}
		#endregion
	}
}
