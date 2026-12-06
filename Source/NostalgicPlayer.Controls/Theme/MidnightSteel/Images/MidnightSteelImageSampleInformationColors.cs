/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Images
{
	/// <summary>
	/// Midnight steel theme colors for Sample Information window images
	/// </summary>
	internal class MidnightSteelImageSampleInformationColors : IImageSampleInformationColors
	{
		private static readonly Color sampleLoopColor = Color.FromArgb(90, 200, 160);
		private static readonly Color samplePingPongColor = Color.FromArgb(110, 170, 230);
		private static readonly Color sampleStereoColor = Color.FromArgb(255, 140, 90);
		private static readonly Color sampleMultiOctavesColor = Color.FromArgb(150, 170, 200);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleLoopColor => sampleLoopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SamplePingPongColor => samplePingPongColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleStereoColor => sampleStereoColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SampleMultiOctavesColor => sampleMultiOctavesColor;
	}
}
