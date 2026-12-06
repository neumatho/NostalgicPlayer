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
	/// Different colors used by list items
	/// </summary>
	internal class ForestListItemColors : IListItemColors
	{
		private static readonly Color normalBackgroundStartColor = Color.FromArgb(250, 252, 246);
		private static readonly Color normalBackgroundMiddleColor = Color.FromArgb(250, 252, 246);
		private static readonly Color normalBackgroundStopColor = Color.FromArgb(250, 252, 246);
		private static readonly Color normalTextColor = Color.FromArgb(30, 55, 30);

		private static readonly Color selectedBackgroundStartColor = Color.FromArgb(195, 225, 170);
		private static readonly Color selectedBackgroundMiddleColor = Color.FromArgb(175, 210, 150);
		private static readonly Color selectedBackgroundStopColor = Color.FromArgb(215, 235, 195);
		private static readonly Color selectedTextColor = Color.FromArgb(30, 55, 30);

		private static readonly Color disabledBackgroundStartColor = Color.FromArgb(250, 252, 246);
		private static readonly Color disabledBackgroundMiddleColor = Color.FromArgb(250, 252, 246);
		private static readonly Color disabledBackgroundStopColor = Color.FromArgb(250, 252, 246);
		private static readonly Color disabledTextColor = Color.FromArgb(168, 168, 168);

		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStartColor => normalBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundMiddleColor => normalBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalBackgroundStopColor => normalBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color NormalTextColor => normalTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedBackgroundStartColor => selectedBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedBackgroundMiddleColor => selectedBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedBackgroundStopColor => selectedBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color SelectedTextColor => selectedTextColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStartColor => disabledBackgroundStartColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundMiddleColor => disabledBackgroundMiddleColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledBackgroundStopColor => disabledBackgroundStopColor;



		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		public Color DisabledTextColor => disabledTextColor;
	}
}
