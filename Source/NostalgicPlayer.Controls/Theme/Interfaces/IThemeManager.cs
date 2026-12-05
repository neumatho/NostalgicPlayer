/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Events;

namespace Polycode.NostalgicPlayer.Controls.Theme.Interfaces
{
	/// <summary>
	/// Theme manager interface
	/// </summary>
	public interface IThemeManager
	{
		/// <summary>
		/// Is called before the theme changes
		/// </summary>
		event EventHandler BeforeThemeChange;

		/// <summary>
		/// Is called when the theme changes
		/// </summary>
		event ThemeChangedEventHandler ThemeChanged;

		/// <summary>
		/// Is called after the theme has changed
		/// </summary>
		event EventHandler AfterThemeChange;

		/// <summary>
		/// Add a new external theme
		/// </summary>
		bool AddTheme(ITheme newTheme, out string errorMessage);

		/// <summary>
		/// Return all available themes that can be used
		/// </summary>
		ITheme[] GetAvailableThemes();

		/// <summary>
		/// Return the current theme
		/// </summary>
		ITheme CurrentTheme { get; }

		/// <summary>
		/// Switch to the new theme given
		/// </summary>
		void SwitchTheme(Guid themeId, bool force = false);

		/// <summary>
		/// Set theme on the given control and all child controls
		/// </summary>
		void SetThemeOnControl(Control control);

		/// <summary>
		/// Set theme on the given control collection
		/// </summary>
		void SetThemeOnControls(Control.ControlCollection controls);

		/// <summary>
		/// Refresh all controls
		/// </summary>
		void RefreshControls();
	}
}
