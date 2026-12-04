/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Controls
{
	/// <summary>
	/// Colors used by forms read from an external theme
	/// </summary>
	internal class ExternalFormColors : ExternalColorsBase, IFormColors
	{
		private readonly IFormColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalFormColors(Dictionary<string, string> colors, IFormColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IFormColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(ActivatedFormOuterColor)] = FormatColor(colors.ActivatedFormOuterColor),
				[nameof(ActivatedFormMiddleColor)] = FormatColor(colors.ActivatedFormMiddleColor),
				[nameof(ActivatedFormInnerStartColor)] = FormatColor(colors.ActivatedFormInnerStartColor),
				[nameof(ActivatedFormInnerStopColor)] = FormatColor(colors.ActivatedFormInnerStopColor),
				[nameof(ActivatedWindowTitleColor)] = FormatColor(colors.ActivatedWindowTitleColor),
				[nameof(DeactivatedFormOuterColor)] = FormatColor(colors.DeactivatedFormOuterColor),
				[nameof(DeactivatedFormMiddleColor)] = FormatColor(colors.DeactivatedFormMiddleColor),
				[nameof(DeactivatedFormInnerStartColor)] = FormatColor(colors.DeactivatedFormInnerStartColor),
				[nameof(DeactivatedFormInnerStopColor)] = FormatColor(colors.DeactivatedFormInnerStopColor),
				[nameof(DeactivatedWindowTitleColor)] = FormatColor(colors.DeactivatedWindowTitleColor),
				[nameof(CloseCaptionButtonHoverStartColor)] = FormatColor(colors.CloseCaptionButtonHoverStartColor),
				[nameof(CloseCaptionButtonHoverStopColor)] = FormatColor(colors.CloseCaptionButtonHoverStopColor),
				[nameof(CloseCaptionButtonPressStartColor)] = FormatColor(colors.CloseCaptionButtonPressStartColor),
				[nameof(CloseCaptionButtonPressStopColor)] = FormatColor(colors.CloseCaptionButtonPressStopColor),
				[nameof(CaptionButtonHoverStartColor)] = FormatColor(colors.CaptionButtonHoverStartColor),
				[nameof(CaptionButtonHoverStopColor)] = FormatColor(colors.CaptionButtonHoverStopColor),
				[nameof(CaptionButtonPressStartColor)] = FormatColor(colors.CaptionButtonPressStartColor),
				[nameof(CaptionButtonPressStopColor)] = FormatColor(colors.CaptionButtonPressStopColor),
				[nameof(FormBackgroundColor)] = FormatColor(colors.FormBackgroundColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormOuterColor => GetColor(nameof(ActivatedFormOuterColor), fallback.ActivatedFormOuterColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormMiddleColor => GetColor(nameof(ActivatedFormMiddleColor), fallback.ActivatedFormMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormInnerStartColor => GetColor(nameof(ActivatedFormInnerStartColor), fallback.ActivatedFormInnerStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedFormInnerStopColor => GetColor(nameof(ActivatedFormInnerStopColor), fallback.ActivatedFormInnerStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color ActivatedWindowTitleColor => GetColor(nameof(ActivatedWindowTitleColor), fallback.ActivatedWindowTitleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormOuterColor => GetColor(nameof(DeactivatedFormOuterColor), fallback.DeactivatedFormOuterColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormMiddleColor => GetColor(nameof(DeactivatedFormMiddleColor), fallback.DeactivatedFormMiddleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormInnerStartColor => GetColor(nameof(DeactivatedFormInnerStartColor), fallback.DeactivatedFormInnerStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedFormInnerStopColor => GetColor(nameof(DeactivatedFormInnerStopColor), fallback.DeactivatedFormInnerStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DeactivatedWindowTitleColor => GetColor(nameof(DeactivatedWindowTitleColor), fallback.DeactivatedWindowTitleColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonHoverStartColor => GetColor(nameof(CloseCaptionButtonHoverStartColor), fallback.CloseCaptionButtonHoverStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonHoverStopColor => GetColor(nameof(CloseCaptionButtonHoverStopColor), fallback.CloseCaptionButtonHoverStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonPressStartColor => GetColor(nameof(CloseCaptionButtonPressStartColor), fallback.CloseCaptionButtonPressStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CloseCaptionButtonPressStopColor => GetColor(nameof(CloseCaptionButtonPressStopColor), fallback.CloseCaptionButtonPressStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonHoverStartColor => GetColor(nameof(CaptionButtonHoverStartColor), fallback.CaptionButtonHoverStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonHoverStopColor => GetColor(nameof(CaptionButtonHoverStopColor), fallback.CaptionButtonHoverStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonPressStartColor => GetColor(nameof(CaptionButtonPressStartColor), fallback.CaptionButtonPressStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color CaptionButtonPressStopColor => GetColor(nameof(CaptionButtonPressStopColor), fallback.CaptionButtonPressStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color FormBackgroundColor => GetColor(nameof(FormBackgroundColor), fallback.FormBackgroundColor);
	}
}
