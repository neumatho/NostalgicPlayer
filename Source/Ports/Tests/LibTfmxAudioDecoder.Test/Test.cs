/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Polycode.NostalgicPlayer.Kit.C;
using Polycode.NostalgicPlayer.Ports.LibTfmxAudioDecoder;

namespace Polycode.NostalgicPlayer.Ports.Tests.LibTfmxAudioDecoder.Test
{
	/// <summary>
	/// 
	/// </summary>
	[TestClass]
	public class Test : TestBase
	{
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_ByteRead()
		{
			CPointer<byte> buf = new CPointer<byte>(0x100);
			CMemory.memset<byte>(buf, 0xff, (size_t)buf.Length);

			SmartPtr<ubyte> sBuf = new SmartPtr<ubyte>();
			sBuf.SetBuffer(buf.Cast<ubyte>(), (c_ulong)buf.Length);

			Assert.AreEqual(0xff, sBuf[0x80]);
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_ByteSwap()
		{
			udword a = 0x12345678;

			Assert.AreEqual<udword>(0x78563412, MyEndian.ByteSwap(a));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_SmartPtr1()
		{
			CPointer<byte> buf = new CPointer<byte>(0x1000);
			buf[0x7e5] = 0x12;
			buf[0x7e6] = 0x34;
			buf[0x7e7] = 0x56;
			buf[0x7e8] = 0x78;

			SmartPtr<ubyte> sBuf = new SmartPtr<ubyte>(buf, (c_ulong)buf.Length);

			Assert.AreEqual<udword>(0x12345678, MyEndian.ReadBEUdword(sBuf, 0x7e5));
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		[TestMethod]
		public void Test_SmartPtr2()
		{
			CPointer<byte> buf = new CPointer<byte>(0x1000);
			CMemory.memset<byte>(buf, 0xff, (size_t)buf.Length);

			SmartPtr<ubyte> sBuf = new SmartPtr<ubyte>(buf, (c_ulong)buf.Length);

			Assert.IsTrue((sBuf[(c_ulong)(buf.Length + 0x234)] == 0) && (sBuf[(c_ulong)(buf.Length + 0x11345)] == 0));
		}
	}
}
