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
	/// Colors used by scroll bars read from an external theme
	/// </summary>
	internal class ExternalScrollBarColors : ExternalColorsBase, IScrollBarColors
	{
		private readonly IScrollBarColors fallback;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ExternalScrollBarColors(Dictionary<string, string> colors, IScrollBarColors fallback) : base(colors)
		{
			this.fallback = fallback;
		}



		/********************************************************************/
		/// <summary>
		/// Return all the colors from the given collection, so they can be
		/// stored in a theme file
		/// </summary>
		/********************************************************************/
		public static Dictionary<string, string> ToDictionary(IScrollBarColors colors)
		{
			return new Dictionary<string, string>
			{
				[nameof(BackgroundColor)] = FormatColor(colors.BackgroundColor),
				[nameof(NormalArrowColor)] = FormatColor(colors.NormalArrowColor),
				[nameof(NormalThumbColor)] = FormatColor(colors.NormalThumbColor),
				[nameof(HoverArrowColor)] = FormatColor(colors.HoverArrowColor),
				[nameof(HoverThumbColor)] = FormatColor(colors.HoverThumbColor),
				[nameof(PressedArrowColor)] = FormatColor(colors.PressedArrowColor),
				[nameof(PressedThumbColor)] = FormatColor(colors.PressedThumbColor),
				[nameof(DisabledArrowColor)] = FormatColor(colors.DisabledArrowColor),
				[nameof(DisabledThumbColor)] = FormatColor(colors.DisabledThumbColor),
			};
		}



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color BackgroundColor => GetColor(nameof(BackgroundColor), fallback.BackgroundColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalArrowColor => GetColor(nameof(NormalArrowColor), fallback.NormalArrowColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalThumbColor => GetColor(nameof(NormalThumbColor), fallback.NormalThumbColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverArrowColor => GetColor(nameof(HoverArrowColor), fallback.HoverArrowColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color HoverThumbColor => GetColor(nameof(HoverThumbColor), fallback.HoverThumbColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedArrowColor => GetColor(nameof(PressedArrowColor), fallback.PressedArrowColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color PressedThumbColor => GetColor(nameof(PressedThumbColor), fallback.PressedThumbColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledArrowColor => GetColor(nameof(DisabledArrowColor), fallback.DisabledArrowColor);



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledThumbColor => GetColor(nameof(DisabledThumbColor), fallback.DisabledThumbColor);
	}
}
