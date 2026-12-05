/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Interfaces;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec
{
	/// <summary>
	/// 
	/// </summary>
	public static class LcevcDec
	{
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public static c_int FF_Lcevc_Process(IClass logCtx, AvFrame frame)
		{
			FrameDecodeData fdd = (FrameDecodeData)frame.Private_Refs;
			FFLcevcFrame frame_Ctx = (FFLcevcFrame)fdd.Post_Process_Opaque;
			FFLcevcContext lcevc = frame_Ctx.Lcevc;

			if (lcevc.Initialized == 0)
			{
				c_int ret = Lcevc_Init(lcevc, logCtx);

				if (ret < 0)
					return ret;
			}

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public static c_int FF_Lcevc_Alloc(out FFLcevcContext pLcevc, ref AvDictionary options, c_int logLevel)
		{
			FFLcevcContext lcevc = null;

			pLcevc = lcevc;

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public static c_int FF_Lcevc_Parse_Frame(FFLcevcContext lcevc, AvFrame frame, out AvPixelFormat format, out AvPixelFormat base_Format, out c_int width, out c_int height)
		{
			// liblcevc is not available, so nothing is enhanced
			format = AvPixelFormat.None;
			base_Format = AvPixelFormat.None;
			width = 0;
			height = 0;

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// Port specific. The original returns the frame context to its pool
		/// </summary>
		/********************************************************************/
		public static void FF_Lcevc_Unref(IOpaque opaque)
		{
			FFLcevcFrame lcevc = (FFLcevcFrame)opaque;

			RefStruct.Av_RefStruct_Unref(ref lcevc.Lcevc);
			Frame.Av_Frame_Free(ref lcevc.Frame);
			Mem.Av_Free(opaque);
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static c_int Lcevc_Init(FFLcevcContext lcevc, IClass logCtx)
		{
			lcevc.Initialized = 1;

			return 0;
		}
		#endregion
	}
}
