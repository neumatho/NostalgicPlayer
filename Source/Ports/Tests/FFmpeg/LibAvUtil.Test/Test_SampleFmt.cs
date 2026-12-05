/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;
using Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.FFmpegTest;

namespace Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.LibAvUtil.Test
{
	/// <summary>
	/// 
	/// </summary>
	[TestClass]
	public class Test_SampleFmt : TestBase
	{
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_SampleFmt_()
		{
			RunTest("samplefmt");
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		protected override c_int DoTest()
		{
			CPointer<char> buf = new CPointer<char>(64);

			// av_get_sample_fmt_name and av_get_sample_fmt round-trip
			printf("Testing name/format round-trip\n");

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
			{
				CPointer<char> name = SampleFmt.Av_Get_Sample_Fmt_Name((AvSampleFormat)i);
				AvSampleFormat fmt = SampleFmt.Av_Get_Sample_Fmt(name);
				printf("%2d: name=%-5s roundtrip=%s\n", i, name, fmt == (AvSampleFormat)i ? "OK" : "FAIL");
			}

			// Boundary: NONE and out-of-range
			printf("NONE name: %s\n", SampleFmt.Av_Get_Sample_Fmt_Name(AvSampleFormat.None).IsNull ? "(null)" : "?");
			printf("NB name: %s\n", SampleFmt.Av_Get_Sample_Fmt_Name(AvSampleFormat.Nb).IsNull ? "(null)" : "?");
			printf("unknown: %d\n", (c_int)SampleFmt.Av_Get_Sample_Fmt("nonexistent".ToCharPointer()));

			// av_get_bytes_per_sample
			printf("\nTesting av_get_bytes_per_sample()\n");

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
				printf("%s: %d\n", SampleFmt.Av_Get_Sample_Fmt_Name((AvSampleFormat)i), SampleFmt.Av_Get_Bytes_Per_Sample((AvSampleFormat)i));

			printf("NONE: %d\n", SampleFmt.Av_Get_Bytes_Per_Sample(AvSampleFormat.None));

			// av_sample_fmt_is_planar
			printf("\nTesting av_sample_fmt_is_planar()\n");

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
				printf("%s: %d\n", SampleFmt.Av_Get_Sample_Fmt_Name((AvSampleFormat)i), SampleFmt.Av_Sample_Fmt_Is_Planar((AvSampleFormat)i));

			printf("NONE: %d\n", SampleFmt.Av_Sample_Fmt_Is_Planar(AvSampleFormat.None));

			// av_get_packed_sample_fmt and av_get_planar_sample_fmt
			printf("\nTesting packed/planar conversions\n");

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
			{
				AvSampleFormat packed = SampleFmt.Av_Get_Packed_Sample_Fmt((AvSampleFormat)i);
				AvSampleFormat planar = SampleFmt.Av_Get_Planar_Sample_Fmt((AvSampleFormat)i);

				printf("%s: packed=%-4s planar=%s\n", SampleFmt.Av_Get_Sample_Fmt_Name((AvSampleFormat)i), SampleFmt.Av_Get_Sample_Fmt_Name(packed), SampleFmt.Av_Get_Sample_Fmt_Name(planar));
			}

			// av_get_alt_sample_fmt
			printf("\nTesting av_get_alt_sample_fmt()\n");

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
			{
				AvSampleFormat alt_Packed = SampleFmt.Av_Get_Alt_Sample_Fmt((AvSampleFormat)i, 0);
				AvSampleFormat alt_Planar = SampleFmt.Av_Get_Alt_Sample_Fmt((AvSampleFormat)i, 1);

				printf("%s: alt_packed=%-4s alt_planar=%s\n", SampleFmt.Av_Get_Sample_Fmt_Name((AvSampleFormat)i), SampleFmt.Av_Get_Sample_Fmt_Name(alt_Packed), SampleFmt.Av_Get_Sample_Fmt_Name(alt_Planar));
			}

			// av_get_sample_fmt_string
			printf("\nTesting av_get_sample_fmt_string()\n");

			SampleFmt.Av_Get_Sample_Fmt_String(buf, buf.Length, AvSampleFormat.None);
			printf("header: %s\n", buf);

			for (c_int i = 0; i < (c_int)AvSampleFormat.Nb; i++)
			{
				SampleFmt.Av_Get_Sample_Fmt_String(buf, buf.Length, (AvSampleFormat)i);
				printf("%s\n", buf);
			}

			// av_samples_get_buffer_size
			printf("\nTesting av_samples_get_buffer_size()\n");
			{
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				printf("2ch 1024smp s16: %d\n", SampleFmt.Av_Samples_Get_Buffer_Size(null, 2, 1024, AvSampleFormat.S16, 1));
				printf("2ch 1024smp s16p: %d\n", SampleFmt.Av_Samples_Get_Buffer_Size(null, 2, 1024, AvSampleFormat.S16P, 1));
				printf("6ch 512smp s32: %d\n", SampleFmt.Av_Samples_Get_Buffer_Size(null, 6, 512, AvSampleFormat.S32, 1));

				SampleFmt.Av_Samples_Get_Buffer_Size(lineSize, 2, 1024, AvSampleFormat.S16, 0);
				printf("linesize (2ch 1024smp s16 align=0): %d\n", lineSize[0]);

				printf("0ch error: %d\n", SampleFmt.Av_Samples_Get_Buffer_Size(null, 0, 1024, AvSampleFormat.S16, 1) < 0 ? 1 : 0);
			}

			// av_samples_alloc and av_samples_fill_arrays
			printf("\nTesting av_samples_alloc()\n");
			{
				CPointer<CPointer<uint8_t>> data = new CPointer<CPointer<uint8_t>>(8);
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				c_int ret = SampleFmt.Av_Samples_Alloc(data, lineSize, 2, 1024, AvSampleFormat.S16, 0);
				printf("alloc 2ch s16: ret=%d linesize=%d data[0]=%s\n", ret > 0 ? 1 : 0, lineSize[0], data[0].IsNotNull ? "set" : "null");
				Mem.Av_FreeP(ref data[0]);

				ret = SampleFmt.Av_Samples_Alloc(data, lineSize, 2, 1024, AvSampleFormat.S16P, 0);
				printf("alloc 2ch s16p: ret=%d linesize=%d data[0]=%s data[1]=%s\n", ret > 0 ? 1 : 0, lineSize[0], data[0].IsNotNull ? "set" : "null", data[1].IsNotNull ? "set" : "null");
				Mem.Av_FreeP(ref data[0]);
			}

			// av_samples_alloc_array_and_samples
			printf("\nTesting av_samples_alloc_array_and_samples()\n");
			{
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				c_int ret = SampleFmt.Av_Samples_Alloc_Array_And_Samples(out CPointer<CPointer<uint8_t>> data, lineSize, 2, 1024, AvSampleFormat.S16P, 0);
				printf("alloc_array 2ch s16p: ret=%d linesize=%d data[0]=%s data[1]=%s\n", ret > 0 ? 1 : 0, lineSize[0], data[0].IsNotNull ? "set" : "null", data[1].IsNotNull ? "set" : "null");

				if (data.IsNotNull)
					Mem.Av_FreeP(ref data[0]);

				Mem.Av_FreeP(ref data);
			}

			// av_samples_copy
			printf("\nTesting av_samples_copy()\n");
			{
				CPointer<CPointer<uint8_t>> src = new CPointer<CPointer<uint8_t>>(1);
				CPointer<CPointer<uint8_t>> dst = new CPointer<CPointer<uint8_t>>(1);
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				SampleFmt.Av_Samples_Alloc(src, lineSize, 1, 4, AvSampleFormat.S16, 1);
				SampleFmt.Av_Samples_Alloc(dst, lineSize, 1, 4, AvSampleFormat.S16, 1);

				if (src[0].IsNotNull && dst[0].IsNotNull)
				{
					CMemory.memset<uint8_t>(src[0], 0xab, 8);
					SampleFmt.Av_Samples_Copy(dst, src, 0, 0, 4, 1, AvSampleFormat.S16);
					printf("copy: %s\n", CMemory.memcmp(src[0], dst[0], 8) == 0 ? "OK" : "FAIL");
				}

				Mem.Av_FreeP(ref src[0]);
				Mem.Av_FreeP(ref dst[0]);
			}

			// OOM paths via av_max_alloc
			printf("\nTesting OOM paths\n");
			{
				CPointer<CPointer<uint8_t>> data = new CPointer<CPointer<uint8_t>>(8);
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				Mem.Av_Max_Alloc(1);

				c_int ret = SampleFmt.Av_Samples_Alloc(data, lineSize, 2, 1024, AvSampleFormat.S16, 0);
				printf("alloc OOM: ret=%d data[0]=%s\n", ret == Error.ENOMEM ? 1 : 0, data[0].IsNotNull ? "set" : "null");

				ret = SampleFmt.Av_Samples_Alloc_Array_And_Samples(out CPointer<CPointer<uint8_t>> array_Data, lineSize, 2, 1024, AvSampleFormat.S16P, 0);
				printf("alloc_array OOM: ret=%d data=%s\n", ret == Error.ENOMEM ? 1 : 0, array_Data.IsNotNull ? "set" : "null");

				Mem.Av_Max_Alloc(c_int.MaxValue);
			}

			// av_samples_set_silence
			printf("\nTesting av_samples_set_silence()\n");
			{
				CPointer<CPointer<uint8_t>> data = new CPointer<CPointer<uint8_t>>(1);
				CPointer<c_int> lineSize = new CPointer<c_int>(1);

				SampleFmt.Av_Samples_Alloc(data, lineSize, 1, 4, AvSampleFormat.S16, 1);

				if (data[0].IsNotNull)
				{
					CMemory.memset<uint8_t>(data[0], 0xff, 8);
					SampleFmt.Av_Samples_Set_Silence(data, 0, 4, 1, AvSampleFormat.S16);

					// Silence for s16 is zero
					c_int silent = 1;

					for (c_int i = 0; i < 8; i++)
					{
						if (data[0][i] != 0)
							silent = 0;
					}

					printf("silence s16: %s\n", silent != 0 ? "OK" : "FAIL");
				}

				Mem.Av_FreeP(ref data[0]);

				SampleFmt.Av_Samples_Alloc(data, lineSize, 1, 4, AvSampleFormat.U8, 1);

				if (data[0].IsNotNull)
				{
					CMemory.memset<uint8_t>(data[0], 0xff, 4);
					SampleFmt.Av_Samples_Set_Silence(data, 0, 4, 1, AvSampleFormat.U8);

					// Silence for u8 is 0x80
					c_int silent = 1;

					for (c_int i = 0; i < 4; i++)
					{
						if (data[0][i] != 0x80)
							silent = 0;
					}

					printf("silence u8: %s\n", silent != 0 ? "OK" : "FAIL");
				}

				Mem.Av_FreeP(ref data[0]);
			}

			return 0;
		}
	}
}
