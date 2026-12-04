/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Collections.Generic;
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Images;

namespace Polycode.NostalgicPlayer.Controls.Theme.External.Images
{
	/// <summary>
	/// Colors used by general images read from an external theme
	/// </summary>
	internal class ExternalImageGeneralColors : ExternalColorsBase, IImageGeneralColors
	{
		private readonly IImageGeneralColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalImageGeneralColors(Dictionary<string, string> colors, IImageGeneralColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IImageGeneralColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(MessageBoxErrorColor)] = FormatColor(colors.MessageBoxErrorColor),
				[nameof(MessageBoxWarningColor)] = FormatColor(colors.MessageBoxWarningColor),
				[nameof(MessageBoxInformationColor)] = FormatColor(colors.MessageBoxInformationColor),
				[nameof(MessageBoxQuestionColor)] = FormatColor(colors.MessageBoxQuestionColor),
				[nameof(SearchColor)] = FormatColor(colors.SearchColor),
				[nameof(PathColor)] = FormatColor(colors.PathColor),
				[nameof(SettingsColor)] = FormatColor(colors.SettingsColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxErrorColor => GetColor(nameof(MessageBoxErrorColor), fallback.MessageBoxErrorColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxWarningColor => GetColor(nameof(MessageBoxWarningColor), fallback.MessageBoxWarningColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxInformationColor => GetColor(nameof(MessageBoxInformationColor), fallback.MessageBoxInformationColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color MessageBoxQuestionColor => GetColor(nameof(MessageBoxQuestionColor), fallback.MessageBoxQuestionColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SearchColor => GetColor(nameof(SearchColor), fallback.SearchColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PathColor => GetColor(nameof(PathColor), fallback.PathColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SettingsColor => GetColor(nameof(SettingsColor), fallback.SettingsColor);
	}
}
