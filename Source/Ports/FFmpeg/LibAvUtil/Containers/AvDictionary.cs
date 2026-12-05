/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.C;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers
{
	/// <summary>
	/// 
	/// </summary>
	public class AvDictionary
	{
		/// <summary>
		/// 
		/// </summary>
		public c_int Count;

		/// <summary>
		/// 
		/// </summary>
		public CPointer<AvDictionaryEntry> Elems;

		/// <summary>
		///
		/// </summary>
		public c_int Duplicate_Keys;
	}
}
