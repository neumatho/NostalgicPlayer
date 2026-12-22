/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels.Mixers;

namespace Polycode.NostalgicPlayer.Library.Sound
{
	/// <summary>
	/// Creates different sound implementations
	/// </summary>
	internal class SoundFactory : ISoundFactory
	{
		private readonly IApplicationContext applicationContext;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SoundFactory(IApplicationContext applicationContext)
		{
			this.applicationContext = applicationContext;
		}



		/********************************************************************/
		/// <summary>
		/// Get a new instance of the mixer
		/// </summary>
		/********************************************************************/
		public IMixer GetMixer(VirtualChannelType channelType)
		{
			switch (channelType)
			{
				case VirtualChannelType.Module:
					return applicationContext.Container.GetInstance<ModuleMixer>();

				case VirtualChannelType.Buffer:
					return applicationContext.Container.GetInstance<BufferMixer>();

				case VirtualChannelType.MixedBuffer:
					return applicationContext.Container.GetInstance<MixedBufferMixer>();

				case VirtualChannelType.Paula:
					return applicationContext.Container.GetInstance<PaulaMixer>();

				default:
					throw new NotImplementedException($"Channel type {channelType} not implemented");
			}
		}



		/********************************************************************/
		/// <summary>
		/// Get a new instance of the resampler
		/// </summary>
		/********************************************************************/
		public Resampler.Resampler GetResampler()
		{
			return applicationContext.Container.GetInstance<Resampler.Resampler>();
		}
	}
}
