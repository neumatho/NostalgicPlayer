/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
namespace Polycode.NostalgicPlayer.Kit.Containers.Types
{
	/// <summary>
	/// This tells which of the virtual channels you want to use
	/// </summary>
	public enum VirtualChannelType
	{
		/// <summary>
		/// The player use the normal module channels (default)
		/// </summary>
		Module,

		/// <summary>
		/// When using this one, it means your Play() method will only
		/// be called, when a new buffer needs to be set. The player will
		/// have a buffer for each channel, but need to handle sample
		/// looping etc. by itself
		/// </summary>
		Buffer,
	}
}
