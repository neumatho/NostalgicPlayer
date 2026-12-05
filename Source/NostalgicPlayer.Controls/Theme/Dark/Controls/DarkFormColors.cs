/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Dark.Controls
{
	/// <summary>
	/// Different dark colors used by forms
	/// </summary>
	internal class DarkFormColors : IFormColors
	{
		private static readonly Color activatedFormOuterColor = Color.FromArgb(70, 70, 70);
		private static readonly Color activatedFormMiddleColor = Color.FromArgb(43, 43, 43);
		private static readonly Color activatedFormInnerStartColor = Color.FromArgb(45, 45, 45);
		private static readonly Color activatedFormInnerStopColor = Color.FromArgb(38, 38, 38);
		private static readonly Color activatedWindowTitleColor = Color.FromArgb(224, 224, 224);

		private static readonly Color deactivatedFormOuterColor = Color.FromArgb(55, 55, 55);
		private static readonly Color deactivatedFormMiddleColor = Color.FromArgb(37, 37, 37);
		private static readonly Color deactivatedFormInnerStartColor = Color.FromArgb(37, 37, 37);
		private static readonly Color deactivatedFormInnerStopColor = Color.FromArgb(37, 37, 37);
		private static readonly Color deactivatedWindowTitleColor = Color.FromArgb(138, 138, 138);

		private static readonly Color closeCaptionButtonHoverStartColor = Color.FromArgb(232, 17, 35);
		private static readonly Color closeCaptionButtonHoverStopColor = Color.FromArgb(196, 43, 28);
		private static readonly Color closeCaptionButtonPressStartColor = Color.FromArgb(200, 30, 30);
		private static readonly Color closeCaptionButtonPressStopColor = Color.FromArgb(160, 25, 25);

		private static readonly Color captionButtonHoverStartColor = Color.FromArgb(66, 66, 66);
		private static readonly Color captionButtonHoverStopColor = Color.FromArgb(60, 60, 60);
		private static readonly Color captionButtonPressStartColor = Color.FromArgb(82, 82, 82);
		private static readonly Color captionButtonPressStopColor = Color.FromArgb(75, 75, 75);

		private static readonly Color formBackgroundColor = Color.FromArgb(32, 32, 32);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormOuterColor => activatedFormOuterColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormMiddleColor => activatedFormMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormInnerStartColor => activatedFormInnerStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormInnerStopColor => activatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedWindowTitleColor => activatedWindowTitleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormOuterColor => deactivatedFormOuterColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormMiddleColor => deactivatedFormMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormInnerStartColor => deactivatedFormInnerStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormInnerStopColor => deactivatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedWindowTitleColor => deactivatedWindowTitleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonHoverStartColor => closeCaptionButtonHoverStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonHoverStopColor => closeCaptionButtonHoverStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonPressStartColor => closeCaptionButtonPressStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonPressStopColor => closeCaptionButtonPressStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonHoverStartColor => captionButtonHoverStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonHoverStopColor => captionButtonHoverStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonPressStartColor => captionButtonPressStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonPressStopColor => captionButtonPressStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FormBackgroundColor => formBackgroundColor;
	}
}
