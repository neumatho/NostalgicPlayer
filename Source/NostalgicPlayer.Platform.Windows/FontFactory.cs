/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Polycode.NostalgicPlayer.Platform.Windows.Native;

namespace Polycode.NostalgicPlayer.Platform.Windows
{
	/// <summary>
	/// Create new font instances
	/// </summary>
	[SupportedOSPlatform("windows")]
	internal class FontFactory : IFontFactory, IDisposable
	{
		private PrivateFontCollection fontCollection = null;
		private List<IntPtr> fontPointers = null;

		/********************************************************************/
		/// <summary>
		/// Dispose the font and release handles
		/// </summary>
		/********************************************************************/
		public void Dispose()
		{
			fontCollection?.Dispose();
			fontCollection = null;

			if (fontPointers != null)
			{
				foreach (IntPtr fontPtr in fontPointers)
					Marshal.FreeCoTaskMem(fontPtr);

				fontPointers = null;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Add a TTF font to an internal collection.
		/// 
		/// NOTE: You may only call this once for the same font, since it is
		/// undefined what happens with duplicates
		/// </summary>
		/********************************************************************/
		public void AddFont(byte[] fontData)
		{
			if (fontCollection == null)
				fontCollection = new PrivateFontCollection();

			if (fontPointers == null)
				fontPointers = new List<IntPtr>();

			IntPtr fontPtr = Marshal.AllocCoTaskMem(fontData.Length);

			try
			{
				Marshal.Copy(fontData, 0, fontPtr, fontData.Length);

				uint dummy = 0;
				fontCollection.AddMemoryFont(fontPtr, fontData.Length);
				Gdi32.AddFontMemResourceEx(fontPtr, (uint)fontData.Length, IntPtr.Zero, ref dummy);

				fontPointers.Add(fontPtr);
			}
			catch
			{
				Marshal.FreeCoTaskMem(fontPtr);
				throw;
			}
		}



		/********************************************************************/
		/// <summary>
		/// Create a new font with the given size
		/// </summary>
		/********************************************************************/
		public IFont CreateFont(string familyName, float emSize)
		{
			if (fontCollection != null)
			{
				familyName = familyName.ToLower();

				foreach (FontFamily font in fontCollection.Families)
				{
					if (font.Name.ToLower() == familyName)
						return new WindowsFont(new Font(font, emSize));
				}
			}

			return new WindowsFont(new Font(familyName, emSize));
		}
	}
}
