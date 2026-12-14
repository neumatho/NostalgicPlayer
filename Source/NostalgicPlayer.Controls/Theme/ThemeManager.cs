/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Events;
using Polycode.NostalgicPlayer.Controls.Theme.BananaSplit;
using Polycode.NostalgicPlayer.Controls.Theme.Bubblegum;
using Polycode.NostalgicPlayer.Controls.Theme.Dark;
using Polycode.NostalgicPlayer.Controls.Theme.Desert;
using Polycode.NostalgicPlayer.Controls.Theme.Forest;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.MidnightSteel;
using Polycode.NostalgicPlayer.Controls.Theme.PurpleDelight;
using Polycode.NostalgicPlayer.Controls.Theme.RedChiliPepper;
using Polycode.NostalgicPlayer.Controls.Theme.Standard;
using Polycode.NostalgicPlayer.Controls.Theme.Sunrise;

namespace Polycode.NostalgicPlayer.Controls.Theme
{
	/// <summary>
	/// This class controls and manages all the themes and make
	/// sure that forms and controls are updated when the theme
	/// changes
	/// </summary>
	internal class ThemeManager : IThemeManager, IDisposable
	{
		private readonly ITheme[] embeddedThemes =
		[
			new StandardTheme(),
			new PurpleDelightTheme(),
			new BubblegumTheme(),
			new DesertTheme(),
			new MidnightSteelTheme(),
			new RedChiliPepperTheme(),
			new ForestTheme(),
			new SunriseTheme(),
			new BananaSplitTheme(),
			new DarkTheme()
		];

		private readonly List<ITheme> externalThemes;

		private ITheme currentTheme;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public ThemeManager()
		{
			currentTheme = embeddedThemes[0];
			externalThemes = new List<ITheme>();
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup
		/// </summary>
		/********************************************************************/
		public void Dispose()
		{
			foreach (ITheme theme in externalThemes)
			{
				if (theme is IDisposable disposable)
					disposable.Dispose();
			}

			foreach (ITheme theme in embeddedThemes)
			{
				if (theme is IDisposable disposable)
					disposable.Dispose();
			}

			currentTheme = null;
		}



		/********************************************************************/
		/// <summary>
		/// Is called before the theme changes
		/// </summary>
		/********************************************************************/
		public event EventHandler BeforeThemeChange;



		/********************************************************************/
		/// <summary>
		/// Is called when the theme changes
		/// </summary>
		/********************************************************************/
		public event ThemeChangedEventHandler ThemeChanged;



		/********************************************************************/
		/// <summary>
		/// Is called after the theme has changed
		/// </summary>
		/********************************************************************/
		public event EventHandler AfterThemeChange;



		/********************************************************************/
		/// <summary>
		/// Add a new external theme
		/// </summary>
		/********************************************************************/
		public bool AddTheme(ITheme newTheme, out string errorMessage)
		{
			errorMessage = string.Empty;

			ITheme[] allThemes = GetAvailableThemes();

			if (allThemes.FirstOrDefault(x => (x.Id == newTheme.Id) && x.IsInternal) != null)
			{
				errorMessage = Resources.IDS_ERR_CANNOT_OVERWRITE_INTERNAL_THEME;
				return false;
			}

			if (allThemes.FirstOrDefault(x => x.Name.Equals(newTheme.Name, StringComparison.InvariantCultureIgnoreCase) && (x.Id != newTheme.Id)) != null)
			{
				errorMessage = Resources.IDS_ERR_CANNOT_USE_SAME_NAME;
				return false;
			}

			ITheme existingTheme = externalThemes.FirstOrDefault(x => x.Id == newTheme.Id);
			if (existingTheme != null)
				externalThemes.Remove(existingTheme);

			externalThemes.Add(newTheme);

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Return all available themes that can be used
		/// </summary>
		/********************************************************************/
		public ITheme[] GetAvailableThemes()
		{
			return GetThemes().ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Return the current theme
		/// </summary>
		/********************************************************************/
		public ITheme CurrentTheme => currentTheme;



		/********************************************************************/
		/// <summary>
		/// Switch to the new theme given
		/// </summary>
		/********************************************************************/
		public void SwitchTheme(Guid themeId, bool force)
		{
			if (!force && (currentTheme.Id == themeId))
				return;

			currentTheme = GetThemes().FirstOrDefault(x => x.Id == themeId);
			if (currentTheme == null)
				currentTheme = embeddedThemes[0];

			RefreshControls();
		}



		/********************************************************************/
		/// <summary>
		/// Set theme on the given control and all child controls
		/// </summary>
		/********************************************************************/
		public void SetThemeOnControl(Control control)
		{
			if (control is IThemeControl themeControl)
				themeControl.SetTheme(currentTheme);

			SetThemeOnControls(control.Controls);
		}



		/********************************************************************/
		/// <summary>
		/// Set theme on the given control collection
		/// </summary>
		/********************************************************************/
		public void SetThemeOnControls(Control.ControlCollection controls)
		{
			foreach (Control control in controls)
			{
				if (control is IThemeControl themedControl)
					themedControl.SetTheme(currentTheme);

				SetThemeOnControls(control.Controls);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Refresh all controls
		/// </summary>
		/********************************************************************/
		public void RefreshControls()
		{
			if (BeforeThemeChange != null)
				BeforeThemeChange(this, EventArgs.Empty);

			if (ThemeChanged != null)
				ThemeChanged(this, new ThemeChangedEventArgs(currentTheme));

			if (AfterThemeChange != null)
				AfterThemeChange(this, EventArgs.Empty);
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Return all available themes that can be used
		/// </summary>
		/********************************************************************/
		private IEnumerable<ITheme> GetThemes()
		{
			foreach (ITheme theme in embeddedThemes)
				yield return theme;

			foreach (ITheme theme in externalThemes)
				yield return theme;
		}
		#endregion
	}
}
