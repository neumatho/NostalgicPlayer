/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.Desert.Images
{
	/// <summary>
	/// Desert theme colors for Sample Information window images
	/// </summary>
	internal class DesertImageSampleInformationColors : IImageSampleInformationColors
	{
		private static readonly Color sampleLoopColor = Color.FromArgb(90, 140, 80);
		private static readonly Color samplePingPongColor = Color.FromArgb(70, 110, 155);
		private static readonly Color sampleStereoColor = Color.FromArgb(230, 135, 60);
		private static readonly Color sampleMultiOctavesColor = Color.FromArgb(140, 160, 190);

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
