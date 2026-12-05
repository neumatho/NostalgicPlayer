/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers;
using Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.FFmpegTest;

namespace Polycode.NostalgicPlayer.Ports.Tests.FFmpeg.LibAvCodec.Test
{
	/// <summary>
	/// 
	/// </summary>
	[TestClass]
	public class Test_Packet_Side_Data_Handle : TestBase
	{
		private const string Handle_Chars = "abcdefghijklmnopqrstuvwxyz0123456789_";

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_Packet_Side_Data_Handle_()
		{
			RunTest("packet-side-data-handle");
		}



		/********************************************************************/
		/// <summary>
		/// Every side data type needs exactly one handle, and no two types
		/// may share one. A handle is typed in options, where '+' and '-'
		/// have a meaning, so it is made of [a-z0-9_] only. The handles are
		/// printed and compared with the reference, since a released handle
		/// must not change
		/// </summary>
		/********************************************************************/
		protected override c_int DoTest()
		{
			CPointer<char>[] handles = new CPointer<char>[(c_int)AvPacketSideDataType.Nb];
			c_int ret = 0;

			foreach (bool _ in Packet_Internal.FF_Packet_Side_Data_Handles((type, handle) =>
			{
				if (handles[(c_int)type].IsNotNull)
				{
					printf("%s: second handle %s\n", type.ToString().ToUpper(), handle);
					ret = 1;
				}

				handles[(c_int)type] = handle.ToCharPointer();

				return true;
			}))
			{
			}

			for (c_int type = 0; type < (c_int)AvPacketSideDataType.Nb; type++)
			{
				printf("%2d: %s\n", type, handles[type].IsNotNull ? handles[type] : "(none)");

				if (handles[type].IsNull)
					ret = 1;
				else if (CString.strspn(handles[type], Handle_Chars.ToCharPointer()) != CString.strlen(handles[type]))
				{
					printf("%2d: character outside of [a-z0-9_]\n", type);
					ret = 1;
				}

				for (c_int other = 0; handles[type].IsNotNull && (other < type); other++)
				{
					if (handles[other].IsNotNull && (CString.strcmp(handles[type], handles[other]) == 0))
					{
						printf("%2d: handle of type %d\n", type, other);
						ret = 1;
					}
				}
			}

			return ret;
		}
	}
}
