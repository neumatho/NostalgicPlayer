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
	/// Desert theme colors for General images
	/// </summary>
	internal class DesertImageGeneralColors : IImageGeneralColors
	{
		private static readonly Color messageBoxErrorColor = Color.FromArgb(180, 35, 30);
		private static readonly Color messageBoxWarningColor = Color.FromArgb(240, 185, 50);
		private static readonly Color messageBoxInformationColor = Color.FromArgb(60, 120, 165);
		private static readonly Color messageBoxQuestionColor = Color.FromArgb(60, 120, 165);
		private static readonly Color searchColor = Color.FromArgb(85, 50, 30);
		private static readonly Color pathColor = Color.FromArgb(85, 50, 30);
		private static readonly Color settingsColor = Color.FromArgb(85, 50, 30);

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
