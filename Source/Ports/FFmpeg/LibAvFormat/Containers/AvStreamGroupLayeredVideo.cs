/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Interfaces;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvFormat.Containers
{
	/// <summary>
	/// AVStreamGroupLayeredVideo is meant to define the relation between a base
	/// layer video stream and a separate enhancement layer stream that together
	/// form a single layered video presentation (for example a video stream and a
	/// data stream containing LCEVC enhancement layer NALUs, Dolby Vision
	/// Profile 7 dual-layer encoding, an Alpha plane being a separate stream, or
	/// a base rendition accompanied by an ISO 21496-1 gain map).
	///
	/// The enhancement layer stream is identified by el_index
	/// </summary>
	public class AvStreamGroupLayeredVideo : AvClass, IGroupType
	{
		/// <summary>
		/// 
		/// </summary>
		public AvClass Av_Class => this;

		/// <summary>
		/// Index of the enhancement layer stream in AVStreamGroup
		/// </summary>
		public c_uint El_Index;

		/// <summary>
		/// Width of the final stream for presentation
		/// </summary>
		public c_int Width;

		/// <summary>
		/// Height of the final image for presentation
		/// </summary>
		public c_int Height;
	}
}
