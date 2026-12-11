/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Controls.Forms;
using Polycode.NostalgicPlayer.Controls.Images;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Controls.Theme.Standard;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SplashScreen
{
	/// <summary>
	/// Show a simple splash screen with a progress bar
	/// </summary>
	public partial class SplashScreenForm : NostalgicForm, ILoadProgressCallback
	{
		private StandardTheme standardTheme = new StandardTheme();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SplashScreenForm()
		{
			InitializeComponent();

			Disposed += SplashScreenForm_Disposed;
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the form
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeForm(INostalgicImageBank imageBank)
		{
			logoPictureBox.Image = imageBank.General.Logo;
		}

		#region Overrides
		/********************************************************************/
		/// <summary>
		/// Always use the standard theme for the splash screen
		/// </summary>
		/********************************************************************/
		protected override ITheme FixedTheme => standardTheme;
		#endregion

		#region Event handlers
		/********************************************************************/
		/// <summary>
		///
		/// </summary>
		/********************************************************************/
		private void SplashScreenForm_Disposed(object sender, EventArgs e)
		{
			standardTheme?.Dispose();
			standardTheme = null;
		}
		#endregion

		#region ILoadProgressCallback implementation
		/********************************************************************/
		/// <summary>
		/// Update the progress bar
		/// </summary>
		/********************************************************************/
		public void UpdateProgress(int loaded, int total)
		{
			progressBar.Maximum = total;
			progressBar.Value = loaded;

			// Force immediate repaint
			progressBar.Refresh();
			Application.DoEvents();
		}
		#endregion
	}
}
