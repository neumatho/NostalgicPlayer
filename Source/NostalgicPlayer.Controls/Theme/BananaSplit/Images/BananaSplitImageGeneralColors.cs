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
	/// Banana split theme colors for General images
	/// </summary>
	internal class BananaSplitImageGeneralColors : IImageGeneralColors
	{
		private static readonly Color messageBoxErrorColor = Color.FromArgb(185, 6, 10);
		private static readonly Color messageBoxWarningColor = Color.FromArgb(240, 180, 20);
		private static readonly Color messageBoxInformationColor = Color.FromArgb(60, 110, 170);
		private static readonly Color messageBoxQuestionColor = Color.FromArgb(60, 110, 170);
		private static readonly Color searchColor = Color.FromArgb(75, 45, 25);
		private static readonly Color pathColor = Color.FromArgb(75, 45, 25);
		private static readonly Color settingsColor = Color.FromArgb(75, 45, 25);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxErrorColor => messageBoxErrorColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxWarningColor => messageBoxWarningColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxInformationColor => messageBoxInformationColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxQuestionColor => messageBoxQuestionColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SearchColor => searchColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PathColor => pathColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SettingsColor => settingsColor;
	}
}
