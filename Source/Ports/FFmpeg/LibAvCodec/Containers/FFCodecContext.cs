/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers
{
	/// <summary>
	/// 
	/// </summary>
	internal class FFCodecContext : AvCodecContext
	{
		/// <summary>
		/// The public context
		/// </summary>
		public AvCodecContext Pub => this;

		/// <summary>
		/// 
		/// </summary>
		public AvDictionary Lcevc_Params;
	}
}
