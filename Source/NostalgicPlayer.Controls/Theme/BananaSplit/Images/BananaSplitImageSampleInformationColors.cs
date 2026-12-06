/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Images
{
	/// <summary>
	/// Banana split theme colors for Sample Information window images
	/// </summary>
	internal class BananaSplitImageSampleInformationColors : IImageSampleInformationColors
	{
		private static readonly Color sampleLoopColor = Color.FromArgb(55, 134, 64);
		private static readonly Color samplePingPongColor = Color.FromArgb(30, 70, 150);
		private static readonly Color sampleStereoColor = Color.FromArgb(230, 120, 40);
		private static readonly Color sampleMultiOctavesColor = Color.FromArgb(120, 120, 190);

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
