/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Containers.Events;
using Polycode.NostalgicPlayer.Kit.Containers.Flags;
using Polycode.NostalgicPlayer.Kit.Containers.Types;
using Polycode.NostalgicPlayer.Kit.Interfaces.Agents.Players;

namespace Polycode.NostalgicPlayer.Kit.Bases
{
	/// <summary>
	/// Base class that can be used for module player agents
	/// </summary>
	public abstract class ModulePlayerAgentBase : PlayerAgentBase, IModulePlayerAgent
	{
		private static readonly SubSongInfo subSongInfo = new SubSongInfo(1, 0);

		private readonly List<EventArgs> events = new List<EventArgs>();

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		protected ModulePlayerAgentBase()
		{
			VirtualChannels = null;
			PlayingFrequency = 50.0f;
		}

		#region IModulePlayerAgent implementation
		/********************************************************************/
		/// <summary>
		/// Return some flags telling what the player supports
		/// </summary>
		/********************************************************************/
		public virtual ModulePlayerSupportFlag SupportFlags => ModulePlayerSupportFlag.None;



		/********************************************************************/
		/// <summary>
		/// Will load the file into memory
		/// </summary>
		/********************************************************************/
		public abstract AgentResult Load(PlayerFileInfo fileInfo, out string errorMessage);



		/********************************************************************/
		/// <summary>
		/// Return a string containing a warning string. If there is no
		/// warning, an empty string is returned
		/// </summary>
		/********************************************************************/
		public virtual string GetWarning()
		{
			return string.Empty;
		}



		/********************************************************************/
		/// <summary>
		/// Initializes the player
		/// </summary>
		/********************************************************************/
		public virtual bool InitPlayer(out string errorMessage)
		{
			errorMessage = string.Empty;

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup the player
		/// </summary>
		/********************************************************************/
		public virtual void CleanupPlayer()
		{
		}



		/********************************************************************/
		/// <summary>
		/// Initializes the current song
		/// </summary>
		/********************************************************************/
		public virtual bool InitSound(int songNumber, out string errorMessage)
		{
			errorMessage = string.Empty;

			return true;
		}



		/********************************************************************/
		/// <summary>
		/// Cleanup the current song
		/// </summary>
		/********************************************************************/
		public virtual void CleanupSound()
		{
		}



		/********************************************************************/
		/// <summary>
		/// This is the main player method
		/// </summary>
		/********************************************************************/
		public abstract void Play();



		/********************************************************************/
		/// <summary>
		/// Return which speakers the player uses
		/// </summary>
		/********************************************************************/
		public virtual SpeakerFlag SpeakerFlags => SpeakerFlag.FrontLeft | SpeakerFlag.FrontRight;



		/********************************************************************/
		/// <summary>
		/// Return information about sub-songs
		/// </summary>
		/********************************************************************/
		public virtual SubSongInfo SubSongs => subSongInfo;



		/********************************************************************/
		/// <summary>
		/// Tells which virtual channels the play want to use
		/// </summary>
		/********************************************************************/
		public virtual VirtualChannelType VirtualChannelType => VirtualChannelType.Module;



		/********************************************************************/
		/// <summary>
		/// Return the number of channels the module want to reserve
		/// </summary>
		/********************************************************************/
		public virtual int VirtualChannelCount => ModuleChannelCount;



		/********************************************************************/
		/// <summary>
		/// Return the number of channels the module use
		/// </summary>
		/********************************************************************/
		public virtual int ModuleChannelCount => 4;



		/********************************************************************/
		/// <summary>
		/// Returns all the instruments available in the module. If none,
		/// null is returned
		/// </summary>
		/********************************************************************/
		public virtual IEnumerable<InstrumentInfo> Instruments => null;



		/********************************************************************/
		/// <summary>
		/// Returns all the samples available in the module. If none, null
		/// is returned
		/// </summary>
		/********************************************************************/
		public virtual IEnumerable<SampleInfo> Samples => null;



		/********************************************************************/
		/// <summary>
		/// Holds all the virtual channel instances used to play the samples
		/// </summary>
		/********************************************************************/
		public VirtualChannelInfo VirtualChannels
		{
			get; set;
		}



		/********************************************************************/
		/// <summary>
		/// Return an effect master instance if the player adds extra mixer
		/// effects to the output
		/// </summary>
		/********************************************************************/
		public virtual IEffectMaster EffectMaster => null;



		/********************************************************************/
		/// <summary>
		/// Return the current playing frequency
		/// </summary>
		/********************************************************************/
		public virtual float PlayingFrequency
		{
			get; protected set;
		}



		/********************************************************************/
		/// <summary>
		/// Return the current state of the Amiga filter
		/// </summary>
		/********************************************************************/
		public bool AmigaFilter
		{
			get; protected set;
		} = false;



		/********************************************************************/
		/// <summary>
		/// Event called when the player change sub-song
		/// </summary>
		/********************************************************************/
		public event SubSongChangedEventHandler SubSongChanged;
		#endregion

		#region IEvent implementation
		/********************************************************************/
		/// <summary>
		/// Return all events that needs to be triggered from the player
		/// </summary>
		/********************************************************************/
		public virtual EventArgs[] GetTriggeredEvents()
		{
			EventArgs[] result = events.ToArray();
			events.Clear();

			return result;
		}
		#endregion

		#region Helper methods
		/********************************************************************/
		/// <summary>
		/// Call this every time your player change the sub-song
		/// </summary>
		/********************************************************************/
		protected void OnSubSongChanged(SubSongChangedEventArgs e)
		{
			if (!doNotTrigEvents && (SubSongChanged != null))
				SubSongChanged(this, e);
		}



		/********************************************************************/
		/// <summary>
		/// Calculates the frequency from the BPM you give and change the
		/// playing speed
		/// </summary>
		/********************************************************************/
		protected void SetBpmTempo(ushort bpm)
		{
			PlayingFrequency = bpm / 2.5f;
		}



		/********************************************************************/
		/// <summary>
		/// Calculates the frequency from an Amiga CIA value and change the
		/// playing speed
		/// </summary>
		/********************************************************************/
		protected void SetCiaTimerTempo(ushort ciaTimerValue)
		{
			PlayingFrequency = 709379.0f / ciaTimerValue;
		}



		/********************************************************************/
		/// <summary>
		/// Return the frequency from a period
		/// </summary>
		/********************************************************************/
		protected uint PeriodToFrequency(ushort period)
		{
			return period != 0 ? 3546895U / period : 0;
		}



		/********************************************************************/
		/// <summary>
		/// Call this so put an event on the queue instead of trigger it
		/// directly
		/// </summary>
		/********************************************************************/
		protected void AddEventToQueue(EventArgs e)
		{
			if (!doNotTrigEvents)
				events.Add(e);
		}



		/********************************************************************/
		/// <summary>
		/// Return a comma separated string with any number of each channel.
		/// The function is called once for each channel and returns what to
		/// show for that channel.
		/// This can be used for e.g. track or position list numbers
		/// </summary>
		/********************************************************************/
		protected static string FormatChannelValues<T>(int channelCount, Func<int, T> getValue) where T : INumber<T>
		{
			StringBuilder sb = new StringBuilder();

			for (int i = 0; i < channelCount; i++)
			{
				sb.Append(getValue(i));
				sb.Append(", ");
			}

			sb.Remove(sb.Length - 2, 2);

			return sb.ToString();
		}



		/********************************************************************/
		/// <summary>
		/// Return a comma separated string with any number of each channel.
		/// The function is called once for each channel and returns what to
		/// show for that channel.
		/// This can be used for e.g. track or position list numbers
		/// </summary>
		/********************************************************************/
		protected static string FormatChannelValues(int channelCount, Func<int, string> getValue)
		{
			StringBuilder sb = new StringBuilder();

			for (int i = 0; i < channelCount; i++)
			{
				sb.Append(getValue(i));
				sb.Append(", ");
			}

			sb.Remove(sb.Length - 2, 2);

			return sb.ToString();
		}
		#endregion
	}
}
