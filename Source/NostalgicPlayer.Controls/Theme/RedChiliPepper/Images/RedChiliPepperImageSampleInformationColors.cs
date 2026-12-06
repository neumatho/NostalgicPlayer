/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper.Images
{
	/// <summary>
	/// Red chili pepper theme colors for Sample Information window images
	/// </summary>
	internal class RedChiliPepperImageSampleInformationColors : IImageSampleInformationColors
	{
		private static readonly Color sampleLoopColor = Color.FromArgb(55, 134, 64);
		private static readonly Color samplePingPongColor = Color.FromArgb(30, 70, 150);
		private static readonly Color sampleStereoColor = Color.FromArgb(240, 110, 40);
		private static readonly Color sampleMultiOctavesColor = Color.FromArgb(110, 130, 190);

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
