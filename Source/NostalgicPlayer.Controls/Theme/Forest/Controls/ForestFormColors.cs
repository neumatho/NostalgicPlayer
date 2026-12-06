/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Forest.Controls
{
	/// <summary>
	/// Different forest inspired colors used by forms
	/// </summary>
	internal class ForestFormColors : IFormColors
	{
		private static readonly Color activatedFormOuterColor = Color.FromArgb(25, 60, 35);
		private static readonly Color activatedFormMiddleColor = Color.FromArgb(90, 140, 90);
		private static readonly Color activatedFormInnerStartColor = Color.FromArgb(50, 105, 60);
		private static readonly Color activatedFormInnerStopColor = Color.FromArgb(35, 85, 45);
		private static readonly Color activatedWindowTitleColor = Color.FromArgb(255, 255, 255);

		private static readonly Color deactivatedFormOuterColor = Color.FromArgb(80, 110, 85);
		private static readonly Color deactivatedFormMiddleColor = Color.FromArgb(150, 180, 150);
		private static readonly Color deactivatedFormInnerStartColor = Color.FromArgb(120, 155, 120);
		private static readonly Color deactivatedFormInnerStopColor = Color.FromArgb(120, 155, 120);
		private static readonly Color deactivatedWindowTitleColor = Color.FromArgb(225, 240, 225);

		private static readonly Color closeCaptionButtonHoverStartColor = Color.FromArgb(255, 132, 130);
		private static readonly Color closeCaptionButtonHoverStopColor = Color.FromArgb(227, 97, 98);
		private static readonly Color closeCaptionButtonPressStartColor = Color.FromArgb(242, 119, 118);
		private static readonly Color closeCaptionButtonPressStopColor = Color.FromArgb(206, 85, 84);

		private static readonly Color captionButtonHoverStartColor = Color.FromArgb(80, 135, 85);
		private static readonly Color captionButtonHoverStopColor = Color.FromArgb(60, 115, 70);
		private static readonly Color captionButtonPressStartColor = Color.FromArgb(25, 65, 35);
		private static readonly Color captionButtonPressStopColor = Color.FromArgb(20, 55, 30);

		private static readonly Color formBackgroundColor = Color.FromArgb(238, 243, 228);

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
