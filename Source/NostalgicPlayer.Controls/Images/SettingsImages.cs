/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;

namespace Polycode.NostalgicPlayer.Controls.Images
{
	/// <summary>
	/// Holds all the images needed by the Settings window
	/// </summary>
	internal class SettingsImages : ThemedImageBase, ISettingsImages
	{
		private const string Category = "Settings";

		private Bitmap agentCheckmark;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SettingsImages(IThemeManager themeManager) : base(themeManager)
		{
		}



		/********************************************************************/
		/// <summary>
		/// Dispose all the images
		/// </summary>
		/********************************************************************/
		public override void Dispose()
		{
			base.Dispose();

			FlushImages();
		}



		/********************************************************************/
		/// <summary>
		/// Flush images
		/// </summary>
		/********************************************************************/
		protected override void FlushImages()
		{
			agentCheckmark?.Dispose();
			agentCheckmark = null;
		}



		/********************************************************************/
		/// <summary>
		/// Gets the agent checkmark image
		/// </summary>
		/********************************************************************/
		public Bitmap AgentCheckmark
		{
			get
			{
				if (agentCheckmark == null)
					agentCheckmark = GetSvgBitmap(Category, nameof(ISettingsImages.AgentCheckmark), CurrentColors.SettingsColors.AgentCheckmarkColor, 16, 16);

				return agentCheckmark;
			}
		}
	}
}
