/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark.Images
{
	/// <summary>
	/// Dark theme colors for Sample Information window images
	/// </summary>
	internal class DarkImageSampleInformationColors : IImageSampleInformationColors
	{
		private static readonly Color sampleLoopColor = Color.FromArgb(90, 200, 110);
		private static readonly Color samplePingPongColor = Color.FromArgb(110, 150, 255);
		private static readonly Color sampleStereoColor = Color.FromArgb(255, 140, 90);
		private static readonly Color sampleMultiOctavesColor = Color.FromArgb(150, 165, 220);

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
