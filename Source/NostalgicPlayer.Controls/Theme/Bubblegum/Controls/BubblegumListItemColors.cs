/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Bubblegum.Controls
{
	/// <summary>
	/// Different colors used by list items
	/// </summary>
	internal class BubblegumListItemColors : IListItemColors
	{
		private static readonly Color normalBackgroundStartColor = Color.FromArgb(255, 248, 251);
		private static readonly Color normalBackgroundMiddleColor = Color.FromArgb(255, 248, 251);
		private static readonly Color normalBackgroundStopColor = Color.FromArgb(255, 248, 251);
		private static readonly Color normalTextColor = Color.FromArgb(95, 25, 65);

		private static readonly Color selectedBackgroundStartColor = Color.FromArgb(190, 225, 250);
		private static readonly Color selectedBackgroundMiddleColor = Color.FromArgb(160, 205, 245);
		private static readonly Color selectedBackgroundStopColor = Color.FromArgb(210, 235, 252);
		private static readonly Color selectedTextColor = Color.FromArgb(95, 25, 65);

		private static readonly Color disabledBackgroundStartColor = Color.FromArgb(255, 248, 251);
		private static readonly Color disabledBackgroundMiddleColor = Color.FromArgb(255, 248, 251);
		private static readonly Color disabledBackgroundStopColor = Color.FromArgb(255, 248, 251);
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
