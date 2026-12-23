/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.ObjectModel;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Library.Sound.Mixer.Containers;

namespace Polycode.NostalgicPlayer.Library.Sound.Mixer.Channels.Mixers
{
	/// <summary>
	/// This mixer is used for most players
	/// </summary>
	internal class ModuleMixer : ChannelMixerBase
	{
		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ModuleMixer(IVisualizerFactory visualizerFactory) : base(visualizerFactory)
		{
		}

		#region ChannelMixerBase implementation
		/********************************************************************/
		/// <summary>
		/// Create new mixer instance
		/// </summary>
		/********************************************************************/
		protected override Mixer CreateMixer()
		{
			return new ChannelMixer();
		}



		/********************************************************************/
		/// <summary>
		/// Allocate the virtual channels
		/// </summary>
		/********************************************************************/
		protected override VirtualChannelInfo CreateVirtualChannels(int channelCount)
		{
			IModuleChannel[] channels = new IModuleChannel[channelCount];
			for (int i = 0; i < channelCount; i++)
				channels[i] = new ModuleChannel();

			return new VirtualChannelInfo(channels);
		}



		/********************************************************************/
		/// <summary>
		/// Will parse the channel information and fill in the given mixer
		/// channels. Will then return visualizer changed information
		/// </summary>
		/********************************************************************/
		protected override ChannelChanged[] ParseChannel(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
			ChannelChanged[] changedChannels = new ChannelChanged[mixerChannels.Length];

			for (int i = 0; i < mixerChannels.Length; i++)
			{
				ModuleChannel channel = (ModuleChannel)virtualChannelInfo.ModuleChannels[i];
				MixerChannelInfo mixerChannel = mixerChannels[i];

				changedChannels[i] = channel.SetMixerChannel(mixerChannel, Mixer.ClickBuffer);
			}

			return changedChannels;
		}



		/********************************************************************/
		/// <summary>
		/// Set channels as active/non-active
		/// </summary>
		/********************************************************************/
		protected override void SetChannelAsActive(VirtualChannelInfo virtualChannelInfo, MixerChannelInfo[] mixerChannels)
		{
			// Check all the channels to see if they are still active
			for (int i = 0; i < mixerChannels.Length; i++)
				((ModuleChannel)virtualChannelInfo.ModuleChannels[i]).Active(mixerChannels[i].Active);
		}



		/********************************************************************/
		/// <summary>
		/// Mix all the channels together
		/// </summary>
		/********************************************************************/
		protected override void ChannelMixing(Mixer mixer, MixerInfo currentMixerInfo, int mixerFrequency, int stereoSeparation, int[][][] channelMap, MixerChannelInfo[] mixerChannels, VirtualChannelInfo virtualChannelInfo, int offsetInFrames, int todoInFrames, ReadOnlyDictionary<SpeakerFlag, int> playerSpeakerToChannelMap)
		{
			((ChannelMixer)mixer).Mixing(currentMixerInfo, mixerFrequency, stereoSeparation, channelMap, mixerChannels, offsetInFrames, todoInFrames, playerSpeakerToChannelMap);
		}
		#endregion
	}
}
