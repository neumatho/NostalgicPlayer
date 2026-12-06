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
	/// Different midnight steel colors used by menu strips
	/// </summary>
	internal class MidnightSteelMenuStripColors : IMenuStripColors
	{
		private static readonly Color normalMenuBarItemTextColor = Color.FromArgb(210, 224, 240);

		private static readonly Color hoverMenuBarItemBorderColor = Color.FromArgb(60, 66, 86);
		private static readonly Color hoverMenuBarItemBackgroundStartColor = Color.FromArgb(100, 114, 136);
		private static readonly Color hoverMenuBarItemBackgroundStopColor = Color.FromArgb(54, 63, 78);
		private static readonly Color hoverMenuBarItemTextColor = Color.FromArgb(232, 242, 255);

		private static readonly Color openMenuBarItemBorderColor = Color.FromArgb(60, 66, 86);
		private static readonly Color openMenuBarItemBackgroundStartColor = Color.FromArgb(26, 28, 42);
		private static readonly Color openMenuBarItemBackgroundStopColor = Color.FromArgb(26, 28, 42);
		private static readonly Color openMenuBarItemTextColor = Color.FromArgb(210, 224, 240);

		private readonly IFormColors formColors = new MidnightSteelFormColors();
		private readonly IMenuColors menuColors = new MidnightSteelMenuColors();

		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color MenuBarBackgroundColor => formColors.ActivatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBorderColor => formColors.ActivatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBackgroundStartColor => formColors.ActivatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemBackgroundStopColor => formColors.ActivatedFormInnerStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalMenuBarItemTextColor => normalMenuBarItemTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBorderColor => hoverMenuBarItemBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBackgroundStartColor => hoverMenuBarItemBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemBackgroundStopColor => hoverMenuBarItemBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverMenuBarItemTextColor => hoverMenuBarItemTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBorderColor => openMenuBarItemBorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBackgroundStartColor => openMenuBarItemBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemBackgroundStopColor => openMenuBarItemBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color OpenMenuBarItemTextColor => openMenuBarItemTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DropDownBorderColor => menuColors.BorderColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DropDownSeparatorColor => menuColors.DropDownSeparatorColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundStartColor => menuColors.NormalItemBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundMiddleColor => menuColors.NormalItemBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemBackgroundStopColor => menuColors.NormalItemBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color NormalDropDownItemTextColor => menuColors.NormalItemTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundStartColor => menuColors.HoverItemBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundMiddleColor => menuColors.HoverItemBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemBackgroundStopColor => menuColors.HoverItemBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color HoverDropDownItemTextColor => menuColors.HoverItemTextColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundStartColor => menuColors.DisabledItemBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundMiddleColor => menuColors.DisabledItemBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemBackgroundStopColor => menuColors.DisabledItemBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		public Color DisabledDropDownItemTextColor => menuColors.DisabledItemTextColor;
	}
}
