/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.IO;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Services;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;
using Polycode.NostalgicPlayer.Platform;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings
{
	/// <summary>
	/// This class holds all the path settings
	/// </summary>
	public class PathSettings
	{
		private readonly ISettings settings;
		private readonly IPlatformPath platformPath;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public PathSettings(ISettingsService settingsService, IPlatformPath platformPath)
		{
			settings = settingsService.Settings;
			this.platformPath = platformPath;
		}



		/********************************************************************/
		/// <summary>
		/// Start scanning path
		/// </summary>
		/********************************************************************/
		public string StartScan
		{
			get => settings.GetStringEntry("Path", "StartScan");

			set => settings.SetStringEntry("Path", "StartScan", value);
		}



		/********************************************************************/
		/// <summary>
		/// Module start path
		/// </summary>
		/********************************************************************/
		public string Modules
		{
			get => settings.GetStringEntry("Path", "Modules");

			set => settings.SetStringEntry("Path", "Modules", value);
		}



		/********************************************************************/
		/// <summary>
		/// Module list start path
		/// </summary>
		/********************************************************************/
		public string ModuleList
		{
			get => settings.GetStringEntry("Path", "List");

			set => settings.SetStringEntry("Path", "List", value);
		}



		/********************************************************************/
		/// <summary>
		/// ModLibrary base path for storing downloaded modules
		/// </summary>
		/********************************************************************/
		public string ModLibrary
		{
			get => settings.GetStringEntry("Path", "ModLibrary");

			set => settings.SetStringEntry("Path", "ModLibrary", value);
		}



		/********************************************************************/
		/// <summary>
		/// Where to store themes
		/// </summary>
		/********************************************************************/
		public string Themes
		{
			get => settings.GetStringEntry("Path", "Themes");

			set => settings.SetStringEntry("Path", "Themes", value);
		}



		/********************************************************************/
		/// <summary>
		/// The real path to store external themes
		/// </summary>
		/********************************************************************/
		public string ExportThemePath
		{
			get
			{
				string path = Themes;

				if (string.IsNullOrEmpty(path))
					path = Path.Combine(platformPath.SettingsPath, "Themes");

				return path;
			}
		}
	}
}
