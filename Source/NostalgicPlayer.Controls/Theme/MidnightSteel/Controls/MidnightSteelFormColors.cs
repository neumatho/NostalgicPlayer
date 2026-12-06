/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel.Controls
{
	/// <summary>
	/// Different midnight steel colors used by forms
	/// </summary>
	internal class MidnightSteelFormColors : IFormColors
	{
		private static readonly Color activatedFormOuterColor = Color.FromArgb(60, 66, 86);
		private static readonly Color activatedFormMiddleColor = Color.FromArgb(37, 41, 56);
		private static readonly Color activatedFormInnerStartColor = Color.FromArgb(74, 86, 104);
		private static readonly Color activatedFormInnerStopColor = Color.FromArgb(38, 44, 56);
		private static readonly Color activatedWindowTitleColor = Color.FromArgb(210, 224, 240);

		private static readonly Color deactivatedFormOuterColor = Color.FromArgb(47, 52, 70);
		private static readonly Color deactivatedFormMiddleColor = Color.FromArgb(31, 35, 49);
		private static readonly Color deactivatedFormInnerStartColor = Color.FromArgb(31, 35, 49);
		private static readonly Color deactivatedFormInnerStopColor = Color.FromArgb(31, 35, 49);
		private static readonly Color deactivatedWindowTitleColor = Color.FromArgb(117, 131, 163);

		private static readonly Color closeCaptionButtonHoverStartColor = Color.FromArgb(232, 17, 35);
		private static readonly Color closeCaptionButtonHoverStopColor = Color.FromArgb(196, 43, 28);
		private static readonly Color closeCaptionButtonPressStartColor = Color.FromArgb(200, 30, 30);
		private static readonly Color closeCaptionButtonPressStopColor = Color.FromArgb(160, 25, 25);

		private static readonly Color captionButtonHoverStartColor = Color.FromArgb(56, 63, 82);
		private static readonly Color captionButtonHoverStopColor = Color.FromArgb(51, 57, 75);
		private static readonly Color captionButtonPressStartColor = Color.FromArgb(70, 78, 100);
		private static readonly Color captionButtonPressStopColor = Color.FromArgb(64, 71, 92);

		private static readonly Color formBackgroundColor = Color.FromArgb(27, 30, 44);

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
