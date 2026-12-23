/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Visuals;

namespace Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players
{
	/// <summary>
	/// You need to implement this interface on your player agent, if you use MixedBuffer channels
	/// </summary>
	public interface IMixedBufferPlayer : IVisualChannels, IModulePlayerAgent
	{
		/// <summary>
		/// Tells your player what frequency the NostalgicPlayer mixer is using.
		/// You can use it if you want, or you can use your own output
		/// frequency, but if you also using BufferDirect, you need to use
		/// this frequency and number of channels
		/// </summary>
		void SetOutputFormat(uint mixerFrequency, int channels);

		/// <summary>
		/// Tells your player about the different mixer settings you need to
		/// take care of
		/// </summary>
		void ChangeMixerConfiguration(PlayerMixerInfo mixerInfo);
	}
}
