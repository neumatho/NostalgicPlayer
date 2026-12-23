/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;

namespace Polycode.NostalgicPlayer.Kit.Containers
{
	/// <summary>
	/// Only one of these channel arrays will have channels, depending on what the player need
	/// </summary>
	public class VirtualChannelInfo
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public VirtualChannelInfo(IModuleChannel[] moduleChannels)
		{
			ModuleChannels = moduleChannels;
		}



		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public VirtualChannelInfo(IBufferChannel[] bufferChannels)
		{
			BufferChannels = bufferChannels;
		}



		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public VirtualChannelInfo(IMixedBufferChannel[] mixedBufferChannels)
		{
			MixedBufferChannels = mixedBufferChannels;
		}



		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public VirtualChannelInfo(IPaulaChannel[] paulaChannels)
		{
			PaulaChannels = paulaChannels;
		}



		/********************************************************************/
		/// <summary>
		/// This will be set for most players. It is an array with channels
		/// that can be used for normal module playing
		/// </summary>
		/********************************************************************/
		public IModuleChannel[] ModuleChannels { get; }



		/********************************************************************/
		/// <summary>
		/// This is initialized, when using BufferChannel mode. Use this
		/// to setup the buffers to play
		/// </summary>
		/********************************************************************/
		public IBufferChannel[] BufferChannels { get; }



		/********************************************************************/
		/// <summary>
		/// This is initialized, when using MixedBufferChannel mode. Use this
		/// to setup the buffers to play
		/// </summary>
		/********************************************************************/
		public IMixedBufferChannel[] MixedBufferChannels { get; }



		/********************************************************************/
		/// <summary>
		/// This is initialized, when using PaulaChannel mode
		/// </summary>
		/********************************************************************/
		public IPaulaChannel[] PaulaChannels { get; }
	}
}
