/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.ListItems;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Containers.Settings;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Factories;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Mappers;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Services;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.AboutWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.AgentWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.AudiusWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.EqualizerWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.FavoriteSongSystemWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.HelpWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.ModLibraryWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.ModuleInfoWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.NewVersionWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.OpenUrlWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SampleInfoWindow;
using Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.SettingsWindow;
using Polycode.NostalgicPlayer.Controls.Components;
using Polycode.NostalgicPlayer.Controls.Dialogs;
using Polycode.NostalgicPlayer.Controls.Extensions;
using Polycode.NostalgicPlayer.Controls.Forms;
using Polycode.NostalgicPlayer.Controls.Images;
using Polycode.NostalgicPlayer.Controls.Lists;
using Polycode.NostalgicPlayer.Controls.Menus;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Events;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Helpers;
using Polycode.NostalgicPlayer.Kit.Interfaces.Channels;
using Polycode.NostalgicPlayer.Kit.Utility;
using Polycode.NostalgicPlayer.Kit.Utility.Interfaces;
using Polycode.NostalgicPlayer.Library.Agent;
using Polycode.NostalgicPlayer.Library.Containers;
using Polycode.NostalgicPlayer.Library.Interfaces;
using Polycode.NostalgicPlayer.Library.Loaders;
using Polycode.NostalgicPlayer.Logic.Containers;
using Polycode.NostalgicPlayer.Logic.Databases;
using Polycode.NostalgicPlayer.Logic.Playlists;
using Polycode.NostalgicPlayer.Platform;

namespace Polycode.NostalgicPlayer.Client.GuiPlayer.Windows.MainWindow
{
	/// <summary>
	/// This is the main window
	/// </summary>
	public partial class MainWindowForm : WindowFormBase, IExtraChannels
	{
		private class AgentEntry
		{
			public Guid TypeId { get; set; }
			public bool Enabled { get; set; }
		}

		private IApplicationContext applicationContext;
		private IPlatformPath platformPath;
		private IModuleDatabase database;
		private IAgentManager agentManager;
		private IPlaylistFactory playlistFactory;
		private IFormCreatorService formCreatorService;
		private IFileScannerService fileScanner;
		private IModuleHandlerService moduleHandler;
		private IArchiveDetector archiveDetector;
		private ISystemMediaTransportControlsService systemMediaTransportControlsService;
		private bool mediaControlsInitialized = false;
		private ListItemMapper listItemMapper;

		// Settings
		private ISettings userSettings;
		private OptionSettings optionSettings;
		private ModuleSettings moduleSettings;
		private PathSettings pathSettings;
		private SoundSettings soundSettings;

		private MainWindowSettings mainWindowSettings;

		// File dialogs
		private OpenFileDialog moduleFileDialog;
		private FolderBrowserDialog moduleDirectoryDialog;
		private OpenFileDialog loadListFileDialog;
		private SaveFileDialog saveListFileDialog;

		// Menus
		private NostalgicToolStripSeparator agentSettingsSeparatorMenuItem;
		private NostalgicToolStripMenuItem agentSettingsMenuItem;
		private NostalgicToolStripMenuItem agentShowMenuItem;

		// Context menus
		private NostalgicToolStripMenuItem setSubSongMenuItem;
		private NostalgicToolStripMenuItem clearSubSongMenuItem;

		// Timer variables
		private MainWindowSettings.TimeFormat timeFormat;
		private TimeSpan timeOccurred;
		private TimeSpan neverEndingTimeout;
		private bool neverEndingStarted;

		// Module variables
		private ModuleListListItem playItem;
		private int subSongMultiply;
		private int startedSubSong;

		// List times
		private TimeSpan listTime;
		private TimeSpan selectedTime;

		// Window/control status variables
		private int currentPositionPercent;
		private bool updatingTrackBarFromPlayer;
		private bool userInteractingWithTrackBar;

		// Play samples from sample info window info
		private int playSamplesChannelNumber;
		private bool playSamples;

		// Misc.
		private readonly List<int> randomList = new List<int>();

		private long lastAddedTimeFromExplorer = 0;
		private readonly Lock processingEndReached = new Lock();

		// Other windows
		private HelpWindowForm helpWindow = null;
		private AboutWindowForm aboutWindow = null;
		private SettingsWindowForm settingsWindow = null;
		private ModuleInfoWindowForm moduleInfoWindow = null;
		private FavoriteSongSystemForm favoriteSongSystemWindow = null;
		private SampleInfoWindowForm sampleInfoWindow = null;
		private AudiusWindowForm audiusWindow = null;
		private ModLibraryWindowForm modLibraryWindow = null;
		private EqualizerWindowForm equalizerWindow = null;

		private readonly Dictionary<Guid, AgentSettingsWindowForm> openAgentSettings = new Dictionary<Guid, AgentSettingsWindowForm>();
		private readonly Dictionary<Guid, AgentDisplayWindowForm> openAgentDisplays = new Dictionary<Guid, AgentDisplayWindowForm>();

		// Module list context menu variables

		// List of all the Explorer commands that we want to support
		private const string ProductivityPlusPack_Rate_ExplorerCommandGuid = "DF9672B2-B7C8-49F8-AE48-054B361C1448";
		private static readonly ExplorerCommandDefinition[] ModuleListExplorerCommandDefinitions =
		[
			new ExplorerCommandDefinition(new Guid(ProductivityPlusPack_Rate_ExplorerCommandGuid), renderTopLevelIcon: false)
		];

		private readonly List<ExplorerCommandToolStripMenu> moduleListExplorerCommandMenus = new List<ExplorerCommandToolStripMenu>();
		private ModuleListListItem moduleListContextItem = null;
		private NostalgicToolStripMenuItem contextMenuItemRemove = null;
		private NostalgicToolStripMenuItem contextMenuSortMenu = null;
		private NostalgicToolStripMenuItem contextMenuOtherMenu = null;
		private NostalgicToolStripMenuItem contextMenuItemSetSubSong = null;
		private NostalgicToolStripMenuItem contextMenuItemClearSubSong = null;
		private NostalgicToolStripSeparator contextMenuItemFileSeparator = null;
		private NostalgicToolStripMenuItem contextMenuItemShowInFileExplorer = null;
		private NostalgicToolStripMenuItem contextMenuItemProperties = null;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public MainWindowForm()
		{
			InitializeComponent();
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the form
		///
		/// Called from FormCreatorService
		/// </summary>
		/********************************************************************/
		public void InitializeForm(IApplicationContext applicationContext, IProgressCallbackFactory progressCallbackFactory, MainWindowApiAdapter mainWindowApiAdapter, IPlatformPath platformPath, IModuleDatabase moduleDatabase, IAgentManager agentManager, IPlaylistFactory playlistFactory, ISettingsService settingsService, ModuleSettings moduleSettings, OptionSettings optionSettings, PathSettings pathSettings, SoundSettings soundSettings, ThemeSettings themeSettings, IThemeManager themeManager, IThemeFileService themeFileService, IFormCreatorService formCreatorService, IFileScannerService fileScannerService, IModuleHandlerService moduleHandlerService, IArchiveDetector archiveDetector, ISystemMediaTransportControlsService systemMediaTransportControlsService, ListItemMapper listItemMapper)
		{
			this.applicationContext = applicationContext;
			this.platformPath = platformPath;
			database = moduleDatabase;
			this.agentManager = agentManager;
			this.playlistFactory = playlistFactory;

			userSettings = settingsService.Settings;
			this.moduleSettings = moduleSettings;
			this.optionSettings = optionSettings;
			this.pathSettings = pathSettings;
			this.soundSettings = soundSettings;
			this.formCreatorService = formCreatorService;
			fileScanner = fileScannerService;
			moduleHandler = moduleHandlerService;
			this.archiveDetector = archiveDetector;
			this.systemMediaTransportControlsService = systemMediaTransportControlsService;
			this.listItemMapper = listItemMapper;

			SetTheme(themeManager, themeSettings, themeFileService);

			// Initialize the adapter with the created form
			mainWindowApiAdapter.Initialize(this);

			// Disable escape key closing
			disableEscapeKey = true;

			// Initialize member variables
			playItem = null;
			currentPositionPercent = 0;

			// Initialize and load settings
			InitSettings();

			// Load agents with progress callback from factory
			ILoadProgressCallback loadProgress = progressCallbackFactory.CurrentCallback;
			LoadAgents(loadProgress.UpdateProgress);

			// Initialize module handler
			InitModuleHandler();

			// Initialize main window
			SetupControls();

			// Initialize helper classes
			if ((new DateTime(optionSettings.LastCleanupTime).AddDays(7) < DateTime.Now))
			{
				database.StartCleanup(() =>
				{
					BeginInvoke(() =>
					{
						if (IsFavoriteSongSystemWindowOpen())
							favoriteSongSystemWindow.RefreshWindow();
					});
				});

				optionSettings.LastCleanupTime = DateTime.Now.Ticks;
			}

			SetupHandlers();
		}



		/********************************************************************/
		/// <summary>
		/// Is call if a second instance of the application is started. This
		/// method is called from the first instance and will get the
		/// arguments from the second instance
		/// </summary>
		/********************************************************************/
		public void StartupHandler(string[] arguments)
		{
			if (arguments.Length > 0)
				AddFilesFromStartupHandler(arguments);
		}

		#region WindowFormBase overrides
		/********************************************************************/
		/// <summary>
		/// Return the window settings name
		/// </summary>
		/********************************************************************/
		protected override string WindowSettingsName => "MainWindow";



		/********************************************************************/
		/// <summary>
		/// Return the URL to the help page
		/// </summary>
		/********************************************************************/
		protected override string HelpUrl => "howtouse.html";
		#endregion

		#region IMainWindowApi implementation
		/********************************************************************/
		/// <summary>
		/// Return the form of the main window
		/// </summary>
		/********************************************************************/
		public NostalgicForm Form => this;



		/********************************************************************/
		/// <summary>
		/// Return the extra channel implementation
		/// </summary>
		/********************************************************************/
		public IExtraChannels ExtraChannelsImplementation => this;



		/********************************************************************/
		/// <summary>
		/// Open the help window if not already open
		/// </summary>
		/********************************************************************/
		public void OpenHelpWindow(string newUrl)
		{
			if (IsHelpWindowOpen())
				helpWindow.Activate();
			else
			{
				helpWindow = formCreatorService.GetFormInstance<HelpWindowForm>();
				helpWindow.Disposed += (o, args) => { helpWindow = null; };
				helpWindow.Show();
			}

			helpWindow.Navigate(newUrl);
		}



		/********************************************************************/
		/// <summary>
		/// Will show a question to the user
		/// </summary>
		/********************************************************************/
		public bool ShowQuestion(string question, IWin32Window owner = null)
		{
			using (CustomMessageBox dialog = formCreatorService.GetMessageBox(question, Resources.IDS_MAIN_TITLE, CustomMessageBox.IconType.Question))
			{
				dialog.AddButton(Resources.IDS_BUT_YES, 'y');
				dialog.AddButton(Resources.IDS_BUT_NO, 'n');
				dialog.ShowDialog(owner ?? this);

				return dialog.GetButtonResult('n') == 'y';
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will show an error message to the user
		/// </summary>
		/********************************************************************/
		public void ShowSimpleErrorMessage(string message, IWin32Window owner = null)
		{
			using (CustomMessageBox dialog = formCreatorService.GetMessageBox(message, Resources.IDS_MAIN_TITLE, CustomMessageBox.IconType.Error))
			{
				dialog.AddButton(Resources.IDS_BUT_OK, 'O');
				dialog.ShowDialog(owner ?? this);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will show an error message to the user with options
		/// </summary>
		/********************************************************************/
		public void ShowErrorMessage(string message, ModuleListListItem listItem)
		{
			char response;

			switch (moduleSettings.ModuleError)
			{
				case ModuleSettings.ModuleErrorAction.ShowError:
				{
					using (CustomMessageBox dialog = formCreatorService.GetMessageBox(message, Resources.IDS_MAIN_TITLE, CustomMessageBox.IconType.Error))
					{
						dialog.AddButton(Resources.IDS_BUT_SKIP, 'S');
						dialog.AddButton(Resources.IDS_BUT_SKIPREMOVE, 'r');
						dialog.AddButton(Resources.IDS_BUT_STOP, 'p');
						dialog.ShowDialog(this);
						response = dialog.GetButtonResult('p');
					}

					break;
				}

				case ModuleSettings.ModuleErrorAction.SkipFile:
				default:
				{
					response = 'S';
					break;
				}

				case ModuleSettings.ModuleErrorAction.SkipFileAndRemoveFromList:
				{
					response = 'r';
					break;
				}

				case ModuleSettings.ModuleErrorAction.StopPlaying:
				{
					response = 'p';
					break;
				}
			}

			StopAndFreeModule();

			switch (response)
			{
				// Skip
				case 'S':
				{
					// Get the index of the module that couldn't be loaded
					int index = moduleList.Items.IndexOf(listItem);
					if (index != -1)
					{
						index++;

						// Get the number of items in the list
						int count = moduleList.Items.Count;

						// Deselect the playing flag
						ChangePlayItem(null);

						// Do there exist a "next" module
						if (index < count)
						{
							// Yes, load it
							LoadAndPlayModule(index);
						}
						else
						{
							// No
							if ((count > 1) && (moduleSettings.ModuleListEnd == ModuleSettings.ModuleListEndAction.JumpToStart))
							{
								// Load the first module, but only if it's valid
								// or haven't been loaded before
								ModuleListListItem item = moduleList.Items[0];
								if (!item.HaveTime || (item.HaveTime && item.Duration.TotalMilliseconds != 0))
									LoadAndPlayModule(item);
							}
						}
					}

					break;
				}

				// Skip and remove
				case 'r':
				{
					// Get the index of the module that couldn't be loaded
					int index = moduleList.Items.IndexOf(listItem);
					if (index != -1)
					{
						// Get the number of items in the list - 1
						int count = moduleList.Items.Count - 1;

						// Deselect the playing flag
						ChangePlayItem(null);

						// Remove the module from the list
						moduleList.Items.RemoveAt(index);

						// Update the window
						UpdateControls();

						// Do there exist a "next" module
						if (index < count)
						{
							// Yes, load it
							LoadAndPlayModule(index);
						}
						else
						{
							// No
							if ((count > 1) && (moduleSettings.ModuleListEnd == ModuleSettings.ModuleListEndAction.JumpToStart))
							{
								// Load the first module, but only if it's valid
								// or haven't been loaded before
								ModuleListListItem item = moduleList.Items[0];
								if (!item.HaveTime || (item.HaveTime && item.Duration.TotalMilliseconds != 0))
									LoadAndPlayModule(item);
							}
						}
					}

					break;
				}

				// Stop playing
				case 'p':
				{
					// Deselect the playing flag
					ChangePlayItem(null);
					break;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will add all the given files to the module list
		/// </summary>
		/********************************************************************/
		public void AddFilesToModuleList(string[] files, int startIndex = -1, bool checkForList = false)
		{
			AddFilesToList(files, startIndex, checkForList);
		}



		/********************************************************************/
		/// <summary>
		/// Will add the given module list items to the module list
		/// </summary>
		/********************************************************************/
		public void AddItemsToModuleList(ModuleListListItem[] items, bool clearAndPlay)
		{
			AddItemsToList(items, clearAndPlay);
		}



		/********************************************************************/
		/// <summary>
		/// Will replace the given item with the new list of items
		/// </summary>
		/********************************************************************/
		public void ReplaceItemInModuleList(ModuleListListItem listItem, List<ModuleListListItem> newItems)
		{
			if ((listItem != null) && (newItems.Count > 0))
			{
				// Find index of the item
				int index = moduleList.Items.IndexOf(listItem);
				if (index != -1)
				{
					moduleList.BeginUpdate();

					try
					{
						moduleList.Items.RemoveAt(index);
						moduleList.Items.InsertRange(index, newItems);
					}
					finally
					{
						moduleList.EndUpdate();
					}

					UpdateListCount();
					UpdateListControls();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will remove all the items in the given list from the module list
		/// </summary>
		/********************************************************************/
		public void RemoveItemsFromModuleList(List<ModuleListListItem> items)
		{
			moduleList.BeginUpdate();

			try
			{
				foreach (ModuleListListItem moduleListItem in items)
					moduleList.Items.Remove(moduleListItem);
			}
			finally
			{
				moduleList.EndUpdate();
			}

			UpdateListCount();
			UpdateListControls();
		}



		/********************************************************************/
		/// <summary>
		/// Will update all the items in the given list on the module list
		/// </summary>
		/********************************************************************/
		public void UpdateModuleList(List<ModuleListItemUpdateInfo> items)
		{
			moduleList.BeginUpdate();

			try
			{
				foreach (ModuleListItemUpdateInfo updateInfo in items)
				{
					if (moduleList.Items.Contains(updateInfo.ListItem))
					{
						if (updateInfo.Duration.HasValue)
						{
							TimeSpan prevTime = updateInfo.ListItem.Duration;

							// Change the time on the item
							updateInfo.ListItem.Duration = updateInfo.Duration.Value;

							// Now calculate the new list time
							listTime = listTime - prevTime + updateInfo.Duration.Value;
						}
					}
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}

			UpdateTimes();
		}



		/********************************************************************/
		/// <summary>
		/// Return some information about the current playing file
		/// </summary>
		/********************************************************************/
		public PlaylistFileInfo GetFileInfo()
		{
			return playItem == null ? null : listItemMapper.Convert(playItem);
		}



		/********************************************************************/
		/// <summary>
		/// Will stop the current playing module and free it
		/// </summary>
		/********************************************************************/
		public void StopModule()
		{
			StopAndFreeModule();
		}



		/********************************************************************/
		/// <summary>
		/// Add a single agent to the menu if needed
		/// </summary>
		/********************************************************************/
		public void AddAgentToMenu(AgentInfo agentInfo)
		{
			if (agentInfo.HasSettings)
			{
				// Create the menu item
				NostalgicToolStripMenuItem newMenuItem = new NostalgicToolStripMenuItem(agentInfo.TypeName);
				newMenuItem.Tag = agentInfo;
				newMenuItem.Click += Menu_Window_AgentSettings_Click;

				// Find the right place in the menu to insert the agent
				int insertPos = 0;

				foreach (NostalgicToolStripMenuItem menuItem in agentSettingsMenuItem.DropDownItems)
				{
					if (agentInfo.TypeName.CompareTo(menuItem.Text) < 0)
						break;

					insertPos++;
				}

				agentSettingsMenuItem.DropDownItems.Insert(insertPos, newMenuItem);
			}

			if (agentInfo.HasDisplay)
			{
				// Create the menu item
				NostalgicToolStripMenuItem newMenuItem = new NostalgicToolStripMenuItem(agentInfo.TypeName);
				newMenuItem.Tag = agentInfo;
				newMenuItem.Click += Menu_Window_AgentDisplay_Click;

				// Find the right place in the menu to insert the agent
				int insertPos = 0;

				foreach (NostalgicToolStripMenuItem menuItem in agentShowMenuItem.DropDownItems)
				{
					if (agentInfo.TypeName.CompareTo(menuItem.Text) < 0)
						break;

					insertPos++;
				}

				agentShowMenuItem.DropDownItems.Insert(insertPos, newMenuItem);
			}

			// Hide/show different menu items
			agentSettingsMenuItem.Visible = agentSettingsMenuItem.DropDownItems.Count > 0;
			agentShowMenuItem.Visible = agentShowMenuItem.DropDownItems.Count > 0;
			agentSettingsSeparatorMenuItem.Visible = agentSettingsMenuItem.DropDownItems.Count > 0 || agentShowMenuItem.DropDownItems.Count > 0;
		}



		/********************************************************************/
		/// <summary>
		/// Remove a single agent from the menu if needed
		/// </summary>
		/********************************************************************/
		public void RemoveAgentFromMenu(AgentInfo agentInfo)
		{
			if (agentInfo.HasSettings)
			{
				// Find the agent menu
				for (int i = agentSettingsMenuItem.DropDownItems.Count - 1; i >= 0; i--)
				{
					if (((AgentInfo)agentSettingsMenuItem.DropDownItems[i].Tag).TypeId == agentInfo.TypeId)
					{
						// Found it, so remove it
						agentSettingsMenuItem.DropDownItems.RemoveAt(i);
						break;
					}
				}
			}

			if (agentInfo.HasDisplay)
			{
				// Find the agent menu
				for (int i = agentShowMenuItem.DropDownItems.Count - 1; i >= 0; i--)
				{
					if (((AgentInfo)agentShowMenuItem.DropDownItems[i].Tag).TypeId == agentInfo.TypeId)
					{
						// Found it, so remove it
						agentShowMenuItem.DropDownItems.RemoveAt(i);
						break;
					}
				}
			}

			// Hide/show different menu items
			agentSettingsMenuItem.Visible = agentSettingsMenuItem.DropDownItems.Count > 0;
			agentShowMenuItem.Visible = agentShowMenuItem.DropDownItems.Count > 0;
			agentSettingsSeparatorMenuItem.Visible = agentSettingsMenuItem.DropDownItems.Count > 0 || agentShowMenuItem.DropDownItems.Count > 0;
		}



		/********************************************************************/
		/// <summary>
		/// Will open/activate a settings window for the given agent
		/// </summary>
		/********************************************************************/
		public void OpenAgentSettingsWindow(AgentInfo agentInfo)
		{
			lock (openAgentSettings)
			{
				if (openAgentSettings.TryGetValue(agentInfo.TypeId, out AgentSettingsWindowForm agentSettingsWindow))
				{
					if (agentSettingsWindow.WindowState == FormWindowState.Minimized)
						agentSettingsWindow.WindowState = FormWindowState.Normal;

					agentSettingsWindow.Activate();
				}
				else
				{
					agentSettingsWindow = formCreatorService.GetFormInstance<AgentSettingsWindowForm>(agentInfo);
					agentSettingsWindow.Disposed += (o, args) => { openAgentSettings.Remove(agentInfo.TypeId); };
					agentSettingsWindow.Show();

					openAgentSettings[agentInfo.TypeId] = agentSettingsWindow;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will close a settings window for the given agent
		/// </summary>
		/********************************************************************/
		public void CloseAgentSettingsWindow(AgentInfo agentInfo)
		{
			lock (openAgentSettings)
			{
				if (openAgentSettings.TryGetValue(agentInfo.TypeId, out AgentSettingsWindowForm agentSettingsWindow))
				{
					agentSettingsWindow.Close();

					openAgentSettings.Remove(agentInfo.TypeId);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will open/activate a display window for the given agent
		/// </summary>
		/********************************************************************/
		public void OpenAgentDisplayWindow(AgentInfo agentInfo)
		{
			lock (openAgentDisplays)
			{
				if (openAgentDisplays.TryGetValue(agentInfo.TypeId, out AgentDisplayWindowForm agentDisplayWindow))
				{
					if (agentDisplayWindow.WindowState == FormWindowState.Minimized)
						agentDisplayWindow.WindowState = FormWindowState.Normal;

					agentDisplayWindow.Activate();
				}
				else
				{
					agentDisplayWindow = formCreatorService.GetFormInstance<AgentDisplayWindowForm>(agentInfo);
					agentDisplayWindow.Disposed += (o, args) => { openAgentDisplays.Remove(agentInfo.TypeId); };
					agentDisplayWindow.Show();

					openAgentDisplays[agentInfo.TypeId] = agentDisplayWindow;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will close a display window for the given agent
		/// </summary>
		/********************************************************************/
		public void CloseAgentDisplayWindow(AgentInfo agentInfo)
		{
			lock (openAgentDisplays)
			{
				if (openAgentDisplays.TryGetValue(agentInfo.TypeId, out AgentDisplayWindowForm agentDisplayWindow))
				{
					agentDisplayWindow.Close();

					openAgentDisplays.Remove(agentInfo.TypeId);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Enable/disable user interface settings
		/// </summary>
		/********************************************************************/
		public void EnableUserInterfaceSettings()
		{
			using (new SleepCursor())
			{
				toolTip.Active = optionSettings.ToolTips;

				SetTitle();
				moduleList.EnableListNumber(optionSettings.ShowListNumber);
				moduleList.EnableFullPath(optionSettings.ShowFullPath);

				if (optionSettings.UseDatabase)
				{
					toolTip.SetToolTip(favoritesButton, Resources.IDS_TIP_MAIN_FAVORITES);
					favoritesButton.Enabled = true;
				}
				else
				{
					toolTip.SetToolTip(favoritesButton, Resources.IDS_TIP_MAIN_FAVORITES_DISABLED);
					favoritesButton.Enabled = false;

					if (IsFavoriteSongSystemWindowOpen())
						favoriteSongSystemWindow.Close();
				}

				// Initialize SMTC
				if (optionSettings.UseMediaControls)
					AddMediaControlsHandlers();
				else
					RemoveMediaControlsHandlers();

				// Reload ModLibrary if open and path changed
				if (IsModLibraryWindowOpen())
					modLibraryWindow.ReloadChanges();
			}
		}
		#endregion

		#region IExtraChannels implementation
		/********************************************************************/
		/// <summary>
		/// Do any needed initialization
		/// </summary>
		/********************************************************************/
		public void Initialize()
		{
			playSamplesChannelNumber = 0;
			playSamples = false;
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup
		/// </summary>
		/********************************************************************/
		public void Cleanup()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Play the extra channels
		/// </summary>
		/********************************************************************/
		public bool PlayChannels(IModuleChannel[] channels)
		{
			// Get the sample to play
			if (IsSampleInfoWindowOpen())
			{
				PlaySampleInfo playInfo = sampleInfoWindow.GetNextSampleFromQueue();
				if (playInfo != null)
				{
					if (playInfo.Note < 0)
					{
						// Mute all the channels
						for (int i = 0; i < SampleInfoWindowForm.PolyphonyChannels; i++)
							channels[i].Mute();

						playSamples = false;
					}
					else
					{
						int playChannel;

						// Find the next channel to play in
						if (sampleInfoWindow.IsPolyphonyEnabled)
						{
							playChannel = playSamplesChannelNumber;

							playSamplesChannelNumber++;
							if (playSamplesChannelNumber == SampleInfoWindowForm.PolyphonyChannels)
								playSamplesChannelNumber = 0;
						}
						else
						{
							playChannel = 0;

							// Mute the other channels
							for (int i = 1; i < SampleInfoWindowForm.PolyphonyChannels; i++)
								channels[i].Mute();
						}

						SampleInfo sampleInfo = playInfo.SampleInfo;
						IModuleChannel channel = channels[playChannel];

						// Check the item to see if it's a legal sample
						if (((sampleInfo.Sample != null) || (sampleInfo.MultiOctaveSamples != null)) && (sampleInfo.Length > 0))
						{
							Array sample = sampleInfo.Sample;
							uint startOffset = sampleInfo.SampleStartOffset;
							uint offset = sampleInfo.SampleOffset;
							uint length = sampleInfo.Length;
							uint loopStart = sampleInfo.LoopStart;
							uint loopLength = sampleInfo.LoopLength;

							// Find the frequency to play with
							int note = playInfo.Note;

							if ((sampleInfo.Flags & SampleInfo.SampleFlag.MultiOctave) != 0)
							{
								int octave = note / 12;
								if (octave > 7)
									octave = 7;

								SampleInfo.MultiOctaveInfo octaveInfo = sampleInfo.MultiOctaveSamples[octave];
								note += octaveInfo.NoteAdd;

								sample = octaveInfo.Sample;
								offset = octaveInfo.SampleOffset;

								length = octaveInfo.Length;
								loopStart = octaveInfo.LoopStart;
								loopLength = octaveInfo.LoopLength;
							}

							// Calculate the frequency
							double frequency = sampleInfo.MiddleC;

							if (note < 48)
							{
								for (int i = note; i < 48; i++)
									frequency /= 1.059463094359;
							}
							else
							{
								for (int i = 48; i < note; i++)
									frequency *= 1.059463094359;
							}

							// Find the play flag
							PlaySampleFlag playFlag = PlaySampleFlag.None;

							if ((sampleInfo.Flags & SampleInfo.SampleFlag._16Bit) != 0)
								playFlag |= PlaySampleFlag._16Bit;

							if ((sampleInfo.Flags & SampleInfo.SampleFlag.Stereo) != 0)
								playFlag |= PlaySampleFlag.Stereo;

							// Play it
							channel.PlaySample(-1, sample, startOffset + offset, length, playFlag);

							channel.SetFrequency((uint)frequency);

							ushort vol = sampleInfo.Volume;
							channel.SetVolume(vol == 0 ? (ushort)256 : vol);

							int pan = sampleInfo.Panning;
							channel.SetPanning(pan == -1 ? (ushort)ChannelPanningType.Center : (ushort)pan);

							if ((sampleInfo.Flags & SampleInfo.SampleFlag.Loop) != 0)
								channel.SetLoop(startOffset + loopStart, loopLength, (sampleInfo.Flags & SampleInfo.SampleFlag.PingPong) != 0 ? ChannelLoopType.PingPong : ChannelLoopType.Normal);
						}
						else
						{
							// Mute the channel
							channel.Mute();
						}

						playSamples = true;
					}
				}
			}

			return playSamples;
		}



		/********************************************************************/
		/// <summary>
		/// Return the number of extra channels
		/// </summary>
		/********************************************************************/
		public int ExtraChannels => SampleInfoWindowForm.PolyphonyChannels;
		#endregion

		#region Event handlers
		/********************************************************************/
		/// <summary>
		/// Setup event handlers
		/// </summary>
		/********************************************************************/
		private void SetupHandlers()
		{
			// Form
			Shown += MainWindowForm_Shown;
			Resize += MainWindowForm_Resize;
			FormClosed += MainWindowForm_FormClosed;

			// Module information
			infoBox.Click += InfoGroup_Click;
			infoLabel.Click += InfoGroup_Click;

			equalizerButton.Click += EqualizerButton_Click;
			moduleInfoButton.Click += ModuleInfoButton_Click;

			// Module list
			moduleList.SelectedIndexChanged += ModuleListControl_SelectedIndexChanged;
			moduleList.MouseDoubleClick += ModuleListControl_MouseDoubleClick;
			moduleList.MouseDown += ModuleListControl_MouseDown;
			moduleList.KeyPress += ModuleListControl_KeyPress;
			moduleList.DragDrop += ModuleListControl_DragDrop;

			// Search popup
			searchPopupControl.ItemSelected += SearchPopup_ItemSelected;
			searchPopupControl.SearchCancelled += SearchPopup_SearchCancelled;
			searchPopupControl.Leave += SearchPopupControl_Leave;

			// Volume
			muteCheckButton.CheckedChanged += MuteCheckButton_CheckedChanged;
			masterVolumeTrackBar.ValueChanged += MasterVolumeTrackBar_ValueChanged;

			// List controls
			addModuleButton.Click += AddModuleButton_Click;
			removeModuleButton.Click += RemoveModuleButton_Click;
			swapModulesButton.Click += SwapModulesButton_Click;
			sortModulesButton.Click += SortModulesButton_Click;
			moveModulesUpButton.Click += MoveModulesUpButton_Click;
			moveModulesDownButton.Click += MoveModulesDownButton_Click;
			listButton.Click += ListButton_Click;
			diskButton.Click += DiskButton_Click;

			// Position slider
			positionTrackBar.MouseDown += PositionTrackBar_MouseDown;
			positionTrackBar.MouseUp += PositionTrackBar_MouseUp;
			positionTrackBar.ValueChanged += PositionTrackBar_ValueChanged;

			// Tape deck
			playButton.Click += PlayButton_Click;
			pauseCheckButton.CheckedChanged += PauseCheckButton_CheckedChanged;
			ejectButton.Click += EjectButton_Click;

			fastRewindButton.Click += FastRewindButton_Click;
			fastForwardButton.Click += FastForwardButton_Click;

			previousSongButton.Click += PreviousSongButton_Click;
			nextSongButton.Click += NextSongButton_Click;

			previousModuleButton.Click += PreviousModuleButton_Click;
			nextModuleButton.Click += NextModuleButton_Click;

			// Functions group
			favoritesButton.Click += FavoritesButton_Click;
			sampleInfoButton.Click += SampleInfoButton_Click;

			// Never ending
			neverEndingTimer.Tick += NeverEndingTimer_Tick;

			// Module handler
			moduleHandler.ClockUpdated += ModuleHandler_ClockUpdated;
			moduleHandler.PositionChanged += ModuleHandler_PositionChanged;
			moduleHandler.SubSongChanged += ModuleHandler_SubSongChanged;
			moduleHandler.EndReached += ModuleHandler_EndReached;
			moduleHandler.ModuleInfoChanged += ModuleHandler_ModuleInfoChanged;
			moduleHandler.PlayerFailed += ModuleHandler_PlayerFailed;
		}



		/********************************************************************/
		/// <summary>
		/// Add media controls handlers
		/// </summary>
		/********************************************************************/
		private void AddMediaControlsHandlers()
		{
			if (mediaControlsInitialized)
				return;

			systemMediaTransportControlsService.Initialize(Handle);

			systemMediaTransportControlsService.PlayRequested += SmtcService_PlayRequested;
			systemMediaTransportControlsService.PauseRequested += SmtcService_PauseRequested;
			systemMediaTransportControlsService.StopRequested += SmtcService_StopRequested;
			systemMediaTransportControlsService.NextRequested += SmtcService_NextRequested;
			systemMediaTransportControlsService.PreviousRequested += SmtcService_PreviousRequested;

			mediaControlsInitialized = true;

			// If a module is already playing, show it right away
			if (moduleHandler.IsModuleLoaded && (playItem != null))
			{
				systemMediaTransportControlsService.UpdateMetadata(playItem, moduleHandler.StaticModuleInformation,
					moduleHandler.PlayingModuleInformation.CurrentSong + 1,
					moduleHandler.StaticModuleInformation.MaxSongNumber);
				systemMediaTransportControlsService.UpdatePlaybackStatus(pauseCheckButton.Checked ? global::Windows.Media.MediaPlaybackStatus.Paused : global::Windows.Media.MediaPlaybackStatus.Playing);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Remove media controls handlers
		/// </summary>
		/********************************************************************/
		private void RemoveMediaControlsHandlers()
		{
			if (!mediaControlsInitialized)
				return;

			systemMediaTransportControlsService.PlayRequested -= SmtcService_PlayRequested;
			systemMediaTransportControlsService.PauseRequested -= SmtcService_PauseRequested;
			systemMediaTransportControlsService.StopRequested -= SmtcService_StopRequested;
			systemMediaTransportControlsService.NextRequested -= SmtcService_NextRequested;
			systemMediaTransportControlsService.PreviousRequested -= SmtcService_PreviousRequested;

			systemMediaTransportControlsService.Shutdown();

			mediaControlsInitialized = false;
		}

		#region Keyboard shortcuts
		/********************************************************************/
		/// <summary>
		/// Is called when a key is pressed in the main window
		/// </summary>
		/********************************************************************/
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			// If search popup is visible, don't process shortcuts
			if (searchPopupControl.Visible)
				return base.ProcessCmdKey(ref msg, keyData);

			// Check for different keyboard shortcuts
			Keys modifiers = keyData & Keys.Modifiers;
			Keys key = keyData & Keys.KeyCode;

			if (modifiers == Keys.None)
			{
				// Keys without any modifiers
				switch (key)
				{
					// F12 - Play a random module
					case Keys.F12:
					{
						int total = moduleList.Items.Count;

						// Do only continue if we have more than one
						// module in the list
						if (total > 1)
						{
							// Find a random module until we found
							// one that is not the playing one
							int playingIndex = playItem == null ? -1 : moduleList.Items.IndexOf(playItem);
							int index;

							do
							{
								index = RandomGenerator.GetRandomNumber(total);
							}
							while ((index == playingIndex) || randomList.Contains(index));

							// Free any playing module
							StopAndFreeModule();

							// Now load the module
							LoadAndPlayModule(index);
						}

						return true;
					}

					// Delete - Eject
					case Keys.Delete:
					{
						ejectButton.PerformClick();
						return true;
					}

					// Insert - Play
					case Keys.Insert:
					{
						playButton.PerformClick();
						return true;
					}

					// Space - Pause
					case Keys.Space:
					{
						pauseCheckButton.PerformClick();
						return true;
					}

					// Left arrow - Rewind
					case Keys.Left:
					{
						fastRewindButton.PerformClick();
						return true;
					}

					// Right arrow - Fast forward
					case Keys.Right:
					{
						fastForwardButton.PerformClick();
						return true;
					}

					// Backspace - Module loop
					case Keys.Back:
					{
						loopCheckButton.PerformClick();
						return true;
					}

					// Sub-song 1
					case Keys.D1:
					case Keys.NumPad1:
					{
						SwitchSubSong(0);
						return true;
					}

					// Sub-song 2
					case Keys.D2:
					case Keys.NumPad2:
					{
						SwitchSubSong(1);
						return true;
					}

					// Sub-song 3
					case Keys.D3:
					case Keys.NumPad3:
					{
						SwitchSubSong(2);
						return true;
					}

					// Sub-song 4
					case Keys.D4:
					case Keys.NumPad4:
					{
						SwitchSubSong(3);
						return true;
					}

					// Sub-song 5
					case Keys.D5:
					case Keys.NumPad5:
					{
						SwitchSubSong(4);
						return true;
					}

					// Sub-song 6
					case Keys.D6:
					case Keys.NumPad6:
					{
						SwitchSubSong(5);
						return true;
					}

					// Sub-song 7
					case Keys.D7:
					case Keys.NumPad7:
					{
						SwitchSubSong(6);
						return true;
					}

					// Sub-song 8
					case Keys.D8:
					case Keys.NumPad8:
					{
						SwitchSubSong(7);
						return true;
					}

					// Sub-song 9
					case Keys.D9:
					case Keys.NumPad9:
					{
						SwitchSubSong(8);
						return true;
					}

					// Sub-song 10
					case Keys.D0:
					case Keys.NumPad0:
					{
						SwitchSubSong(9);
						return true;
					}

					// Add 10 to the sub-song selector
					case Keys.Oemplus:
					case Keys.Add:
					{
						if (playItem != null)
						{
							int maxSong = moduleHandler.StaticModuleInformation.MaxSongNumber;

							// Check for out of bounds
							if ((subSongMultiply + 10) < maxSong)
								subSongMultiply += 10;
						}

						return true;
					}

					// Subtract 10 from the sub-song selector
					case Keys.OemMinus:
					case Keys.Subtract:
					{
						if (playItem != null)
						{
							// Check for out of bounds
							if (subSongMultiply != 0)
								subSongMultiply -= 10;
						}

						return true;
					}
				}
			}
			else if (modifiers == Keys.Shift)
			{
				// Keys with shift pressed down
				switch (key)
				{
					// Space - Mute
					case Keys.Space:
					{
						muteCheckButton.PerformClick();
						return true;
					}

					// Left arrow - Load previous module
					case Keys.Left:
					{
						if (moduleList.Items.Count > 1)
							previousModuleButton.PerformClick();

						return true;
					}

					// Right arrow - Fast forward
					case Keys.Right:
					{
						if (moduleList.Items.Count > 1)
							nextModuleButton.PerformClick();

						return true;
					}
				}
			}

			return base.ProcessCmdKey(ref msg, keyData);
		}
		#endregion

		#region Form events
		/********************************************************************/
		/// <summary>
		/// Is called when the form is shown for the first time
		/// </summary>
		/********************************************************************/
		private void MainWindowForm_Shown(object sender, EventArgs e)
		{
			// Create other windows
			CreateWindows();

			// Check if this is a new version of the application
			string versionFile = Path.Combine(platformPath.SettingsPath, "CurrentVersion.txt");

			string currentVersion = Env.CurrentVersion;

			if (File.Exists(versionFile))
			{
				string previousVersion = File.ReadAllText(versionFile);
				if (previousVersion != currentVersion)
				{
					using (NewVersionWindowForm dialog = formCreatorService.GetFormInstance<NewVersionWindowForm>())
					{
						dialog.BuildHistoryList(previousVersion, currentVersion);
						dialog.ShowDialog(this);
					}

					File.WriteAllText(versionFile, currentVersion);
				}
			}
			else
				File.WriteAllText(versionFile, currentVersion);

			RetrieveStartupFiles();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the window is resize. Used to detect if minimized
		/// </summary>
		/********************************************************************/
		private void MainWindowForm_Resize(object sender, EventArgs e)
		{
			if (WindowState == FormWindowState.Minimized)
			{
				if (IsAboutWindowOpen())
					aboutWindow.Close();

				// Minimize all windows
				foreach (IWindowForm window in GetAllOpenedWindows())
				{
					window.UpdateWindowSettings();
					window.WindowState = FormWindowState.Minimized;
				}
			}
			else if (WindowState == FormWindowState.Normal)
			{
				// Open all windows
				foreach (IWindowForm window in GetAllOpenedWindows())
					window.WindowState = FormWindowState.Normal;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the window is closed
		/// </summary>
		/********************************************************************/
		private void MainWindowForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			using (new SleepCursor())
			{
				// Dispose the module list explorer command menus
				DisposeModuleListExplorerCommandMenus();

				// Remember list/module properties
				int rememberSelected, rememberPosition, rememberSong;

				if (moduleHandler.IsModuleLoaded)
				{
					rememberSelected = moduleList.Items.IndexOf(playItem);
					rememberPosition = moduleHandler.PlayingModuleInformation.SongPosition;
					rememberSong = moduleHandler.PlayingModuleInformation.CurrentSong;
				}
				else
				{
					rememberSelected = -1;
					rememberPosition = -1;
					rememberSong = -1;
				}

				// Stop any playing modules
				StopAndFreeModule();
				moduleHandler.FreeAllModules();

				// Dispose SMTC
				systemMediaTransportControlsService.Dispose();
				systemMediaTransportControlsService = null;

				// Close all windows
				CloseWindows();

				// Remember the module list
				RememberModuleList(rememberSelected, rememberPosition, rememberSong);

				// Save or delete the database
				SaveDatabase();
			}
		}
		#endregion

		#region SMTC events
		/********************************************************************/
		/// <summary>
		/// Handle play request from SMTC
		/// </summary>
		/********************************************************************/
		private void SmtcService_PlayRequested(object sender, EventArgs e)
		{
			BeginInvoke(() =>
			{
				if (pauseCheckButton.Checked)
					pauseCheckButton.PerformClick();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle pause request from SMTC
		/// </summary>
		/********************************************************************/
		private void SmtcService_PauseRequested(object sender, EventArgs e)
		{
			BeginInvoke(() =>
			{
				if (!pauseCheckButton.Checked)
					pauseCheckButton.PerformClick();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle stop request from SMTC
		/// </summary>
		/********************************************************************/
		private void SmtcService_StopRequested(object sender, EventArgs e)
		{
			BeginInvoke(() =>
			{
				ejectButton.PerformClick();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle next request from SMTC
		/// </summary>
		/********************************************************************/
		private void SmtcService_NextRequested(object sender, EventArgs e)
		{
			BeginInvoke(() =>
			{
				if (nextSongButton.Enabled)
					nextSongButton.PerformClick();
				else if (moduleList.Items.Count > 1)
					nextModuleButton.PerformClick();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle previous request from SMTC
		/// </summary>
		/********************************************************************/
		private void SmtcService_PreviousRequested(object sender, EventArgs e)
		{
			BeginInvoke(() =>
			{
				if (previousSongButton.Enabled)
					previousSongButton.PerformClick();
				else if (moduleList.Items.Count > 1)
					previousModuleButton.PerformClick();
			});
		}
		#endregion

		#region Menu events

		#region File menu
		/********************************************************************/
		/// <summary>
		/// User selected to open the URL dialog
		/// </summary>
		/********************************************************************/
		private void Menu_File_OpenUrl_Click(object sender, EventArgs e)
		{
			using (OpenUrlWindowForm dialog = formCreatorService.GetFormInstance<OpenUrlWindowForm>())
			{
				DialogResult result = dialog.ShowDialog(this);
				if ((result != DialogResult.Cancel) && (!string.IsNullOrEmpty(dialog.GetUrl())))
				{
					using (new SleepCursor())
					{
						ModuleListListItem listItem = new ModuleListListItem(new UrlModuleListItem(dialog.GetName(), dialog.GetUrl()));
						AddItemsToList([ listItem ], result == DialogResult.OK);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// User selected to exit the application
		/// </summary>
		/********************************************************************/
		private void Menu_File_Exit_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		#endregion

		#region Window menu
		/********************************************************************/
		/// <summary>
		/// User selected the settings menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Window_Settings_Click(object sender, EventArgs e)
		{
			if (IsSettingsWindowOpen())
				settingsWindow.Activate();
			else
			{
				settingsWindow = formCreatorService.GetFormInstance<SettingsWindowForm>();
				settingsWindow.Disposed += (o, args) => { settingsWindow = null; };
				settingsWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// User selected the Reset position menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Window_ResetPositions_Click(object sender, EventArgs e)
		{
			if (ShowQuestion(Resources.IDS_MAIN_RESET_POSITIONS))
			{
				foreach (WindowFormBase window in GetAllOpenedWindows())
					window.LoadWindowSettings();

				LoadWindowSettings();
			}
		}



		/********************************************************************/
		/// <summary>
		/// User selected the Audius menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Window_Audius_Click(object sender, EventArgs e)
		{
			if (IsAudiusWindowOpen())
			{
				if (audiusWindow.WindowState == FormWindowState.Minimized)
					audiusWindow.WindowState = FormWindowState.Normal;

				audiusWindow.Activate();
			}
			else
			{
				audiusWindow = formCreatorService.GetFormInstance<AudiusWindowForm>();
				audiusWindow.Disposed += (o, args) => { audiusWindow = null; };
				audiusWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// User selected the Module Library menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Window_ModLibrary_Click(object sender, EventArgs e)
		{
			if (IsModLibraryWindowOpen())
			{
				if (modLibraryWindow.WindowState == FormWindowState.Minimized)
					modLibraryWindow.WindowState = FormWindowState.Normal;

				modLibraryWindow.Activate();
			}
			else
			{
				modLibraryWindow = formCreatorService.GetFormInstance<ModLibraryWindowForm>();
				modLibraryWindow.Disposed += (o, args) => { modLibraryWindow = null; };
				modLibraryWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// User selected one of the agent settings menu items
		/// </summary>
		/********************************************************************/
		private void Menu_Window_AgentSettings_Click(object sender, EventArgs e)
		{
			AgentInfo agentInfo = (AgentInfo)((NostalgicToolStripMenuItem)sender).Tag;
			OpenAgentSettingsWindow(agentInfo);
		}



		/********************************************************************/
		/// <summary>
		/// User selected one of the agent display menu items
		/// </summary>
		/********************************************************************/
		private void Menu_Window_AgentDisplay_Click(object sender, EventArgs e)
		{
			AgentInfo agentInfo = (AgentInfo)((NostalgicToolStripMenuItem)sender).Tag;
			OpenAgentDisplayWindow(agentInfo);
		}
		#endregion

		#region Help menu
		/********************************************************************/
		/// <summary>
		/// User selected the help menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Help_Help_Click(object sender, EventArgs e)
		{
			OpenHelpWindow("index.html");
		}



		/********************************************************************/
		/// <summary>
		/// User selected the about menu item
		/// </summary>
		/********************************************************************/
		private void Menu_Help_About_Click(object sender, EventArgs e)
		{
			if (IsAboutWindowOpen())
				aboutWindow.Activate();
			else
			{
				aboutWindow = formCreatorService.GetFormInstance<AboutWindowForm>();
				aboutWindow.Disposed += (o, args) => { aboutWindow = null; };
				aboutWindow.Show();
			}
		}
		#endregion

		#endregion

		#region Module information events
		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the module information
		/// </summary>
		/********************************************************************/
		private void InfoGroup_Click(object sender, EventArgs e)
		{
			// Switch between the time formats
			if (timeFormat == MainWindowSettings.TimeFormat.Elapsed)
				timeFormat = MainWindowSettings.TimeFormat.Remaining;
			else
				timeFormat = MainWindowSettings.TimeFormat.Elapsed;

			// Show it to the user
			PrintInfo();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the module information button
		/// </summary>
		/********************************************************************/
		private void ModuleInfoButton_Click(object sender, EventArgs e)
		{
			if (IsModuleInfoWindowOpen())
			{
				if (moduleInfoWindow.WindowState == FormWindowState.Minimized)
					moduleInfoWindow.WindowState = FormWindowState.Normal;

				moduleInfoWindow.Activate();
			}
			else
			{
				moduleInfoWindow = formCreatorService.GetFormInstance<ModuleInfoWindowForm>();
				moduleInfoWindow.Disposed += (o, args) => { moduleInfoWindow = null; };
				moduleInfoWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called every time the clock is updated
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_ClockUpdated(object sender, ClockUpdatedEventArgs e)
		{
			BeginInvoke(() =>
			{
				if (playItem != null)
				{
					// Set the time offset
					timeOccurred = e.Time;

					// When never ending timeout is on, the slider tracks the
					// elapsed time instead of the song position. Skip while
					// the user is dragging so the thumb follows the mouse
					if (!userInteractingWithTrackBar && moduleHandler.IsModuleLoaded && (moduleHandler.PlayingModuleInformation.SongLength == 0) && neverEndingStarted)
					{
						int percent = Math.Min((int)(timeOccurred.TotalMilliseconds * 100 / neverEndingTimeout.TotalMilliseconds), 100);
						SetTrackBarValueFromPlayer(percent);
					}

					// Print the module information
					PrintInfo();
				}
			});
		}



		/********************************************************************/
		/// <summary>
		/// Is called every time the player changed position
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_PositionChanged(object sender, EventArgs e)
		{
			HandlePositionChanged();
		}



		/********************************************************************/
		/// <summary>
		/// Is called every time the player changed sub-song
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_SubSongChanged(object sender, SubSongChangedEventArgs e)
		{
			HandleSubSongChanged();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the player has reached the end
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_EndReached(object sender, EventArgs e)
		{
			HandleEndReached();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the player change some of the module information
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_ModuleInfoChanged(object sender, ModuleInfoChangedEventArgs e)
		{
			BeginInvoke(() =>
			{
				if (IsModuleInfoWindowOpen())
					moduleInfoWindow.UpdateWindow(e.Line, e.Value);
			});
		}



		/********************************************************************/
		/// <summary>
		/// Is called if the player fails while playing
		/// </summary>
		/********************************************************************/
		private void ModuleHandler_PlayerFailed(object sender, PlayerFailedEventArgs e)
		{
			BeginInvoke(() =>
			{
				ModuleListListItem listItem = playItem;
				if (listItem != null)
				{
					string playerName = moduleHandler.StaticModuleInformation.PlayerAgentInfo.AgentName;

					StopAndFreeModule();
					moduleHandler.CloseOutputAgent();

					ShowErrorMessage(string.Format(Resources.IDS_ERR_PLAYER_FAILED, playerName, e.ErrorMessage), listItem);
				}
				else
					moduleHandler.CloseOutputAgent();
			});
		}
		#endregion

		#region Module list events
		/********************************************************************/
		/// <summary>
		/// The user changed the selection of the modules
		/// </summary>
		/********************************************************************/
		private void ModuleListControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			// Update the time and count controls
			UpdateTimes();
			UpdateListCount();

			// Update the list controls
			UpdateListControls();
		}



		/********************************************************************/
		/// <summary>
		/// The user double-clicked in the module list box
		/// </summary>
		/********************************************************************/
		private void ModuleListControl_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			// Find out, if an item has been clicked and which one
			int index = moduleList.IndexFromPoint(e.Location);
			if (index != -1)
			{
				// Stop playing any modules
				StopAndFreeModule();

				// Load and play the selected module
				LoadAndPlayModule(index);
			}
		}



		/********************************************************************/
		/// <summary>
		/// User clicked a mouse button in the module list box.
		/// If it is the right mouse button, show the context menu
		/// </summary>
		/********************************************************************/
		private void ModuleListControl_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button != MouseButtons.Right)
				return;

			int index = moduleList.IndexFromPoint(e.Location);

			moduleListContextItem = index != -1 ? moduleList.Items[index] : null;

			if ((index != -1) && !moduleList.SelectedIndexes.Contains(index))
				moduleList.SelectedIndex = index;

			moduleListContextMenu.Show(moduleList, e.Location);
		}



		/********************************************************************/
		/// <summary>
		/// User clicked on a key in the module list box
		/// </summary>
		/********************************************************************/
		private void ModuleListControl_KeyPress(object sender, KeyPressEventArgs e)
		{
			// If search popup is visible, don't process
			if (searchPopupControl.Visible)
				return;

			// Enter - Load the selected module
			if (e.KeyChar == '\r')
			{
				if (moduleList.SelectedItem != null)
				{
					// Stop playing any modules
					StopAndFreeModule();

					// Load and play the selected module
					LoadAndPlayModule(moduleList.SelectedItem);
				}
			}
			// Open search popup for letters and wildcards (digits are used for sub-song selection)
			else if (char.IsLetter(e.KeyChar) || e.KeyChar == '*' || e.KeyChar == '?')
			{
				OpenSearchPopup(e.KeyChar.ToString());
				e.Handled = true;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the drop ends
		/// </summary>
		/********************************************************************/
		private void ModuleListControl_DragDrop(object sender, DragEventArgs e)
		{
			using (new SleepCursor())
			{
				NostalgicModuleList.DragDropInformation dropInfo = moduleList.GetLatestDragAndDropInformation(e);

				switch (dropInfo.Type)
				{
					case NostalgicModuleList.DragDropType.List:
					{
						// Free any extra loaded modules
						moduleHandler.FreeExtraModules();
						break;
					}

					case NostalgicModuleList.DragDropType.File:
					{
						int jumpNumber = -1;

						// File or directory dragged from File Explorer
						string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

						switch (dropInfo.DropType)
						{
							case NostalgicModuleList.FileDropType.Append:
							{
								jumpNumber = moduleList.Items.Count;

								AddFilesToList(files, checkForList: true);
								break;
							}

							case NostalgicModuleList.FileDropType.ClearAndAdd:
							{
								StopAndFreeModule();
								EmptyList();

								AddFilesToList(files, checkForList: true);

								LoadAndPlayModule(0);
								break;
							}

							case NostalgicModuleList.FileDropType.Insert:
							{
								jumpNumber = dropInfo.IndexOfItemUnderMouseToDrop == -1 ? 0 : dropInfo.IndexOfItemUnderMouseToDrop;
								AddFilesToList(files, dropInfo.IndexOfItemUnderMouseToDrop, true);

								// Free any extra loaded modules
								moduleHandler.FreeExtraModules();
								break;
							}
						}

						if ((jumpNumber != -1) && optionSettings.AddJump)
						{
							// Stop playing any modules and load the first added one
							StopAndFreeModule();
							LoadAndPlayModule(jumpNumber);
						}

						break;
					}
				}
			}
		}
		#endregion

		#region Volume events
		/********************************************************************/
		/// <summary>
		/// The user has changed the mute status
		/// </summary>
		/********************************************************************/
		private void MuteCheckButton_CheckedChanged(object sender, EventArgs e)
		{
			moduleHandler.SetMuteStatus(muteCheckButton.Checked);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the master volume has changed
		/// </summary>
		/********************************************************************/
		private void MasterVolumeTrackBar_ValueChanged(object sender, EventArgs e)
		{
			moduleHandler.SetVolume(masterVolumeTrackBar.Value);
		}
		#endregion

		#region List controls events
		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the add module button
		/// </summary>
		/********************************************************************/
		private void AddModuleButton_Click(object sender, EventArgs e)
		{
			// Show the menu
			addContextMenu.Show(addModuleButton);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the remove module button
		/// </summary>
		/********************************************************************/
		private void RemoveModuleButton_Click(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				RemoveSelectedItems();

				// Update the controls
				UpdateControls();

				// Free any extra loaded modules
				moduleHandler.FreeExtraModules();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the swap modules button
		/// </summary>
		/********************************************************************/
		private void SwapModulesButton_Click(object sender, EventArgs e)
		{
			int index1 = moduleList.SelectedIndexes[0];
			int index2 = moduleList.SelectedIndexes[1];

			moduleList.BeginUpdate();

			try
			{
				// Swap the items
				ModuleListListItem item1 = moduleList.Items[index1];
				ModuleListListItem item2 = moduleList.Items[index2];

				moduleList.Items.RemoveAt(index1);
				moduleList.Items.Insert(index1, item2);

				moduleList.Items.RemoveAt(index2);
				moduleList.Items.Insert(index2, item1);

				// Keep the selection
				moduleList.SetSelected(index1, true);
				moduleList.SetSelected(index2, true);
			}
			finally
			{
				moduleList.EndUpdate();
			}

			// Free any extra loaded modules
			moduleHandler.FreeExtraModules();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the sort modules button
		/// </summary>
		/********************************************************************/
		private void SortModulesButton_Click(object sender, EventArgs e)
		{
			// Show the menu
			sortContextMenu.Show(sortModulesButton);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the move up button
		/// </summary>
		/********************************************************************/
		private void MoveModulesUpButton_Click(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				// Get the keyboard modifiers
				Keys modifiers = ModifierKeys;

				// Move the items
				if ((modifiers & Keys.Shift) != 0)
					MoveSelectedItemsToTop();
				else
					MoveSelectedItemsUp();

				// Free any extra loaded modules
				moduleHandler.FreeExtraModules();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the move down button
		/// </summary>
		/********************************************************************/
		private void MoveModulesDownButton_Click(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				// Get the keyboard modifiers
				Keys modifiers = ModifierKeys;

				// Move the items
				if ((modifiers & Keys.Shift) != 0)
					MoveSelectedItemsToBottom();
				else
					MoveSelectedItemsDown();

				// Free any extra loaded modules
				moduleHandler.FreeExtraModules();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the list button
		/// </summary>
		/********************************************************************/
		private void ListButton_Click(object sender, EventArgs e)
		{
			// Show the menu
			listContextMenu.Show(listButton);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the disk button
		/// </summary>
		/********************************************************************/
		private void DiskButton_Click(object sender, EventArgs e)
		{
			// Show the menu
			diskContextMenu.Show(diskButton);
		}

		#region Add menu events
		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the add files menu item
		/// </summary>
		/********************************************************************/
		private void AddMenu_Files(object sender, EventArgs e)
		{
			if (ShowModuleFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					int jumpNumber;

					// Get the selected item
					int selected = moduleList.SelectedIndex;
					if (selected < 0)
					{
						selected = -1;
						jumpNumber = moduleList.Items.Count;
					}
					else
						jumpNumber = selected;

					// Add all the files in the module list
					AddFilesToList(moduleFileDialog.FileNames, selected);

					// Free any extra loaded modules
					moduleHandler.FreeExtraModules();

					// Should we load the first added module?
					if (optionSettings.AddJump)
					{
						// Stop playing any modules and load the first added one
						StopAndFreeModule();
						LoadAndPlayModule(jumpNumber);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the add directory menu item
		/// </summary>
		/********************************************************************/
		private void AddMenu_Directory(object sender, EventArgs e)
		{
			if (ShowModuleDirectoryDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					int jumpNumber;

					// Get the selected item
					int selected = moduleList.SelectedIndex;
					if (selected < 0)
					{
						selected = -1;
						jumpNumber = moduleList.Items.Count;
					}
					else
						jumpNumber = selected;

					// Add all the files in the module list
					AddFilesToList(new[] { moduleDirectoryDialog.SelectedPath }, selected);

					// Free any extra loaded modules
					moduleHandler.FreeExtraModules();

					// Should we load the first added module?
					if (optionSettings.AddJump)
					{
						// Stop playing any modules and load the first added one
						StopAndFreeModule();
						LoadAndPlayModule(jumpNumber);
					}
				}
			}
		}
		#endregion

		#region Sort menu events
		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the A-Z menu item
		/// </summary>
		/********************************************************************/
		private void SortMenu_AZ(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				moduleList.BeginUpdate();

				try
				{
					ModuleListListItem[] newList = moduleList.Items.OrderBy(i => i).ToArray();

					moduleList.Items.Clear();
					moduleList.Items.AddRange(newList);
				}
				finally
				{
					moduleList.EndUpdate();
				}

				// Free any extra loaded modules
				moduleHandler.FreeExtraModules();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the Z-A menu item
		/// </summary>
		/********************************************************************/
		private void SortMenu_ZA(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				moduleList.BeginUpdate();

				try
				{
					ModuleListListItem[] newList = moduleList.Items.OrderByDescending(i => i).ToArray();

					moduleList.Items.Clear();
					moduleList.Items.AddRange(newList);
				}
				finally
				{
					moduleList.EndUpdate();
				}

				// Free any extra loaded modules
				moduleHandler.FreeExtraModules();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the shuffle menu item
		/// </summary>
		/********************************************************************/
		private void SortMenu_Shuffle(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				ShuffleList();

				// If no module is playing, load the first one
				if (playItem == null)
					LoadAndPlayModule(0);
				else
					moduleHandler.FreeExtraModules();
			}
		}
		#endregion

		#region List menu events
		/********************************************************************/
		/// <summary>
		/// Is called right before the list context menu is opened
		/// </summary>
		/********************************************************************/
		private void ListContextMenu_Opening(object sender, CancelEventArgs e)
		{
			// Get playing flag
			bool isLoaded = moduleHandler.IsModuleLoaded;

			// Enable if a module is playing
			setSubSongMenuItem.Enabled = isLoaded;

			// Enable if a default sub-song has been set on the selected item
			clearSubSongMenuItem.Enabled = moduleList.SelectedItems.Any(x => x.DefaultSubSong.HasValue);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the all menu item
		/// </summary>
		/********************************************************************/
		private void ListMenu_SelectAll(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				moduleList.BeginUpdate();

				try
				{
					moduleList.SetSelectedOnAllItems(true);
				}
				finally
				{
					moduleList.EndUpdate();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the none menu item
		/// </summary>
		/********************************************************************/
		private void ListMenu_SelectNone(object sender, EventArgs e)
		{
			using (new SleepCursor())
			{
				moduleList.BeginUpdate();

				try
				{
					moduleList.SetSelectedOnAllItems(false);
				}
				finally
				{
					moduleList.EndUpdate();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the set default sub-song menu
		/// item
		/// </summary>
		/********************************************************************/
		private void ListMenu_SetDefaultSubSong(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				moduleList.BeginUpdate();

				try
				{
					playItem.DefaultSubSong = moduleHandler.PlayingModuleInformation.CurrentSong;
				}
				finally
				{
					moduleList.EndUpdate();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the clear default sub-song menu
		/// item
		/// </summary>
		/********************************************************************/
		private void ListMenu_ClearDefaultSubSong(object sender, EventArgs e)
		{
			moduleList.BeginUpdate();

			try
			{
				foreach (ModuleListListItem selectedItem in moduleList.SelectedItems)
					selectedItem.DefaultSubSong = null;
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}
		#endregion

		#region Disk menu events
		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the load list menu item
		/// </summary>
		/********************************************************************/
		private void DiskMenu_LoadList(object sender, EventArgs e)
		{
			if (ShowLoadListFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					// Stop and free any modules
					StopAndFreeModule();

					// Clear the module list
					EmptyList();

					// Load the file into the module list
					LoadModuleList(loadListFileDialog.FileName);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the append list menu item
		/// </summary>
		/********************************************************************/
		private void DiskMenu_AppendList(object sender, EventArgs e)
		{
			if (ShowLoadListFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					int jumpNumber;

					// Get the selected item
					int selected = moduleList.SelectedIndex;
					if (selected < 0)
					{
						selected = -1;
						jumpNumber = moduleList.Items.Count;
					}
					else
						jumpNumber = selected;

					// Load the file into the module list
					LoadModuleList(loadListFileDialog.FileName, selected);

					// Free any extra loaded modules
					moduleHandler.FreeExtraModules();

					// Should we load the first added module?
					if (optionSettings.AddJump)
					{
						// Stop playing any modules and load the first added one
						StopAndFreeModule();
						LoadAndPlayModule(jumpNumber);
					}
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects the save list menu item
		/// </summary>
		/********************************************************************/
		private void DiskMenu_SaveList(object sender, EventArgs e)
		{
			if (ShowSaveListFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					SaveModuleList(saveListFileDialog.FileName);
				}
			}
		}
		#endregion

		#endregion

		#region Position slider events
		/********************************************************************/
		/// <summary>
		/// The user pressed the mouse button on the slider
		/// </summary>
		/********************************************************************/
		private void PositionTrackBar_MouseDown(object sender, MouseEventArgs e)
		{
			// Suppress player-driven updates while the user is dragging
			userInteractingWithTrackBar = true;
		}



		/********************************************************************/
		/// <summary>
		/// The user released the mouse button on the slider
		/// </summary>
		/********************************************************************/
		private void PositionTrackBar_MouseUp(object sender, MouseEventArgs e)
		{
			userInteractingWithTrackBar = false;
		}



		/********************************************************************/
		/// <summary>
		/// The value has changed
		/// </summary>
		/********************************************************************/
		private void PositionTrackBar_ValueChanged(object sender, EventArgs e)
		{
			// Skip when the player is updating the slider, so we only react
			// to direct user input
			if (updatingTrackBarFromPlayer)
				return;

			// Cache the new percent so PrintInfo shows the value the user picked
			currentPositionPercent = positionTrackBar.Value;

			// Calculate the song position
			int songLength = moduleHandler.PlayingModuleInformation.SongLength;
			int val = positionTrackBar.Value;

			int newSongPos = val == 100 ? songLength - 1 : val * songLength / 100;

			// Set the new song position
			SetPosition(newSongPos);
		}
		#endregion

		#region Tape deck events
		/********************************************************************/
		/// <summary>
		/// The user clicked on the play button
		/// </summary>
		/********************************************************************/
		private void PlayButton_Click(object sender, EventArgs e)
		{
			if (ShowModuleFileDialog() == DialogResult.OK)
			{
				using (new SleepCursor())
				{
					// Stop playing any modules
					StopAndFreeModule();

					// Clear the module list
					EmptyList();

					// Add all the files in the module list
					AddFilesToList(moduleFileDialog.FileNames);

					// Start to load and play the first module
					LoadAndPlayModule(0);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the pause button
		/// </summary>
		/********************************************************************/
		private void PauseCheckButton_CheckedChanged(object sender, EventArgs e)
		{
			if (pauseCheckButton.Checked)
			{
				moduleHandler.PausePlaying();

				// Stop the timers
				StopTimers();

				// Update SMTC to paused
				systemMediaTransportControlsService?.UpdatePlaybackStatus(global::Windows.Media.MediaPlaybackStatus.Paused);
			}
			else
			{
				// Start to play again
				moduleHandler.ResumePlaying();

				// Start the timers again
				StartTimers(false);

				// Update SMTC to playing
				systemMediaTransportControlsService?.UpdatePlaybackStatus(global::Windows.Media.MediaPlaybackStatus.Playing);
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the eject button
		/// </summary>
		/********************************************************************/
		private void EjectButton_Click(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				// Stop and free the playing module
				StopAndFreeModule();
				moduleHandler.FreeAllModules();
			}
			else
			{
				// Clear the module list
				EmptyList();
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the fast rewind button
		/// </summary>
		/********************************************************************/
		private void FastRewindButton_Click(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				int songPos = moduleHandler.PlayingModuleInformation.SongPosition;

				// Only load the previous module if song position is 0 and
				// module loop isn't on
				if (songPos == 0)
				{
					if (!loopCheckButton.Checked)
						previousModuleButton.PerformClick();

					songPos = 1;
				}

				// Change the position
				SetPosition(songPos - 1);
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the fast-forward button
		/// </summary>
		/********************************************************************/
		private void FastForwardButton_Click(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				int songLength = moduleHandler.PlayingModuleInformation.SongLength;
				int songPos = moduleHandler.PlayingModuleInformation.SongPosition;

				// Only load the next module if song position is the last and
				// module loop isn't on
				if (songPos == (songLength - 1))
				{
					if (!loopCheckButton.Checked)
						nextModuleButton.PerformClick();

					songPos = -1;
				}

				// Change the position
				SetPosition(songPos + 1);
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the previous song button
		/// </summary>
		/********************************************************************/
		private void PreviousSongButton_Click(object sender, EventArgs e)
		{
			// Get current playing song
			int curSong = moduleHandler.PlayingModuleInformation.CurrentSong;

			// Start new song
			StartSong(curSong - 1);
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the next song button
		/// </summary>
		/********************************************************************/
		private void NextSongButton_Click(object sender, EventArgs e)
		{
			// Get current playing song
			int curSong = moduleHandler.PlayingModuleInformation.CurrentSong;

			// Start new song
			StartSong(curSong + 1);
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the previous module button
		/// </summary>
		/********************************************************************/
		private void PreviousModuleButton_Click(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				// Did the song played for more than 2 seconds?
				if (timeOccurred.TotalSeconds > 2)
				{
					// Yes, start the module over again
					int currentSong = moduleHandler.PlayingModuleInformation.CurrentSong;
					StartSong(currentSong);
				}
				else
				{
					// Load previous module
					int newIndex = moduleList.Items.IndexOf(playItem) - 1;
					int count = moduleList.Items.Count;

					if (newIndex < 0)
					{
						newIndex = count - 1;
						if (newIndex == 0)
						{
							// Start over anyway, since this is the only module in the list
							int currentSong = moduleHandler.PlayingModuleInformation.CurrentSong;
							StartSong(currentSong);
							return;
						}
					}

					// Stop playing the module
					StopAndFreeModule();

					// Load and play the new module
					LoadAndPlayModule(newIndex);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// The user clicked on the next module button
		/// </summary>
		/********************************************************************/
		private void NextModuleButton_Click(object sender, EventArgs e)
		{
			if (playItem != null)
			{
				// Load next module
				int newIndex = moduleList.Items.IndexOf(playItem) + 1;
				int count = moduleList.Items.Count;

				if (newIndex == count)
				{
					// We are, now check what we have to do
					ModuleSettings.ModuleListEndAction listEnd = moduleSettings.ModuleListEnd;

					if (listEnd == ModuleSettings.ModuleListEndAction.Eject)
					{
						// Eject the module
						StopAndFreeModule();
						newIndex = -1;
					}
					else
					{
						if ((count == 1) || (listEnd == ModuleSettings.ModuleListEndAction.Loop))
							newIndex = -1;
						else
							newIndex = 0;
					}
				}

				if (newIndex >= 0)
				{
					// Stop playing the module
					StopAndFreeModule();

					// Load and play the new module
					LoadAndPlayModule(newIndex);
				}
			}
		}
		#endregion

		#region Functions events
		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the favorite song system button
		/// </summary>
		/********************************************************************/
		private void FavoritesButton_Click(object sender, EventArgs e)
		{
			if (IsFavoriteSongSystemWindowOpen())
			{
				if (favoriteSongSystemWindow.WindowState == FormWindowState.Minimized)
					favoriteSongSystemWindow.WindowState = FormWindowState.Normal;

				favoriteSongSystemWindow.Activate();
			}
			else
			{
				favoriteSongSystemWindow = formCreatorService.GetFormInstance<FavoriteSongSystemForm>();
				favoriteSongSystemWindow.Disposed += (o, args) => { favoriteSongSystemWindow = null; };
				favoriteSongSystemWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user clicks on the sample information button
		/// </summary>
		/********************************************************************/
		private void SampleInfoButton_Click(object sender, EventArgs e)
		{
			if (IsSampleInfoWindowOpen())
			{
				if (sampleInfoWindow.WindowState == FormWindowState.Minimized)
					sampleInfoWindow.WindowState = FormWindowState.Normal;

				sampleInfoWindow.Activate();
			}
			else
			{
				sampleInfoWindow = formCreatorService.GetFormInstance<SampleInfoWindowForm>();
				sampleInfoWindow.Disposed += (o, args) => { sampleInfoWindow = null; };
				sampleInfoWindow.Show();
			}
		}
		#endregion

		#region Never ending events
		/********************************************************************/
		/// <summary>
		/// Is called when the never ending timeout has been reached
		/// </summary>
		/********************************************************************/
		private void NeverEndingTimer_Tick(object sender, EventArgs e)
		{
			HandleEndReached();
		}
		#endregion

		#region Module list - context menu events
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void ModuleListContextMenu_Opening(object sender, CancelEventArgs e)
		{
			// Determine whether the menu was opened on a selected list item
			IReadOnlyList<int> selectedIndexes = moduleList.SelectedIndexes;
			bool hasAny = moduleList.Items.Count > 0;
			bool hasSelection = (moduleListContextItem != null) && (selectedIndexes.Count > 0);

			// Update the list editing actions based on the current items and selection
			contextMenuItemRemove.Enabled = hasSelection;
			contextMenuSortMenu.Enabled = hasAny;
			contextMenuOtherMenu.Enabled = hasAny;

			// Update the default sub-song actions from the playback and selection state
			contextMenuItemSetSubSong.Enabled = moduleHandler.IsModuleLoaded;
			contextMenuItemClearSubSong.Enabled = hasSelection && moduleList.SelectedItems.Any(x => x.DefaultSubSong.HasValue);

			//// Determine whether Windows shell actions were created for this system
			bool fileActionsVisible = contextMenuItemFileSeparator != null;

			// Enable file actions only for an existing local file selected from an item
			string fileName = fileActionsVisible ? GetPhysicalFilePath(moduleListContextItem?.ListItem) : null;
			bool fileActionAvailable = hasSelection && fileActionsVisible && !string.IsNullOrEmpty(fileName) && File.Exists(fileName);

			if (fileActionsVisible)
			{
				contextMenuItemShowInFileExplorer.Enabled = fileActionAvailable;
				contextMenuItemProperties.Enabled = fileActionAvailable;
			}

			// Build optional Explorer commands for the selected physical files
			UpdateModuleListExplorerCommandMenus(hasSelection, fileActionsVisible);
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects "Show in File Explorer"
		/// </summary>
		/********************************************************************/
		private void ModuleListMenu_ShowInFileExplorer(object sender, EventArgs e)
		{
			string fileName = GetPhysicalFilePath(moduleListContextItem?.ListItem);
			if (string.IsNullOrEmpty(fileName))
				return;

			try
			{
				WindowsShellHelper.ShowInFileExplorer(fileName);
			}
			catch (Exception ex)
			{
				ShowSimpleErrorMessage(ex.Message);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when the user selects "Properties"
		/// </summary>
		/********************************************************************/
		private void ModuleListMenu_Properties(object sender, EventArgs e)
		{
			string fileName = GetPhysicalFilePath(moduleListContextItem?.ListItem);
			if (string.IsNullOrEmpty(fileName))
				return;

			try
			{
				WindowsShellHelper.ShowProperties(fileName);
			}
			catch (Exception ex)
			{
				ShowSimpleErrorMessage(ex.Message);
			}
		}
		#endregion

		#endregion

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// Initialize the themes and set to the last used
		/// </summary>
		/********************************************************************/
		private void SetTheme(IThemeManager themeManager, ThemeSettings themeSettings, IThemeFileService themeFileService)
		{
			// Load all imported themes
			foreach (string fileName in Directory.EnumerateFiles(pathSettings.ExportThemePath, "*.nptm"))
			{
				try
				{
					using (StreamReader sr = new StreamReader(fileName))
					{
						string jsonFormat = sr.ReadToEnd();
						ITheme theme = themeFileService.Import(jsonFormat);
						themeManager.AddTheme(theme, out _);
					}
				}
				catch (Exception)
				{
					// Ignore all exceptions
				}
			}

			themeManager.SwitchTheme(themeSettings.ActiveTheme);
		}



		/********************************************************************/
		/// <summary>
		/// Initialize the sub-songs variables
		/// </summary>
		/********************************************************************/
		private void InitSubSongs()
		{
			subSongMultiply = 0;
			startedSubSong = moduleHandler.PlayingModuleInformation.CurrentSong;
		}



		/********************************************************************/
		/// <summary>
		/// Will switch to another sub-song
		/// </summary>
		/********************************************************************/
		private void SwitchSubSong(int song)
		{
			if (playItem != null)
			{
				song += subSongMultiply;

				// Get the maximum song number available
				int maxSong = moduleHandler.StaticModuleInformation.MaxSongNumber;

				// Can we play the sub-song selected?
				if (song < maxSong)
				{
					// Yes, play the new sub-song
					StartSong(song);
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will check to see if any files needed to be added to the module
		/// list when starting up
		/// </summary>
		/********************************************************************/
		private void RetrieveStartupFiles()
		{
			using (new SleepCursor())
			{
				bool loadList = false;

				// Get the start scan path
				string path = pathSettings.StartScan;

				if (optionSettings.RememberList)
				{
					string fileName = Path.Combine(platformPath.SettingsPath, "___RememberList.npml");

					if (File.Exists(fileName))
					{
						loadList = true;

						// Load the list
						LoadModuleList(fileName);

						// Get the remember information
						RememberListSettings infoSettings = applicationContext.Container.GetInstance<RememberListSettings>();

						// Load the module if anyone was selected
						if (infoSettings.ListPosition != -1)
						{
							// Load module into memory
							LoadAndPlayModule(infoSettings.ListPosition, infoSettings.SubSong, infoSettings.ModulePosition);
						}
					}
				}

				// If we haven't loaded any remembered module list, then check
				// to see if the user have a "start path"
				if (!loadList)
				{
					// Add the files in the module list if there is any path
					if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
					{
						// Add all the files in the directory
						List<ModuleListListItem> itemList = new List<ModuleListListItem>();

						string[] listExtensions = playlistFactory.GetExtensions();
						string[] archiveExtensions = archiveDetector.GetExtensions();

						AddDirectoryToList(path, itemList, listExtensions, archiveExtensions, false);

						if (itemList.Count > 0)
						{
							// Add the items to the list
							moduleList.BeginUpdate();

							try
							{
								moduleList.Items.AddRange(itemList);
							}
							finally
							{
								moduleList.EndUpdate();
							}

							// Update the window
							UpdateControls();

							// Load and play the first module
							LoadAndPlayModule(0);
						}
					}
				}

				StartupHandler(Environment.GetCommandLineArgs().Skip(1).ToArray());
			}

			// Tell the file scanner to scan the new items
			fileScanner.ScanItems(moduleList.Items.Take(moduleList.Items.Count));
		}



		/********************************************************************/
		/// <summary>
		/// Add given files from Explorer to the list
		/// </summary>
		/********************************************************************/
		private void AddFilesFromStartupHandler(string[] arguments)
		{
			BeginInvoke(() =>
			{
				// Because Explorer calls the application for each file selected
				// when multiple files are opened, we have a timeout for 1 second
				// before we consider it as a new bunch
				bool continuing = (DateTime.Now.Ticks - lastAddedTimeFromExplorer) < TimeSpan.TicksPerSecond;

				using (new SleepCursor())
				{
					// Check the "add to list" option
					if (!optionSettings.AddToList && !continuing)
					{
						// Stop playing module if any
						StopAndFreeModule();

						// Clear the module list
						EmptyList();
					}

					// Get the previous number of items in the list
					int listCount = moduleList.Items.Count;

					// Add all the files to the module list
					AddFilesToList(arguments, checkForList: true);

					// Check if the added module should be loaded
					if ((listCount == 0) || (optionSettings.AddJump && !continuing))
						LoadAndPlayModule(listCount);
				}

				lastAddedTimeFromExplorer = DateTime.Now.Ticks;
			});
		}



		/********************************************************************/
		/// <summary>
		/// Save the database if needed
		/// </summary>
		/********************************************************************/
		private void SaveDatabase()
		{
			if (optionSettings.UseDatabase)
				database.SaveDatabase();
			else
				database.DeleteDatabase();
		}

		#region Settings
		/********************************************************************/
		/// <summary>
		/// Will read the settings
		/// </summary>
		/********************************************************************/
		private void InitSettings()
		{
			mainWindowSettings = new MainWindowSettings(allWindowSettings);

			// Set the time format
			timeFormat = mainWindowSettings.Time;

			// Set the master volume
			masterVolumeTrackBar.Value = mainWindowSettings.MasterVolume;

			// Set the mute status
			muteCheckButton.Checked = mainWindowSettings.Mute;

			// Set the loop song status
			loopCheckButton.Checked = mainWindowSettings.LoopSong;
		}
		#endregion

		#region Window
		/********************************************************************/
		/// <summary>
		/// Will setup the controls
		/// </summary>
		/********************************************************************/
		private void SetupControls()
		{
			// Create the menu
			CreateMainMenu();

			// Create button menus
			CreateAddContextMenu();
			CreateSortContextMenu();
			CreateListContextMenu();
			CreateDiskContextMenu();
			CreateModuleListContextMenu();

			// Set tooltip on all controls
			SetTooltips();

			// Update the list controls
			UpdateListControls();

			// Update the tape deck buttons
			UpdateTapeDeck();

			// Print the module information
			PrintInfo();

			// Enable/disable user interface stuff
			EnableUserInterfaceSettings();
		}



		/********************************************************************/
		/// <summary>
		/// Creates the main menu
		/// </summary>
		/********************************************************************/
		private void CreateMainMenu()
		{
			// Create the file menu
			NostalgicToolStripMenuItem fileMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_FILE);

			NostalgicToolStripMenuItem menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_FILE_OPEN);
			menuItem.ShortcutKeys = Keys.Alt | Keys.O;
			menuItem.Click += PlayButton_Click;
			fileMenuItem.DropDownItems.Add(menuItem);

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_FILE_OPEN_URL);
			menuItem.ShortcutKeys = Keys.Shift | Keys.Alt | Keys.O;
			menuItem.Click += Menu_File_OpenUrl_Click;
			fileMenuItem.DropDownItems.Add(menuItem);

			fileMenuItem.DropDownItems.Add(new NostalgicToolStripSeparator());

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_FILE_EXIT);
			menuItem.ShortcutKeys = Keys.Alt | Keys.F4;
			menuItem.Click += Menu_File_Exit_Click;
			fileMenuItem.DropDownItems.Add(menuItem);

			menuBar.Items.Add(fileMenuItem);

			// Create the window menu
			NostalgicToolStripMenuItem windowMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW);

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_SETTINGS);
			menuItem.Click += Menu_Window_Settings_Click;
			windowMenuItem.DropDownItems.Add(menuItem);

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_RESET_POSITIONS);
			menuItem.Click += Menu_Window_ResetPositions_Click;
			windowMenuItem.DropDownItems.Add(menuItem);

			windowMenuItem.DropDownItems.Add(new NostalgicToolStripSeparator());

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_AUDIUS);
			menuItem.Click += Menu_Window_Audius_Click;
			windowMenuItem.DropDownItems.Add(menuItem);

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_MODLIBRARY);
			menuItem.Click += Menu_Window_ModLibrary_Click;
			windowMenuItem.DropDownItems.Add(menuItem);

			agentSettingsSeparatorMenuItem = new NostalgicToolStripSeparator();
			agentSettingsSeparatorMenuItem.Visible = false;
			windowMenuItem.DropDownItems.Add(agentSettingsSeparatorMenuItem);

			agentShowMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_AGENT_SHOW);
			agentShowMenuItem.Visible = false;
			windowMenuItem.DropDownItems.Add(agentShowMenuItem);

			agentSettingsMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_WINDOW_AGENT_SETTINGS);
			agentSettingsMenuItem.Visible = false;
			windowMenuItem.DropDownItems.Add(agentSettingsMenuItem);

			menuBar.Items.Add(windowMenuItem);

			// Create the help menu
			NostalgicToolStripMenuItem helpMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_HELP);

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_HELP_HELP);
			menuItem.ShortcutKeys = Keys.Alt | Keys.H;
			menuItem.Click += Menu_Help_Help_Click;
			helpMenuItem.DropDownItems.Add(menuItem);

			helpMenuItem.DropDownItems.Add(new NostalgicToolStripSeparator());

			menuItem = new NostalgicToolStripMenuItem(Resources.IDS_MENU_HELP_ABOUT);
			menuItem.Click += Menu_Help_About_Click;
			helpMenuItem.DropDownItems.Add(menuItem);

			menuBar.Items.Add(helpMenuItem);

			// Add all agent windows to the menu which have settings or show windows
			foreach (AgentInfo agentInfo in agentManager.GetAllAgents())
			{
				if (agentInfo.Enabled)
					AddAgentToMenu(agentInfo);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Create the add button context menu
		/// </summary>
		/********************************************************************/
		private void CreateAddContextMenu()
		{
			NostalgicToolStripMenuItem item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_ADD_FILES, nameof(IMainImages.File));
			item.Click += AddMenu_Files;
			addContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_ADD_DIRECTORY, nameof(IMainImages.Directory));
			item.Click += AddMenu_Directory;
			addContextMenu.Items.Add(item);
		}



		/********************************************************************/
		/// <summary>
		/// Create the sort button context menu
		/// </summary>
		/********************************************************************/
		private void CreateSortContextMenu()
		{
			NostalgicToolStripMenuItem item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SORT_AZ, nameof(IMainImages.AZ));
			item.Click += SortMenu_AZ;
			sortContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SORT_ZA, nameof(IMainImages.ZA));
			item.Click += SortMenu_ZA;
			sortContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SHUFFLE, nameof(IMainImages.Shuffle));
			item.Click += SortMenu_Shuffle;
			sortContextMenu.Items.Add(item);
		}



		/********************************************************************/
		/// <summary>
		/// Create the list button context menu
		/// </summary>
		/********************************************************************/
		private void CreateListContextMenu()
		{
			NostalgicToolStripMenuItem item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SELECT_ALL);
			item.Click += ListMenu_SelectAll;
			listContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SELECT_NONE);
			item.Click += ListMenu_SelectNone;
			listContextMenu.Items.Add(item);

			NostalgicToolStripSeparator separatorItem = new NostalgicToolStripSeparator();
			listContextMenu.Items.Add(separatorItem);

			setSubSongMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SET_SUBSONG, nameof(IMainImages.SetSubSong));
			setSubSongMenuItem.Click += ListMenu_SetDefaultSubSong;
			listContextMenu.Items.Add(setSubSongMenuItem);

			clearSubSongMenuItem = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_CLEAR_SUBSONG, nameof(IMainImages.ClearSubSong));
			clearSubSongMenuItem.Click += ListMenu_ClearDefaultSubSong;
			listContextMenu.Items.Add(clearSubSongMenuItem);
		}



		/********************************************************************/
		/// <summary>
		/// Create the disk button context menu
		/// </summary>
		/********************************************************************/
		private void CreateDiskContextMenu()
		{
			NostalgicToolStripMenuItem item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_LOAD, nameof(IMainImages.Load));
			item.Click += DiskMenu_LoadList;
			diskContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_APPEND);
			item.Click += DiskMenu_AppendList;
			diskContextMenu.Items.Add(item);

			item = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_SAVE, nameof(IMainImages.Save));
			item.Click += DiskMenu_SaveList;
			diskContextMenu.Items.Add(item);
		}



		/********************************************************************/
		/// <summary>
		/// Create the module list context menu
		/// </summary>
		/********************************************************************/
		private void CreateModuleListContextMenu()
		{
			moduleListContextMenu.Opening += ModuleListContextMenu_Opening;

			// Add
			NostalgicToolStripMenuItem contextMenuAddMenu = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_ADD, nameof(IMainImages.AddMenu));
			moduleListContextMenu.Items.Add(contextMenuAddMenu);

			NostalgicToolStripMenuItem contextMenuItemAddFile = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_ADD_FILES, nameof(IMainImages.File));
			contextMenuItemAddFile.Click += AddMenu_Files;
			contextMenuAddMenu.DropDownItems.Add(contextMenuItemAddFile);

			NostalgicToolStripMenuItem contextMenuItemAddDirectory = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_ADD_DIRECTORY, nameof(IMainImages.Directory));
			contextMenuItemAddDirectory.Click += AddMenu_Directory;
			contextMenuAddMenu.DropDownItems.Add(contextMenuItemAddDirectory);

			// Remove
			contextMenuItemRemove = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_REMOVE, nameof(IMainImages.RemoveMenu));
			contextMenuItemRemove.Click += RemoveModuleButton_Click;
			moduleListContextMenu.Items.Add(contextMenuItemRemove);

			// Sort
			contextMenuSortMenu = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_MODULELIST_SORT, nameof(IMainImages.SortMenu));
			moduleListContextMenu.Items.Add(contextMenuSortMenu);

			NostalgicToolStripMenuItem contextMenuItemSortAz = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SORT_AZ, nameof(IMainImages.AZ));
			contextMenuItemSortAz.Click += SortMenu_AZ;
			contextMenuSortMenu.DropDownItems.Add(contextMenuItemSortAz);

			NostalgicToolStripMenuItem contextMenuItemSortZa = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SORT_ZA, nameof(IMainImages.ZA));
			contextMenuItemSortZa.Click += SortMenu_ZA;
			contextMenuSortMenu.DropDownItems.Add(contextMenuItemSortZa);

			NostalgicToolStripMenuItem contextMenuItemSortShuffle = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_SORT_SHUFFLE, nameof(IMainImages.Shuffle));
			contextMenuItemSortShuffle.Click += SortMenu_Shuffle;
			contextMenuSortMenu.DropDownItems.Add(contextMenuItemSortShuffle);

			// Other actions
			contextMenuOtherMenu = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_MODULELIST_OTHER_ACTIONS, nameof(IMainImages.ListMenu));
			moduleListContextMenu.Items.Add(contextMenuOtherMenu);

			NostalgicToolStripMenuItem contextMenuItemSelectAll = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SELECT_ALL);
			contextMenuItemSelectAll.Click += ListMenu_SelectAll;
			contextMenuOtherMenu.DropDownItems.Add(contextMenuItemSelectAll);

			NostalgicToolStripMenuItem contextMenuItemSelectNone = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SELECT_NONE);
			contextMenuItemSelectNone.Click += ListMenu_SelectNone;
			contextMenuOtherMenu.DropDownItems.Add(contextMenuItemSelectNone);

			contextMenuOtherMenu.DropDownItems.Add(new NostalgicToolStripSeparator());

			contextMenuItemSetSubSong = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_SET_SUBSONG, nameof(IMainImages.SetSubSong));
			contextMenuItemSetSubSong.Click += ListMenu_SetDefaultSubSong;
			contextMenuOtherMenu.DropDownItems.Add(contextMenuItemSetSubSong);

			contextMenuItemClearSubSong = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_LIST_CLEAR_SUBSONG, nameof(IMainImages.ClearSubSong));
			contextMenuItemClearSubSong.Click += ListMenu_ClearDefaultSubSong;
			contextMenuOtherMenu.DropDownItems.Add(contextMenuItemClearSubSong);

			// Disk 
			NostalgicToolStripMenuItem contextMenuDiskMenu = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_MODULELIST_LOAD_SAVE, nameof(IMainImages.DiskMenu));
			moduleListContextMenu.Items.Add(contextMenuDiskMenu);

			NostalgicToolStripMenuItem contextMenuItemLoad = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_LOAD, nameof(IMainImages.Load));
			contextMenuItemLoad.Click += DiskMenu_LoadList;
			contextMenuDiskMenu.DropDownItems.Add(contextMenuItemLoad);

			NostalgicToolStripMenuItem contextMenuItemAppend = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_APPEND);
			contextMenuItemAppend.Click += DiskMenu_AppendList;
			contextMenuDiskMenu.DropDownItems.Add(contextMenuItemAppend);

			NostalgicToolStripMenuItem contextMenuItemSave = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_DISK_SAVE, nameof(IMainImages.Save));
			contextMenuItemSave.Click += DiskMenu_SaveList;
			contextMenuDiskMenu.DropDownItems.Add(contextMenuItemSave);

			// Add File Explorer actions if we are not in Windows 10 S mode
			if (!Env.IsWindows10S)
			{
				contextMenuItemFileSeparator = new NostalgicToolStripSeparator();
				moduleListContextMenu.Items.Add(contextMenuItemFileSeparator);

				// Add all the explorer command definitions to the context menu
				foreach (ExplorerCommandDefinition definition in ModuleListExplorerCommandDefinitions)
				{
					ExplorerCommandToolStripMenu commandMenu = new ExplorerCommandToolStripMenu(definition, ex => ShowSimpleErrorMessage(ex.Message));
					moduleListExplorerCommandMenus.Add(commandMenu);
					moduleListContextMenu.Items.Add(commandMenu.MenuItem);
				}

				// Show in File Explorer
				contextMenuItemShowInFileExplorer = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_MODULELIST_SHOW_IN_FILE_EXPLORER);
				contextMenuItemShowInFileExplorer.Click += ModuleListMenu_ShowInFileExplorer;
				moduleListContextMenu.Items.Add(contextMenuItemShowInFileExplorer);

				// Properties
				contextMenuItemProperties = new NostalgicToolStripMenuItem(Resources.IDS_CONTEXTMENU_MODULELIST_PROPERTIES);
				contextMenuItemProperties.Click += ModuleListMenu_Properties;
				moduleListContextMenu.Items.Add(contextMenuItemProperties);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Set tooltip on all the controls
		/// </summary>
		/********************************************************************/
		private void SetTooltips()
		{
			toolTip.SetToolTip(infoBox, Resources.IDS_TIP_MAIN_INFO);
			toolTip.SetToolTip(infoLabel, Resources.IDS_TIP_MAIN_INFO);
			toolTip.SetToolTip(moduleInfoButton, Resources.IDS_TIP_MAIN_MODULEINFO);

			toolTip.SetToolTip(muteCheckButton, Resources.IDS_TIP_MAIN_MUTE);
			toolTip.SetToolTip(masterVolumeTrackBar, Resources.IDS_TIP_MAIN_VOLUME);

			toolTip.SetToolTip(addModuleButton, Resources.IDS_TIP_MAIN_ADD);
			toolTip.SetToolTip(removeModuleButton, Resources.IDS_TIP_MAIN_REMOVE);
			toolTip.SetToolTip(swapModulesButton, Resources.IDS_TIP_MAIN_SWAP);
			toolTip.SetToolTip(sortModulesButton, Resources.IDS_TIP_MAIN_SORT);
			toolTip.SetToolTip(moveModulesUpButton, Resources.IDS_TIP_MAIN_UP);
			toolTip.SetToolTip(moveModulesDownButton, Resources.IDS_TIP_MAIN_DOWN);
			toolTip.SetToolTip(listButton, Resources.IDS_TIP_MAIN_LIST);
			toolTip.SetToolTip(diskButton, Resources.IDS_TIP_MAIN_DISK);

			toolTip.SetToolTip(timeLabel, Resources.IDS_TIP_MAIN_TIME);
			toolTip.SetToolTip(totalLabel, Resources.IDS_TIP_MAIN_TOTAL);

			toolTip.SetToolTip(positionTrackBar, Resources.IDS_TIP_MAIN_POSITIONSLIDER);

			toolTip.SetToolTip(previousModuleButton, Resources.IDS_TIP_MAIN_PREVMOD);
			toolTip.SetToolTip(previousSongButton, Resources.IDS_TIP_MAIN_PREVSONG);
			toolTip.SetToolTip(fastRewindButton, Resources.IDS_TIP_MAIN_REWIND);
			toolTip.SetToolTip(playButton, Resources.IDS_TIP_MAIN_PLAY);
			toolTip.SetToolTip(fastForwardButton, Resources.IDS_TIP_MAIN_FORWARD);
			toolTip.SetToolTip(nextSongButton, Resources.IDS_TIP_MAIN_NEXTSONG);
			toolTip.SetToolTip(nextModuleButton, Resources.IDS_TIP_MAIN_NEXTMOD);
			toolTip.SetToolTip(ejectButton, Resources.IDS_TIP_MAIN_EJECT);
			toolTip.SetToolTip(pauseCheckButton, Resources.IDS_TIP_MAIN_PAUSE);

			toolTip.SetToolTip(loopCheckButton, Resources.IDS_TIP_MAIN_MODULELOOP);
			toolTip.SetToolTip(equalizerButton, Resources.IDS_TIP_MAIN_EQUALIZER);
			toolTip.SetToolTip(sampleInfoButton, Resources.IDS_TIP_MAIN_SAMP);
		}



		/********************************************************************/
		/// <summary>
		/// Will create and open other windows
		/// </summary>
		/********************************************************************/
		private void CreateWindows()
		{
			if (mainWindowSettings.OpenModuleInformationWindow)
			{
				moduleInfoWindow = formCreatorService.GetFormInstance<ModuleInfoWindowForm>();
				moduleInfoWindow.Show();
			}

			if (mainWindowSettings.OpenFavoriteSongSystemWindow && optionSettings.UseDatabase)
			{
				favoriteSongSystemWindow = formCreatorService.GetFormInstance<FavoriteSongSystemForm>();
				favoriteSongSystemWindow.Show();
			}

			if (mainWindowSettings.OpenSampleInformationWindow)
			{
				sampleInfoWindow = formCreatorService.GetFormInstance<SampleInfoWindowForm>();
				sampleInfoWindow.Show();
			}

			if (mainWindowSettings.OpenAudiusWindow)
			{
				audiusWindow = formCreatorService.GetFormInstance<AudiusWindowForm>();
				audiusWindow.Show();
			}

			if (mainWindowSettings.OpenModLibraryWindow)
			{
				modLibraryWindow = formCreatorService.GetFormInstance<ModLibraryWindowForm>();
				modLibraryWindow.Show();
			}

			OpenEqualizerWindow();

			foreach (Guid typeId in mainWindowSettings.OpenAgentWindows)
			{
				AgentInfo agentInfo = agentManager.GetAllAgents().FirstOrDefault(a => a.TypeId == typeId);
				if (agentInfo != null)
					OpenAgentDisplayWindow(agentInfo);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will save windows specific settings and close all the windows
		/// used
		/// </summary>
		/********************************************************************/
		private void CloseWindows()
		{
			// Destroy the module file dialog
			if (moduleFileDialog != null)
			{
				moduleFileDialog.Dispose();
				moduleFileDialog = null;
			}

			// Destroy the module directory dialog
			if (moduleDirectoryDialog != null)
			{
				moduleDirectoryDialog.Dispose();
				moduleDirectoryDialog = null;
			}

			// Destroy the load list file dialog
			if (loadListFileDialog != null)
			{
				loadListFileDialog.Dispose();
				loadListFileDialog = null;
			}

			// Destroy the save list file dialog
			if (saveListFileDialog != null)
			{
				saveListFileDialog.Dispose();
				saveListFileDialog = null;
			}

			// Remember settings from main window
			mainWindowSettings.Time = timeFormat;
			mainWindowSettings.MasterVolume = masterVolumeTrackBar.Value;
			mainWindowSettings.Mute = muteCheckButton.Checked;
			mainWindowSettings.LoopSong = loopCheckButton.Checked;

			// Close agent settings windows
			lock (openAgentSettings)
			{
				foreach (AgentSettingsWindowForm agentSettingsWindow in openAgentSettings.Values)
					agentSettingsWindow.Close();

				openAgentSettings.Clear();
			}

			// Close agent display windows
			lock (openAgentDisplays)
			{
				mainWindowSettings.OpenAgentWindows = openAgentDisplays.Keys.ToArray();

				foreach (AgentDisplayWindowForm agentDisplayWindow in openAgentDisplays.Values)
					agentDisplayWindow.Close();

				openAgentDisplays.Clear();
			}

			// Close the help window
			if (IsHelpWindowOpen())
				helpWindow.Close();

			helpWindow = null;

			// Close the about window
			if (IsAboutWindowOpen())
				aboutWindow.Close();

			aboutWindow = null;

			// Close the settings window
			if (IsSettingsWindowOpen())
				settingsWindow.Close();

			settingsWindow = null;

			// Close the module information window
			bool openAgain = IsModuleInfoWindowOpen();
			if (openAgain)
				moduleInfoWindow.Close();

			moduleInfoWindow = null;
			mainWindowSettings.OpenModuleInformationWindow = openAgain;

			// Close the favorite song system window
			openAgain = IsFavoriteSongSystemWindowOpen();
			if (openAgain)
				favoriteSongSystemWindow.Close();

			favoriteSongSystemWindow = null;
			mainWindowSettings.OpenFavoriteSongSystemWindow = openAgain;

			// Close the sample information window
			openAgain = IsSampleInfoWindowOpen();
			if (openAgain)
				sampleInfoWindow.Close();

			sampleInfoWindow = null;
			mainWindowSettings.OpenSampleInformationWindow = openAgain;

			// Close the Audius window
			openAgain = IsAudiusWindowOpen();
			if (openAgain)
				audiusWindow.Close();

			audiusWindow = null;
			mainWindowSettings.OpenAudiusWindow = openAgain;

			// Close the Module Library window
			openAgain = IsModLibraryWindowOpen();
			if (openAgain)
				modLibraryWindow.Close();

			modLibraryWindow = null;
			mainWindowSettings.OpenModLibraryWindow = openAgain;

			CloseEqualizerWindow();
		}



		/********************************************************************/
		/// <summary>
		/// Get all opened windows
		/// </summary>
		/********************************************************************/
		private IEnumerable<IWindowForm> GetAllOpenedWindows()
		{
			if (IsHelpWindowOpen())
				yield return helpWindow;

			if (IsModuleInfoWindowOpen())
				yield return moduleInfoWindow;

			if (IsFavoriteSongSystemWindowOpen())
				yield return favoriteSongSystemWindow;

			if (IsSampleInfoWindowOpen())
				yield return sampleInfoWindow;

			if (IsAudiusWindowOpen())
				yield return audiusWindow;

			if (IsModLibraryWindowOpen())
				yield return modLibraryWindow;

			if (IsEqualizerWindowOpen())
				yield return equalizerWindow;

			if (IsSettingsWindowOpen())
				yield return settingsWindow;

			// All agent settings windows
			lock (openAgentSettings)
			{
				foreach (AgentSettingsWindowForm agentSettingsWindow in openAgentSettings.Values)
					yield return agentSettingsWindow;
			}

			// All agent display windows
			lock (openAgentDisplays)
			{
				foreach (AgentDisplayWindowForm agentDisplayWindow in openAgentDisplays.Values)
					yield return agentDisplayWindow;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will make sure to refresh all the windows
		/// </summary>
		/********************************************************************/
		private void RefreshWindows(bool onLoad)
		{
			if (IsModuleInfoWindowOpen())
				moduleInfoWindow.RefreshWindow(onLoad);

			if (IsSampleInfoWindowOpen())
				sampleInfoWindow.RefreshWindow();

			if (onLoad && IsFavoriteSongSystemWindowOpen())
				favoriteSongSystemWindow.RefreshWindow();

			if (IsSettingsWindowOpen())
				settingsWindow.RefreshWindow();
		}



		/********************************************************************/
		/// <summary>
		/// Check if the help window is open
		/// </summary>
		/********************************************************************/
		private bool IsHelpWindowOpen()
		{
			return (helpWindow != null) && !helpWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the about window is open
		/// </summary>
		/********************************************************************/
		private bool IsAboutWindowOpen()
		{
			return (aboutWindow != null) && !aboutWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the settings window is open
		/// </summary>
		/********************************************************************/
		private bool IsSettingsWindowOpen()
		{
			return (settingsWindow != null) && !settingsWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the module information window is open
		/// </summary>
		/********************************************************************/
		private bool IsModuleInfoWindowOpen()
		{
			return (moduleInfoWindow != null) && !moduleInfoWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the favorite song system window is open
		/// </summary>
		/********************************************************************/
		private bool IsFavoriteSongSystemWindowOpen()
		{
			return (favoriteSongSystemWindow != null) && !favoriteSongSystemWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the sample information window is open
		/// </summary>
		/********************************************************************/
		private bool IsSampleInfoWindowOpen()
		{
			return (sampleInfoWindow != null) && !sampleInfoWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check to see if Equalizer window is open
		/// </summary>
		/********************************************************************/
		private bool IsEqualizerWindowOpen()
		{
			return (equalizerWindow != null) && !equalizerWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check if the Audius window is open
		/// </summary>
		/********************************************************************/
		private bool IsAudiusWindowOpen()
		{
			return (audiusWindow != null) && !audiusWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Check to see if Module Library window is open
		/// </summary>
		/********************************************************************/
		private bool IsModLibraryWindowOpen()
		{
			return (modLibraryWindow != null) && !modLibraryWindow.IsDisposed;
		}



		/********************************************************************/
		/// <summary>
		/// Will set the window title
		/// </summary>
		/********************************************************************/
		private void SetTitle()
		{
			string title = Resources.IDS_MAIN_TITLE;

			// Show we change the title
			if (optionSettings.ShowNameInTitle && moduleHandler.IsModuleLoaded)
			{
				string moduleTitle = moduleHandler.StaticModuleInformation.Title;

				if (string.IsNullOrEmpty(moduleTitle))
				{
					PlaylistFileInfo fileInfo = GetFileInfo();
					if (fileInfo != null)
						moduleTitle = fileInfo.DisplayName;
				}

				if (!string.IsNullOrEmpty(moduleTitle))
					title += " / " + moduleTitle;
			}

			Text = title;
		}
		#endregion

		#region Control updating
		/********************************************************************/
		/// <summary>
		/// Initialize window controls
		/// </summary>
		/********************************************************************/
		private void InitControls()
		{
			// Start the timers
			if (playItem != null)
				StartTimers(true);

			// Make sure the pause button isn't pressed
			pauseCheckButton.Checked = false;

			// Set the position slider on the first position
			SetTrackBarValueFromPlayer(0);

			// Update the tape deck buttons
			UpdateTapeDeck();

			// Get module information
			ModuleInfoFloating playingModuleInfo = moduleHandler.PlayingModuleInformation;

			// Print the module information
			PrintInfo();

			// Change the window title
			SetTitle();

			// Update the list item
			SetTimeOnItem(playItem, playingModuleInfo.SongTotalTime);

			if (playItem != null)
			{
				// Check to see if the playing item can be seen
				int itemIndex = moduleList.Items.IndexOf(playItem);

				// Make sure the item can be seen
				if (!moduleList.IsItemVisible(itemIndex))
					moduleList.TopIndex = itemIndex;

				// Add the new index to the random list
				randomList.Add(itemIndex);

				// Do we need to remove any previous items
				if (randomList.Count > (moduleList.Items.Count / 3))
					randomList.RemoveAt(0);

				// Update SMTC metadata and playback status
				systemMediaTransportControlsService?.UpdateMetadata(playItem, moduleHandler.StaticModuleInformation, 
					moduleHandler.PlayingModuleInformation.CurrentSong + 1, 
					moduleHandler.StaticModuleInformation.MaxSongNumber);
				systemMediaTransportControlsService?.UpdatePlaybackStatus(global::Windows.Media.MediaPlaybackStatus.Playing);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Change the play item
		/// </summary>
		/********************************************************************/
		private void ChangePlayItem(ModuleListListItem listItem)
		{
			moduleList.BeginUpdate();

			try
			{
				// First deselect any previous item
				if (playItem != null)
				{
					playItem.IsPlaying = false;
					moduleList.InvalidateItem(moduleList.Items.IndexOf(playItem));
				}

				// Remember the item
				playItem = listItem;

				if (playItem != null)
				{
					playItem.IsPlaying = true;
					moduleList.InvalidateItem(moduleList.Items.IndexOf(playItem));
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will subtract the time from the item given from the list time
		/// </summary>
		/********************************************************************/
		private void RemoveItemTimeFromList(ModuleListListItem listItem)
		{
			// Subtract the item time
			if (listItem.HaveTime)
				listTime -= listItem.Duration;
		}



		/********************************************************************/
		/// <summary>
		/// Will change the time on the item given
		/// </summary>
		/********************************************************************/
		private void SetTimeOnItem(ModuleListListItem listItem, TimeSpan time)
		{
			if (listItem != null)
			{
				// Get the previous item time
				TimeSpan prevTime = listItem.Duration;

				// Change the time on the item
				listItem.Duration = time;

				// Find index of the item
				int index = moduleList.Items.IndexOf(listItem);
				if (index != -1)
				{
					// And update it in the list
					moduleList.InvalidateItem(index);

					// Now calculate the new list time
					listTime = listTime - prevTime + time;

					// And show it
					UpdateTimes();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Update all user controls
		/// </summary>
		/********************************************************************/
		private void UpdateControls()
		{
			UpdateListCount();
			UpdateListControls();
			UpdateTimes();
			UpdateTapeDeck();
			UpdateListControls();
		}



		/********************************************************************/
		/// <summary>
		/// Will update all the tape deck buttons
		/// </summary>
		/********************************************************************/
		private void UpdateTapeDeck()
		{
			// Get the number of items in the list
			int count = moduleList.Items.Count;

			// Get playing flag
			bool isLoaded = moduleHandler.IsModuleLoaded;

			// If the module list is empty, disable the eject button
			ejectButton.Enabled = count > 0;

			// If no module is loaded, disable the pause button
			pauseCheckButton.Enabled = isLoaded;

			// If only one item is in the list or none is loaded, disable
			// the previous and next module buttons
			if (isLoaded && (count > 1))
			{
				previousModuleButton.Enabled = true;
				nextModuleButton.Enabled = true;
			}
			else
			{
				previousModuleButton.Enabled = false;
				nextModuleButton.Enabled = false;
			}

			ModuleInfoStatic staticModuleInfo = moduleHandler.StaticModuleInformation;
			ModuleInfoFloating playingModuleInfo = moduleHandler.PlayingModuleInformation;

			// If playing sub-song 1, disable the previous song button
			int curSong = playingModuleInfo.CurrentSong;
			previousSongButton.Enabled = curSong > 0;

			// If playing the last sub-song, disable the next song button
			nextSongButton.Enabled = curSong < staticModuleInfo.MaxSongNumber - 1;

			// If no module is loaded or the player doesn't support position change,
			// disable the rewind and forward buttons + the position slider
			if (isLoaded && staticModuleInfo.CanChangePosition)
			{
				fastRewindButton.Enabled = true;
				fastForwardButton.Enabled = true;
				positionTrackBar.Enabled = true;
			}
			else
			{
				fastRewindButton.Enabled = false;
				fastForwardButton.Enabled = false;
				positionTrackBar.Enabled = false;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will update the list times
		/// </summary>
		/********************************************************************/
		private void UpdateTimes()
		{
			// Calculate the total time for all the selected items
			selectedTime = new TimeSpan(0);

			foreach (ModuleListListItem listItem in moduleList.SelectedItems)
			{
				// Add the time to the total
				selectedTime += listItem.Duration;
			}

			// Build the selected time string and list time string
			string selStr = selectedTime.ToFormattedString();
			string listStr = listTime.ToFormattedString();

			// And update the label control
			timeLabel.Text = $"{selStr}/{listStr}";
		}



		/********************************************************************/
		/// <summary>
		/// Will update the list count control
		/// </summary>
		/********************************************************************/
		private void UpdateListCount()
		{
			// Get the different numbers
			int selected = moduleList.SelectedItems.Count;
			int total = moduleList.Items.Count;

			// Update the "number of files" label
			totalLabel.Text = $"{selected}/{total}";
		}



		/********************************************************************/
		/// <summary>
		/// Will update the list controls
		/// </summary>
		/********************************************************************/
		private void UpdateListControls()
		{
			if (moduleList.Items.Count > 0)
			{
				sortModulesButton.Enabled = true;
				listButton.Enabled = true;
			}
			else
			{
				sortModulesButton.Enabled = false;
				listButton.Enabled = false;
			}

			if (moduleList.SelectedIndex == -1)
			{
				// No items are selected
				removeModuleButton.Enabled = false;
				swapModulesButton.Enabled = false;
				moveModulesUpButton.Enabled = false;
				moveModulesDownButton.Enabled = false;
			}
			else
			{
				// Some items are selected
				removeModuleButton.Enabled = true;
				moveModulesUpButton.Enabled = true;
				moveModulesDownButton.Enabled = true;

				// Are two and only two items selected?
				if (moduleList.SelectedItems.Count == 2)
				{
					// Enable the swap button
					swapModulesButton.Enabled = true;
				}
				else
				{
					// Disable the swap button
					swapModulesButton.Enabled = false;
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Print the current information in the info bar
		/// </summary>
		/********************************************************************/
		private void PrintInfo()
		{
			string posStr, subStr, timeStr;

			if (moduleHandler.IsModuleLoaded)
			{
				ModuleInfoStatic staticModuleInfo = moduleHandler.StaticModuleInformation;
				ModuleInfoFloating playingModuleInfo = moduleHandler.PlayingModuleInformation;

				// Create song position string
				int songLength = playingModuleInfo.SongLength;
				int songPos = playingModuleInfo.SongPosition;

				if (songLength > 0)
				{
					// We got a length, so we can create the position string
					// using the cached percent (updated when the player or the
					// user changes the position)
					posStr = string.Format(Resources.IDS_POSITION, songPos, songLength, currentPositionPercent);
				}
				else
				{
					// Set the position string to n/a
					posStr = Resources.IDS_NOPOSITION;
				}

				// Create sub-song string
				int currentSong = playingModuleInfo.CurrentSong + 1;
				int maxSong = staticModuleInfo.MaxSongNumber;

				if (maxSong == 0)
					subStr = Resources.IDS_NOSUBSONGS;
				else
					subStr = string.Format(Resources.IDS_SUBSONGS, currentSong, maxSong);

				// Format the time string
				if (timeFormat == MainWindowSettings.TimeFormat.Elapsed)
					timeStr = string.Format("{0} {1}", Resources.IDS_TIME, timeOccurred.ToFormattedString(true));
				else
				{
					// Calculate the remaining time
					TimeSpan tempSpan = playingModuleInfo.SongTotalTime - timeOccurred;

					// Check to see if we got a negative number
					if (tempSpan.TotalMilliseconds < 0)
						tempSpan = new TimeSpan(0);

					// Format the string
					timeStr = string.Format("{0} -{1}", Resources.IDS_TIME, tempSpan.ToFormattedString(true));
				}
			}
			else
			{
				posStr = Resources.IDS_NOPOSITION;
				subStr = Resources.IDS_NOSUBSONGS;
				timeStr = timeFormat == MainWindowSettings.TimeFormat.Elapsed ? Resources.IDS_NOTIME : Resources.IDS_NONEGATIVETIME;
			}

			infoLabel.Text = $"{posStr} {subStr} {timeStr}";
		}
		#endregion

		#region Module handling
		/********************************************************************/
		/// <summary>
		/// Will load all available agents
		/// </summary>
		/********************************************************************/
		private void LoadAgents(IAgentManager.LoadAgentProgressHandler loadProgress)
		{
			agentManager.LoadAllAgents(loadProgress);

			// Fix agent settings
			userSettings.RemoveSection("Players Agents");       // Not used anymore

			// Build a list that holds which agents that still have some active types
			Dictionary<Guid, bool> agentsEnableStatus = new Dictionary<Guid, bool>();

			FixAgentSettings("Formats", agentsEnableStatus, agentManager.GetAllAgents(AgentType.Players).Union(agentManager.GetAllAgents(AgentType.ModuleConverters)));
			FixAgentSettings("Output", agentsEnableStatus, agentManager.GetAllAgents(AgentType.Output));
			FixAgentSettings("Visuals", agentsEnableStatus, agentManager.GetAllAgents(AgentType.Visuals));
			FixAgentSettings("Decrunchers", agentsEnableStatus, agentManager.GetAllAgents(AgentType.FileDecrunchers).Union(agentManager.GetAllAgents(AgentType.ArchiveDecrunchers)));

			// Flush all agents that is disabled
			foreach (Guid agentId in agentsEnableStatus.Where(pair => pair.Value == false).Select(pair => pair.Key))
				agentManager.UnloadAgent(agentId);

			// And finally, save the settings to disk
			userSettings.SaveSettings();
		}



		/********************************************************************/
		/// <summary>
		/// Fix agent settings (removed non-exiting ones and add unknown)
		/// plus tell the manager about which agents that are disabled
		/// </summary>
		/********************************************************************/
		private void FixAgentSettings(string prefix, Dictionary<Guid, bool> agentsEnableStatus, IEnumerable<AgentInfo> agents)
		{
			string section = prefix + " Agents";

			// Build lookup list
			Dictionary<Guid, AgentInfo> allAgents = agents.ToDictionary(agentInfo => agentInfo.TypeId, agentInfo => agentInfo);

			// Append the agents to the enable status dictionary, if not already there
			foreach (AgentInfo agentInfo in allAgents.Values)
				agentsEnableStatus.TryAdd(agentInfo.AgentId, false);

			// First comes the delete loop. It will scan the section and see
			// if the agent has been loaded and if it hasn't, the entry will
			// be removed from the section
			List<Guid> toRemove = new List<Guid>();
			foreach (AgentEntry agentEntry in ReadAgentEntry(section))
			{
				// Do we have the entry in the collection
				if (!allAgents.ContainsKey(agentEntry.TypeId))
				{
					// It doesn't, so remove the entry
					toRemove.Add(agentEntry.TypeId);
				}
			}

			// Remove all entries marked to be so
			foreach (Guid typeId in toRemove)
				userSettings.RemoveEntry(section, typeId.ToString("D"));

			// Now take all the loaded agents and add those which does not
			// exist in the settings file
			foreach (AgentInfo agentInfo in allAgents.Values)
			{
				// Does the agent already exists in the settings file?
				bool enabled = false;

				bool found = false;
				foreach (AgentEntry agentEntry in ReadAgentEntry(section))
				{
					if (agentInfo.TypeId == agentEntry.TypeId)
					{
						enabled = agentEntry.Enabled;
						agentInfo.Enabled = enabled;

						found = true;
						break;
					}
				}

				if (!found)
				{
					// The agent isn't in the settings file
					enabled = true;

					// Add a new entry in the settings file
					userSettings.SetBoolEntry(section, agentInfo.TypeId.ToString("D"), true);
				}

				if (enabled)
					agentsEnableStatus[agentInfo.AgentId] = true;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will read and parse a single agent entry in the section given
		/// </summary>
		/********************************************************************/
		private IEnumerable<AgentEntry> ReadAgentEntry(string section)
		{
			for (int i = 0; ; i++)
			{
				Guid typeId = Guid.Empty;
				bool enabled = false;

				try
				{
					// Try to read the entry
					string value = userSettings.GetStringEntry(section, i, out string id);
					if (string.IsNullOrEmpty(value))
						break;

					// Parse the entry value
					if (!bool.TryParse(value, out enabled))
						enabled = true;

					typeId = Guid.Parse(id);
				}
				catch (Exception)
				{
					// Ignore exception
					;
				}

				if (typeId != Guid.Empty)
					yield return new AgentEntry { TypeId = typeId, Enabled = enabled };
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will initialize the module handler and start it
		/// </summary>
		/********************************************************************/
		private void InitModuleHandler()
		{
			// Force the creation of the handle, because it is needed if
			// an error occur before the main window is opened
			CreateHandle();

			moduleHandler.Initialize(masterVolumeTrackBar.Value);
			moduleHandler.SetMuteStatus(muteCheckButton.Checked);
		}



		/********************************************************************/
		/// <summary>
		/// Will load and play the given module
		/// </summary>
		/********************************************************************/
		private void LoadAndPlayModule(int index, int subSong = -1, int startPos = -1)
		{
			if (index < moduleList.Items.Count)
				LoadAndPlayModule(moduleList.Items[index], subSong, startPos);
		}



		/********************************************************************/
		/// <summary>
		/// Will load and play the given module
		/// </summary>
		/********************************************************************/
		private void LoadAndPlayModule(ModuleListListItem listItem, int subSong = -1, int startPos = -1)
		{
			using (new SleepCursor())
			{
				bool ok = moduleHandler.LoadAndPlayModule(listItem, subSong, startPos);
				if (ok)
				{
					// Initialize other stuff in the window
					InitSubSongs();

					// Mark the item in the list
					ChangePlayItem(listItem);

					// Initialize controls
					InitControls();

					// Update database
					UpdateDatabase(listItem);

					// And refresh other windows
					RefreshWindows(true);
				}
				else
				{
					// Free loaded module
					StopAndFreeModule();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will play the module already loaded
		/// </summary>
		/********************************************************************/
		private void PlayNextModule(int index)
		{
			ModuleListListItem listItem = moduleList.Items[index];

			if (moduleHandler.PlayModule(listItem))
			{
				// Initialize other stuff in the window
				InitSubSongs();

				// Mark the item in the list
				ChangePlayItem(listItem);

				// Initialize controls
				InitControls();

				// Update database
				UpdateDatabase(listItem);

				// And refresh other windows
				RefreshWindows(true);
			}
			else
			{
				// Free loaded module
				StopAndFreeModule();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will stop the current playing module and free it
		/// </summary>
		/********************************************************************/
		private void StopAndFreeModule()
		{
			// Stop playing the module
			moduleHandler.StopAndFreeModule();

			// Stop the timers
			StopTimers();

			// Deselect the playing item
			ChangePlayItem(null);

			// Reset the position slider
			SetTrackBarValueFromPlayer(0);

			// Update the window controls
			InitControls();

			// Set the window title back to normal
			SetTitle();

			// Update the other windows
			RefreshWindows(false);

			// Clear SMTC metadata and set stopped status
			systemMediaTransportControlsService?.ClearMetadata();
			systemMediaTransportControlsService?.UpdatePlaybackStatus(global::Windows.Media.MediaPlaybackStatus.Stopped);
		}



		/********************************************************************/
		/// <summary>
		/// Will start to play the song given
		/// </summary>
		/********************************************************************/
		private void StartSong(int newSong)
		{
			// First stop any timers
			StopTimers();

			// Now tell the module handler to switch song
			if (moduleHandler.StartSong(playItem, newSong))
			{
				startedSubSong = newSong;

				// Initialize all the controls
				InitControls();

				// Refresh all windows
				RefreshWindows(false);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Update the database
		/// </summary>
		/********************************************************************/
		private void UpdateDatabase(ModuleListListItem listItem)
		{
			// Update database if enabled
			if (optionSettings.UseDatabase)
			{
				if (listItem.ListItem is IStreamModuleListItem)
					return;

				ModuleDatabaseInfo moduleDatabaseInfo = database.RetrieveInformation(listItem.ListItem.Source);
				if (moduleDatabaseInfo != null)
					moduleDatabaseInfo = new ModuleDatabaseInfo(moduleHandler.PlayingModuleInformation.SongTotalTime, moduleDatabaseInfo.ListenCount + 1, DateTime.Now);
				else
					moduleDatabaseInfo = new ModuleDatabaseInfo(moduleHandler.PlayingModuleInformation.SongTotalTime, 1, DateTime.Now);

				database.StoreInformation(listItem.ListItem.Source, moduleDatabaseInfo);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will change the module position
		/// </summary>
		/********************************************************************/
		private void SetPosition(int newPosition)
		{
			if (playItem != null)
			{
				if (newPosition != moduleHandler.PlayingModuleInformation.SongPosition)
				{
					// Change the position
					moduleHandler.SetSongPosition(newPosition);

					// Sync the cached percent and the slider with the new
					// player position. Skipped automatically while the user
					// is dragging the slider, so the thumb stays under the mouse
					UpdatePositionFromPlayer();

					// Show it to the user
					PrintInfo();
				}
			}
		}



		/********************************************************************/
		/// <summary>
		/// Recalculate the cached position percent from the player and
		/// update the position slider accordingly
		/// </summary>
		/********************************************************************/
		private void UpdatePositionFromPlayer()
		{
			if (!moduleHandler.IsModuleLoaded)
				return;

			// While the user is dragging the slider, leave it alone — the
			// thumb should follow the mouse, not the player
			if (userInteractingWithTrackBar)
				return;

			ModuleInfoFloating playingModuleInfo = moduleHandler.PlayingModuleInformation;
			int songLength = playingModuleInfo.SongLength;

			if (songLength > 0)
			{
				int percent = playingModuleInfo.SongPosition * 100 / songLength;
				if (percent > 100)
					percent = 100;

				SetTrackBarValueFromPlayer(percent);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Update the cached percent and the position slider from a
		/// player-driven source, suppressing the user-input handler
		/// </summary>
		/********************************************************************/
		private void SetTrackBarValueFromPlayer(int percent)
		{
			currentPositionPercent = percent;

			if (positionTrackBar.Value == percent)
				return;

			updatingTrackBarFromPlayer = true;
			try
			{
				positionTrackBar.Value = percent;
			}
			finally
			{
				updatingTrackBarFromPlayer = false;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Handle position changed event
		/// </summary>
		/********************************************************************/
		private void HandlePositionChanged()
		{
			BeginInvoke(() =>
			{
				// Refresh the cached percent and the slider from the player
				UpdatePositionFromPlayer();

				// Print the information
				PrintInfo();

				// If module loop is off and double buffering is enabled,
				// check if it's time to load the next module in the list,
				// except if "next sub-song" option is enabled and not playing
				// the last sub-song
				if (!loopCheckButton.Checked && moduleSettings.DoubleBuffering && ((moduleSettings.ModuleEnd != ModuleSettings.ModuleEndAction.NextSubSong) || ((startedSubSong + 1) == moduleHandler.StaticModuleInformation.MaxSongNumber)))
				{
					// Is the file already loaded?
					if (!moduleHandler.IsDoubleBufferingModuleLoaded && (playItem != null))
					{
						// Everything is enabled, check if it's time to load
						int songLength = moduleHandler.PlayingModuleInformation.SongLength;
						int earlyLoad = moduleSettings.DoubleBufferingEarlyLoad;
						ModuleSettings.ModuleListEndAction listEnd = moduleSettings.ModuleListEnd;
						int newPos = moduleHandler.PlayingModuleInformation.SongPosition;

						if ((songLength > 0) && (newPos >= (songLength - earlyLoad)))
						{
							// Check to see if we have to load the module
							int curPlay = moduleList.Items.IndexOf(playItem);
							int count = moduleList.Items.Count;

							// Are we at the end of the list?
							bool load = true;
							int newPlay = 0;

							if ((curPlay + 1) == count)
							{
								if ((count == 1) || (listEnd != ModuleSettings.ModuleListEndAction.JumpToStart))
									load = false;
							}
							else
							{
								// Just go to the next module
								newPlay = curPlay + 1;
							}

							// Load next module
							if (load)
							{
								using (new SleepCursor())
								{
									// If output agent has changed, do not load the module
									if (moduleHandler.OutputAgentInfo.Enabled && (moduleHandler.OutputAgentInfo.TypeId == soundSettings.OutputAgent))
										moduleHandler.LoadAndInitModule(moduleList.Items[newPlay], showError: false);
								}
							}
						}
					}
				}
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle sub-song changed event
		/// </summary>
		/********************************************************************/
		private void HandleSubSongChanged()
		{
			BeginInvoke(() =>
			{
				SetTimeOnItem(playItem, moduleHandler.PlayingModuleInformation.SongTotalTime);
				UpdatePositionFromPlayer();
				PrintInfo();
				UpdateTapeDeck();
			});
		}



		/********************************************************************/
		/// <summary>
		/// Handle end reached event
		/// </summary>
		/********************************************************************/
		private void HandleEndReached()
		{
			BeginInvoke((ModuleListListItem itemToEnd) =>
			{
				lock (processingEndReached)
				{
					if ((playItem != null) && (playItem == itemToEnd))
					{
						// Check to see if there is module loop on
						if (loopCheckButton.Checked)
						{
							// It is, so update the position as well, so it starts over
							HandlePositionChanged();
						}
						else
						{
							if (moduleSettings.ModuleEnd == ModuleSettings.ModuleEndAction.NextSubSong)
							{
								if ((startedSubSong + 1) < moduleHandler.StaticModuleInformation.MaxSongNumber)
								{
									startedSubSong++;

									StartSong(startedSubSong);
									return;
								}
							}

							bool loadNext = true;

							// Get the number of modules in the list
							int count = moduleList.Items.Count;

							// Get the index of the current playing module
							int curPlay = moduleList.Items.IndexOf(playItem);

							// The next module to load
							int newPlay = curPlay + 1;

							// Test to see if we are at the end of the list
							if (newPlay == count)
							{
								// We are, now check what we have to do
								ModuleSettings.ModuleListEndAction listEnd = moduleSettings.ModuleListEnd;

								if (listEnd == ModuleSettings.ModuleListEndAction.Eject)
								{
									// Eject the module
									StopAndFreeModule();
									loadNext = false;
								}
								else
								{
									if ((count == 1) || (listEnd == ModuleSettings.ModuleListEndAction.Loop))
										loadNext = false;
									else
										newPlay = 0;
								}
							}

							// Should we load the next module?
							if (loadNext)
							{
								if (moduleSettings.DoubleBuffering && moduleHandler.IsDoubleBufferingModuleLoaded)
								{
									// Double buffering is on and the next module has already been loaded, so just
									// start to play it
									PlayNextModule(newPlay);
								}
								else
								{
									// Free the module
									StopAndFreeModule();

									// Load the module
									LoadAndPlayModule(newPlay);
								}
							}
						}
					}
				}
			}, playItem);
		}
		#endregion

		#region File handling
		/********************************************************************/
		/// <summary>
		/// Will append the given file to the list given
		/// </summary>
		/********************************************************************/
		private void AddSingleFileToList(string fileName, List<ModuleListListItem> list, string[] listExtensions, string[] archiveExtensions, bool checkForList)
		{
			try
			{
				IPlaylist playlist = null;

				string extension = Path.GetExtension(fileName);
				if (!string.IsNullOrEmpty(extension))
					extension = extension.Substring(1).ToLower();

				if (extension == "lnk")
				{
					fileName = FindFileNameFromShortcut(fileName);

					extension = Path.GetExtension(fileName);
					if (!string.IsNullOrEmpty(extension))
						extension = extension.Substring(1).ToLower();
				}

				if (checkForList)
				{
					if (listExtensions.Contains(extension))
					{
						using (FileStream fs = File.OpenRead(fileName))
						{
							playlist = playlistFactory.GetPlaylist(fs, extension);
							if (playlist != null)
							{
								foreach (PlaylistFileInfo info in playlist.LoadList(Path.GetDirectoryName(fileName), fs, extension))
									list.Add(listItemMapper.Convert(info));
							}
						}
					}
				}

				if (playlist == null)
				{
					if (archiveExtensions.Contains(extension))
					{
						// Check if the file is an archive
						bool isArchive = archiveDetector.IsArchive(fileName);
						if (isArchive)
						{
							foreach (string archiveFileName in archiveDetector.GetEntries(fileName))
								list.Add(new ModuleListListItem(new ArchiveFileModuleListItem(archiveFileName)));
						}
						else
						{
							// Just a plain file
							list.Add(new ModuleListListItem(new SingleFileModuleListItem(fileName)));
						}
					}
					else
					{
						// Just a plain file
						list.Add(new ModuleListListItem(new SingleFileModuleListItem(fileName)));
					}
				}
			}
			catch (Exception ex)
			{
				// Show error
				ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_ADD_ITEMS, ex.Message));
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will append all the files inside the given directory to the list
		/// given
		/// </summary>
		/********************************************************************/
		private void AddDirectoryToList(string directory, List<ModuleListListItem> list, string[] listExtensions, string[] archiveExtensions, bool checkForList)
		{
			// First go through all the files
			foreach (string fileName in Directory.EnumerateFiles(directory))
				AddSingleFileToList(fileName, list, listExtensions, archiveExtensions, checkForList);

			// Now go through all the directories
			foreach (string directoryName in Directory.EnumerateDirectories(directory))
				AddDirectoryToList(directoryName, list, listExtensions, archiveExtensions, checkForList);
		}



		/********************************************************************/
		/// <summary>
		/// Will try to get the file name from a shortcut
		/// </summary>
		/********************************************************************/
		private string FindFileNameFromShortcut(string fileName)
		{
			string pathOnly = Path.GetDirectoryName(fileName);
			string fileNameOnly = Path.GetFileName(fileName);

			Shell32.Shell shell = new Shell32.Shell();
			Shell32.Folder folder = shell.NameSpace(pathOnly);
			Shell32.FolderItem folderItem = folder.ParseName(fileNameOnly);

			if ((folderItem == null) || !folderItem.IsLink)
				return fileName;

			return ((Shell32.ShellLinkObject)folderItem.GetLink).Path;
		}



		/********************************************************************/
		/// <summary>
		/// Will show the file dialog where the user can select the modules
		/// to put in the module list
		/// </summary>
		/********************************************************************/
		private DialogResult ShowModuleFileDialog()
		{
			// Create the dialog if not already created
			if (moduleFileDialog == null)
			{
				moduleFileDialog = new OpenFileDialog();
				moduleFileDialog.InitialDirectory = pathSettings.Modules;
				moduleFileDialog.Multiselect = true;
			}

			DialogResult result = moduleFileDialog.ShowDialog();
			if (result == DialogResult.OK)
				moduleFileDialog.InitialDirectory = null;   // Clear so it won't start in the initial directory again, but in current directory next time it is opened

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will show the directory dialog where the user can select a
		/// directory to put in the module list
		/// </summary>
		/********************************************************************/
		private DialogResult ShowModuleDirectoryDialog()
		{
			// Create the dialog if not already created
			if (moduleDirectoryDialog == null)
			{
				moduleDirectoryDialog = new FolderBrowserDialog();
				moduleDirectoryDialog.InitialDirectory = pathSettings.Modules;
			}

			DialogResult result = moduleDirectoryDialog.ShowDialog();
			if (result == DialogResult.OK)
				moduleDirectoryDialog.InitialDirectory = null;   // Clear so it won't start in the initial directory again, but in current directory next time it is opened

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will show the file dialog where the user can select where to
		/// load the module list
		/// </summary>
		/********************************************************************/
		private DialogResult ShowLoadListFileDialog()
		{
			// Create the dialog if not already created
			if (loadListFileDialog == null)
			{
				loadListFileDialog = new OpenFileDialog();
				loadListFileDialog.InitialDirectory = pathSettings.ModuleList;
				loadListFileDialog.DefaultExt = "npml";
				loadListFileDialog.Filter = "List files|*.npml";
			}

			DialogResult result = loadListFileDialog.ShowDialog();
			if (result == DialogResult.OK)
				loadListFileDialog.InitialDirectory = null; // Clear so it won't start in the initial directory again, but in current directory next time it is opened

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will show the file dialog where the user can select where to
		/// save the module list
		/// </summary>
		/********************************************************************/
		private DialogResult ShowSaveListFileDialog()
		{
			// Create the dialog if not already created
			if (saveListFileDialog == null)
			{
				saveListFileDialog = new SaveFileDialog();
				saveListFileDialog.InitialDirectory = pathSettings.ModuleList;
				saveListFileDialog.DefaultExt = "npml";
				saveListFileDialog.Filter = "List files|*.npml";
			}

			DialogResult result = saveListFileDialog.ShowDialog();
			if (result == DialogResult.OK)
				saveListFileDialog.InitialDirectory = null; // Clear so it won't start in the initial directory again, but in current directory next time it is opened

			return result;
		}



		/********************************************************************/
		/// <summary>
		/// Will load a module list into the list at the index given
		/// </summary>
		/********************************************************************/
		private void LoadModuleList(string fileName, int index = -1)
		{
			try
			{
				string extension = Path.GetExtension(fileName);
				if (!string.IsNullOrEmpty(extension))
					extension = extension.Substring(1).ToLower();

				using (FileStream fs = File.OpenRead(fileName))
				{
					IPlaylist playlist = playlistFactory.GetPlaylist(fs, extension);
					if (playlist == null)
						ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_UNKNOWN_LIST_FORMAT, fileName));
					else
					{
						List<ModuleListListItem> tempList = new List<ModuleListListItem>();

						foreach (PlaylistFileInfo info in playlist.LoadList(Path.GetDirectoryName(fileName), fs, extension))
							tempList.Add(listItemMapper.Convert(info));

						int currentCount = moduleList.Items.Count;

						moduleList.BeginUpdate();

						try
						{
							if (index == -1)
								moduleList.Items.AddRange(tempList);
							else
							{
								for (int i = tempList.Count - 1; i >= 0; i--)
									moduleList.Items.Insert(index, tempList[i]);
							}
						}
						finally
						{
							moduleList.EndUpdate();
						}

						// Update the controls
						UpdateControls();

						// Tell the file scanner to scan the new items
						fileScanner.ScanItems(moduleList.Items.Skip(index == -1 ? currentCount : index).Take(tempList.Count));
					}
				}
			}
			catch (Exception ex)
			{
				// Show error
				ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_LOAD_LIST, ex.Message));
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will save the whole module list to an NPML file
		/// </summary>
		/********************************************************************/
		private void SaveModuleList(string fileName)
		{
			try
			{
				IPlaylist playlist = playlistFactory.GetPlaylistByType(PlaylistType.Npml);
				playlist.SaveList(fileName, GetModuleList());
			}
			catch (Exception ex)
			{
				// Show error
				ShowSimpleErrorMessage(string.Format(Resources.IDS_ERR_SAVE_LIST, ex.Message));
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will return an enumerator returning all the module list items
		/// </summary>
		/********************************************************************/
		private IEnumerable<PlaylistFileInfo> GetModuleList()
		{
			foreach (ModuleListListItem listItem in moduleList.Items)
				yield return listItemMapper.Convert(listItem);
		}



		/********************************************************************/
		/// <summary>
		/// Open the search popup
		/// </summary>
		/********************************************************************/
		private void OpenSearchPopup(string initialText)
		{
			// Position and size the popup to match the module list
			searchPopupControl.Location = moduleList.Location;
			searchPopupControl.Size = moduleList.Size;

			// Show the popup and bring to front
			searchPopupControl.Visible = true;
			searchPopupControl.BringToFront();

			// Apply list number setting
			searchPopupControl.EnableListNumber(optionSettings.ShowListNumber);

			// Set data source
			searchPopupControl.SetDataSource(moduleList.Items);

			// Set initial search text (also sets focus and starts search)
			searchPopupControl.SetInitialText(initialText);
		}






		/********************************************************************/
		/// <summary>
		/// Is called when user selects an item in search popup
		/// </summary>
		/********************************************************************/
		private void SearchPopup_ItemSelected(object sender, ModuleListListItem selectedItem)
		{
			if (selectedItem == null)
				return;

			// Hide the popup
			searchPopupControl.Visible = false;

			// Find the selected module in the main list
			int index = moduleList.Items.IndexOf(selectedItem);
			if (index >= 0)
			{
				// Found the module, play it
				StopAndFreeModule();
				LoadAndPlayModule(index);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Is called when search is cancelled
		/// </summary>
		/********************************************************************/
		private void SearchPopup_SearchCancelled(object sender, EventArgs e)
		{
			searchPopupControl.Visible = false;
			moduleList.Focus();
		}



		/********************************************************************/
		/// <summary>
		/// Is called when search popup loses focus
		/// </summary>
		/********************************************************************/
		private void SearchPopupControl_Leave(object sender, EventArgs e)
		{
			// Close the popup when focus leaves
			if (searchPopupControl.Visible)
			{
				searchPopupControl.Visible = false;
				moduleList.Focus();
			}
		}
		#endregion

		#region Timers
		/********************************************************************/
		/// <summary>
		/// Will start all the timers
		/// </summary>
		/********************************************************************/
		private void StartTimers(bool resetTimes)
		{
			// Start the playing timer
			if (resetTimes)
			{
				timeOccurred = new TimeSpan(0);

				if ((moduleHandler.PlayingModuleInformation.DurationInfo == null) && moduleSettings.NeverEnding)
				{
					neverEndingTimeout = new TimeSpan(moduleSettings.NeverEndingTimeout * TimeSpan.TicksPerSecond);
					neverEndingStarted = true;
				}
				else
					neverEndingStarted = false;
			}

			// Start the never ending timer if needed
			if (neverEndingStarted)
			{
				neverEndingTimer.Interval = (int)(neverEndingTimeout - timeOccurred).TotalMilliseconds;
				neverEndingTimer.Start();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will stop all the timers
		/// </summary>
		/********************************************************************/
		private void StopTimers()
		{
			neverEndingTimer.Stop();
		}
		#endregion

		#region Module list methods
		/********************************************************************/
		/// <summary>
		/// Will add all the given files to the module list
		/// </summary>
		/********************************************************************/
		private void AddFilesToList(string[] files, int startIndex = -1, bool checkForList = false)
		{
			List<ModuleListListItem> itemList = new List<ModuleListListItem>();

			string[] listExtensions = playlistFactory.GetExtensions();
			string[] archiveExtensions = archiveDetector.GetExtensions();

			foreach (string file in files)
			{
				if (Directory.Exists(file))
				{
					// It's a directory, so add all files inside it
					AddDirectoryToList(file, itemList, listExtensions, archiveExtensions, checkForList);
				}
				else
				{
					// It's a file
					AddSingleFileToList(file, itemList, listExtensions, archiveExtensions, checkForList);
				}
			}

			int currentCount = moduleList.Items.Count;

			// Add the items to the list
			moduleList.BeginUpdate();

			try
			{
				if (startIndex == -1)
					moduleList.Items.AddRange(itemList);
				else
				{
					for (int i = itemList.Count - 1; i >= 0; i--)
						moduleList.Items.Insert(startIndex, itemList[i]);
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}

			// Update the controls
			UpdateControls();

			// Tell the file scanner to scan the new items
			fileScanner.ScanItems(moduleList.Items.Skip(startIndex == -1 ? currentCount : startIndex).Take(itemList.Count));
		}



		/********************************************************************/
		/// <summary>
		/// Will add the given module list items to the module list
		/// </summary>
		/********************************************************************/
		private void AddItemsToList(ModuleListListItem[] items, bool clearAndPlay)
		{
			moduleList.BeginUpdate();

			try
			{
				if (clearAndPlay)
				{
					// Free any playing module
					StopAndFreeModule();

					EmptyList();
				}

				moduleList.Items.AddRange(items);

				// Add time from each item
				listTime += new TimeSpan(items.Where(x => x.HaveTime).Select(x => x.Duration).Sum(x => x.Ticks));

				if (clearAndPlay)
				{
					// Load the module
					LoadAndPlayModule(0);
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}

			// Update the controls
			UpdateControls();
		}



		/********************************************************************/
		/// <summary>
		/// Will remove all the items from the module list
		/// </summary>
		/********************************************************************/
		private void EmptyList()
		{
			// Clear the module list
			moduleList.Items.Clear();

			// Tell scanner to stop
			fileScanner.ClearQueue();

			// Clear the time variables
			listTime = TimeSpan.Zero;
			selectedTime = TimeSpan.Zero;

			// And update the window
			UpdateControls();

			// Clear the random list
			randomList.Clear();
		}



		/********************************************************************/
		/// <summary>
		/// Will remove all the selected items from the list
		/// </summary>
		/********************************************************************/
		private void RemoveSelectedItems()
		{
			moduleList.BeginUpdate();

			try
			{
				// Safe check
				if (moduleList.SelectedIndexes.Count == 0)
					return;

				// Remember which item to select, after removing is done
				int indexToSelect = moduleList.SelectedIndexes[moduleList.SelectedIndexes.Count - 1] - moduleList.SelectedIndexes.Count + 1;

				// Remove all the selected module items
				foreach (int index in moduleList.SelectedIndexes.Reverse())  // Take the items in reverse order, which is done via a copy of the selected items
				{
					ModuleListListItem listItem = moduleList.Items[index];

					// If the item is the one that is playing, stop it
					if (listItem.IsPlaying)
					{
						playItem = null;

						StopAndFreeModule();
						moduleHandler.FreeAllModules();
					}

					// Subtract the item time from the list
					RemoveItemTimeFromList(listItem);

					moduleList.Items.Remove(listItem);
				}

				if (moduleList.Items.Count > 0)
				{
					if (indexToSelect >= moduleList.Items.Count)
						indexToSelect = moduleList.Items.Count - 1;

					moduleList.SelectedIndex = indexToSelect;
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will move all the selected items one index up
		/// </summary>
		/********************************************************************/
		private void MoveSelectedItemsUp()
		{
			moduleList.BeginUpdate();

			try
			{
				int previousSelected = -1;
				bool previousMoved = false;

				foreach (int selected in moduleList.SelectedIndexes)
				{
					if ((selected > 0) && (((selected - 1) != previousSelected) || previousMoved))
					{
						MoveItem(selected, selected - 1);
						previousMoved = true;
					}
					else
						previousMoved = false;

					previousSelected = selected;
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will move all the selected items one index up
		/// </summary>
		/********************************************************************/
		private void MoveSelectedItemsDown()
		{
			moduleList.BeginUpdate();

			try
			{
				int previousSelected = -1;
				bool previousMoved = false;
				int listCount = moduleList.Items.Count;

				foreach (int selected in moduleList.SelectedIndexes.Reverse())   // Take the items in reverse order, which is done via a copy of the selected items
				{
					if (((selected + 1) < listCount) && (((selected + 1) != previousSelected) || previousMoved))
					{
						MoveItem(selected, selected + 1);
						previousMoved = true;
					}
					else
						previousMoved = false;

					previousSelected = selected;
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will move all the selected items to the top of the list
		/// </summary>
		/********************************************************************/
		private void MoveSelectedItemsToTop()
		{
			moduleList.BeginUpdate();

			try
			{
				// Move all the items
				int index = 0;

				foreach (int selected in moduleList.SelectedIndexes)
				{
					MoveItem(selected, index);
					index++;
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will move all the selected items to the bottom of the list
		/// </summary>
		/********************************************************************/
		private void MoveSelectedItemsToBottom()
		{
			moduleList.BeginUpdate();

			try
			{
				// Move all the items
				int listCount = moduleList.Items.Count;
				int index = 0;

				foreach (int selected in moduleList.SelectedIndexes.Reverse())   // Take the items in reverse order, which is done via a copy of the selected items
				{
					MoveItem(selected, listCount - index - 1);
					index++;
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will shuffle the entire list
		/// </summary>
		/********************************************************************/
		private void ShuffleList()
		{
			moduleList.BeginUpdate();

			try
			{
				// Get the number of items
				int total = moduleList.Items.Count;

				// Do we have enough items in the list?
				if (total > 1)
				{
					// Create a new resulting list
					List<ModuleListListItem> newList = new List<ModuleListListItem>();

					// Make a copy of all the items in the list
					List<ModuleListListItem> tempList = new List<ModuleListListItem>(moduleList.Items);

					// Well, if a module is playing, we want to
					// place that module in the top of the list
					if (playItem != null)
					{
						// Find the item index
						int index = moduleList.Items.IndexOf(playItem);

						// Move the item to the new list
						newList.Add(tempList[index]);
						tempList.RemoveAt(index);

						// One item less to shuffle
						total--;
					}

					// Ok, now it's time to shuffle
					for (; total > 0; total--)
					{
						// Find a random item and add it to the new list +
						// remove it from the old one
						int index = RandomGenerator.GetRandomNumber(total);

						// Move the item to the new list
						newList.Add(tempList[index]);
						tempList.RemoveAt(index);
					}

					// Copy the new list into the list control
					moduleList.Items.Clear();
					moduleList.Items.AddRange(newList);
				}
			}
			finally
			{
				moduleList.EndUpdate();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Will move a item in the list
		/// </summary>
		/********************************************************************/
		private void MoveItem(int from, int to)
		{
			ModuleListListItem listItem = moduleList.Items[from];
			moduleList.Items.RemoveAt(from);
			moduleList.Items.Insert(to, listItem);

			// Keep selection
			moduleList.SetSelected(to, true);
		}



		/********************************************************************/
		/// <summary>
		/// Will save the whole module list as a remember list
		/// </summary>
		/********************************************************************/
		private void RememberModuleList(int selected, int position, int song)
		{
			try
			{
				string fileName = Path.Combine(platformPath.SettingsPath, "___RememberList.npml");
				RememberListSettings infoSettings = applicationContext.Container.GetInstance<RememberListSettings>();

				// Delete the file if it exists
				if (File.Exists(fileName))
					File.Delete(fileName);

				infoSettings.DeleteSettings();

				// Check if we should write the module list
				if (optionSettings.RememberList && (moduleList.Items.Count > 0))
				{
					// Save the module list
					SaveModuleList(fileName);

					if (optionSettings.RememberListPosition)
					{
						infoSettings.ListPosition = selected;

						if (optionSettings.RememberModulePosition)
						{
							infoSettings.ModulePosition = position;
							infoSettings.SubSong = song;
						}

						infoSettings.SaveSettings();
					}
				}
			}
			catch (Exception)
			{
				// Ignore any kind of exception
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return the physical file represented by the module list item
		/// </summary>
		/********************************************************************/
		private static string GetPhysicalFilePath(IModuleListItem listItem)
		{
			if (listItem is SingleFileModuleListItem)
				return listItem.Source;

			if (listItem is ArchiveFileModuleListItem)
				return ArchivePath.GetArchiveName(listItem.Source);

			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Return all selected files, or null if an item is not a physical
		/// non-archive file
		/// </summary>
		/********************************************************************/
		private string[] GetSelectedPhysicalFileNames()
		{
			HashSet<string> fileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

			foreach (ModuleListListItem selectedItem in moduleList.SelectedItems)
			{
				if ((selectedItem.ListItem is not SingleFileModuleListItem fileItem) || !File.Exists(fileItem.Source))
					return null;

				fileNames.Add(fileItem.Source);
			}

			return fileNames.Count > 0 ? fileNames.ToArray() : null;
		}
		#endregion

		#region Module list - context menu
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private void UpdateModuleListExplorerCommandMenus(bool hasSelection, bool fileActionsVisible)
		{
			if (moduleListExplorerCommandMenus.Count == 0)
				return;

			string[] fileNames = fileActionsVisible && hasSelection ? GetSelectedPhysicalFileNames() : null;
			foreach (ExplorerCommandToolStripMenu commandMenu in moduleListExplorerCommandMenus)
			{
				if (fileNames != null)
					commandMenu.Update(Handle, fileNames);
				else
					commandMenu.Clear();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Release all configured Explorer command menus
		/// </summary>
		/********************************************************************/
		private void DisposeModuleListExplorerCommandMenus()
		{
			foreach (ExplorerCommandToolStripMenu commandMenu in moduleListExplorerCommandMenus)
				commandMenu.Dispose();

			moduleListExplorerCommandMenus.Clear();
		}
		#endregion

		#region Module Library
		/********************************************************************/
		/// <summary>
		/// Find a module in the module list by file path
		/// </summary>
		/********************************************************************/
		public ModuleListListItem FindModuleInList(string filePath)
		{
			if (string.IsNullOrEmpty(filePath))
				return null;

			foreach (ModuleListListItem item in moduleList.Items)
			{
				if (string.Equals(item.ListItem.Source, filePath, StringComparison.OrdinalIgnoreCase))
					return item;
			}

			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Get all file paths currently in the playlist as a HashSet for
		/// fast lookup
		/// </summary>
		/********************************************************************/
		public HashSet<string> GetPlaylistPathsAsHashSet()
		{
			return new HashSet<string>(
				moduleList.Items.Select(item => item.ListItem.Source),
				StringComparer.OrdinalIgnoreCase);
		}



		/********************************************************************/
		/// <summary>
		/// Select and play the given module list item
		/// </summary>
		/********************************************************************/
		public void SelectAndPlayModule(ModuleListListItem listItem)
		{
			if (listItem == null)
				return;

			int index = moduleList.Items.IndexOf(listItem);
			if (index != -1)
			{
				// Stop playing any modules first (like in MouseDoubleClick)
				StopAndFreeModule();

				moduleList.SelectedIndex = index;
				moduleList.Focus();
				LoadAndPlayModule(listItem);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Add files to module list from ModLibrary with play
		/// immediately option
		/// </summary>
		/********************************************************************/
		public void AddFilesToModuleList(string[] files, bool playImmediately)
		{
			AddFilesToList(files, -1, false);

			if (playImmediately && (files.Length > 0))
			{
				// Find and play the first added module
				ModuleListListItem item = FindModuleInList(files[0]);
				if (item != null)
					SelectAndPlayModule(item);
			}
		}
		#endregion

		#endregion

		#region Equalizer
		/********************************************************************/
		/// <summary>
		/// Event handler for the equalizer button click
		/// </summary>
		/********************************************************************/
		private void EqualizerButton_Click(object sender, EventArgs e)
		{
			if (IsEqualizerWindowOpen())
			{
				if (equalizerWindow.WindowState == FormWindowState.Minimized)
					equalizerWindow.WindowState = FormWindowState.Normal;

				equalizerWindow.Activate();
			}
			else
			{
				equalizerWindow = formCreatorService.GetFormInstance<EqualizerWindowForm>();
				equalizerWindow.Disposed += (o, args) => { equalizerWindow = null; };
				equalizerWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Open the Equalizer window if configured to
		/// </summary>
		/********************************************************************/
		private void OpenEqualizerWindow()
		{
			if (mainWindowSettings.OpenEqualizerWindow)
			{
				equalizerWindow = formCreatorService.GetFormInstance<EqualizerWindowForm>();
				equalizerWindow.Show();
			}
		}



		/********************************************************************/
		/// <summary>
		/// Close the Equalizer window
		/// </summary>
		/********************************************************************/
		private void CloseEqualizerWindow()
		{
			bool openAgain = IsEqualizerWindowOpen();
			if (openAgain)
				equalizerWindow.Close();

			equalizerWindow = null;
			mainWindowSettings.OpenEqualizerWindow = openAgain;
		}
		#endregion

	}
}
