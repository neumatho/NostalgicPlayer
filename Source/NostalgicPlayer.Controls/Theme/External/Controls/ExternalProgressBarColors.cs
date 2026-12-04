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
	/// Colors used by progress bars read from an external theme
	/// </summary>
	internal class ExternalProgressBarColors : ExternalColorsBase, IProgressBarColors
	{
		private readonly IProgressBarColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalProgressBarColors(Dictionary<string, string> colors, IProgressBarColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IProgressBarColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(NormalBorderColor)] = FormatColor(colors.NormalBorderColor),
				[nameof(NormalBackgroundStartColor)] = FormatColor(colors.NormalBackgroundStartColor),
				[nameof(NormalBackgroundStopColor)] = FormatColor(colors.NormalBackgroundStopColor),
				[nameof(NormalFillStartColor)] = FormatColor(colors.NormalFillStartColor),
				[nameof(NormalFillStopColor)] = FormatColor(colors.NormalFillStopColor),
				[nameof(NormalTextColor)] = FormatColor(colors.NormalTextColor),
				[nameof(NormalFillTextColor)] = FormatColor(colors.NormalFillTextColor),
				[nameof(DisabledBorderColor)] = FormatColor(colors.DisabledBorderColor),
				[nameof(DisabledBackgroundStartColor)] = FormatColor(colors.DisabledBackgroundStartColor),
				[nameof(DisabledBackgroundStopColor)] = FormatColor(colors.DisabledBackgroundStopColor),
				[nameof(DisabledFillStartColor)] = FormatColor(colors.DisabledFillStartColor),
				[nameof(DisabledFillStopColor)] = FormatColor(colors.DisabledFillStopColor),
				[nameof(DisabledTextColor)] = FormatColor(colors.DisabledTextColor),
				[nameof(DisabledFillTextColor)] = FormatColor(colors.DisabledFillTextColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBorderColor => GetColor(nameof(NormalBorderColor), fallback.NormalBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStartColor => GetColor(nameof(NormalBackgroundStartColor), fallback.NormalBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStopColor => GetColor(nameof(NormalBackgroundStopColor), fallback.NormalBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalFillStartColor => GetColor(nameof(NormalFillStartColor), fallback.NormalFillStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalFillStopColor => GetColor(nameof(NormalFillStopColor), fallback.NormalFillStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTextColor => GetColor(nameof(NormalTextColor), fallback.NormalTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalFillTextColor => GetColor(nameof(NormalFillTextColor), fallback.NormalFillTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBorderColor => GetColor(nameof(DisabledBorderColor), fallback.DisabledBorderColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStartColor => GetColor(nameof(DisabledBackgroundStartColor), fallback.DisabledBackgroundStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStopColor => GetColor(nameof(DisabledBackgroundStopColor), fallback.DisabledBackgroundStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledFillStartColor => GetColor(nameof(DisabledFillStartColor), fallback.DisabledFillStartColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledFillStopColor => GetColor(nameof(DisabledFillStopColor), fallback.DisabledFillStopColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => GetColor(nameof(DisabledTextColor), fallback.DisabledTextColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledFillTextColor => GetColor(nameof(DisabledFillTextColor), fallback.DisabledFillTextColor);
	}
}
