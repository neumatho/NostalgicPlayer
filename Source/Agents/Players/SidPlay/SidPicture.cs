/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Polycode.NostalgicPlayer.Kit.Containers;
using Polycode.NostalgicPlayer.Kit.Streams;
using Polycode.NostalgicPlayer.Platform;

namespace Polycode.NostalgicPlayer.Agent.Player.SidPlay
{
	/// <summary>
	/// Handle CGSC picture collection
	/// </summary>
	internal class SidPicture
	{
		private record ExtensionType(string Extension, bool RlePacked);
		private record Picture(string PictureFileName, ExtensionType ExtensionInfo);

		private static readonly ExtensionType[] validExtensions =
		[
			new ExtensionType(".pic", false),
			new ExtensionType(".pgg", true),
			new ExtensionType(".pjj", true)
		];

		/// <summary>
		/// This palette is taken from here: https://pixelsynth.art/palettes/commodore-64
		/// </summary>
		private static readonly int[] c64Colors =
		[
			0x000000,		// Black
			0xffffff,		// White
			0x68372b,		// Red
			0x70a4b2,		// Cyan
			0x6f3d86,		// Purple
			0x588d43,		// Green
			0x352879,		// Blue
			0xb8c76f,		// Yellow
			0x6f4f25,		// Orange
			0x433900,		// Brown
			0x9a6759,		// Light red
			0x444444,		// Dark gray
			0x6c6c6c,		// Gray
			0x9ad284,		// Light green
			0x6c5eb5,		// Light blue
			0x959595		// Light gray
		];

		private readonly IBitmapFactory bitmapFactory;

		private byte[] picture;
		private byte[] altPicture;

		/********************************************************************/
		/// <summary>
		/// Constructor
		/// </summary>
		/********************************************************************/
		public SidPicture(IBitmapFactory bitmapFactory)
		{
			this.bitmapFactory = bitmapFactory;
		}



		/********************************************************************/
		/// <summary>
		/// Create the pictures
		/// </summary>
		/********************************************************************/
		public void LoadPictures(string cgscPicPath, string moduleFileName)
		{
			if (!string.IsNullOrEmpty(cgscPicPath))
			{
				// Check if there exists a picture file
				string fileName = Path.GetFileNameWithoutExtension(moduleFileName);
				string directory = Path.GetDirectoryName(moduleFileName);

				Picture pic = FindPictureFile(cgscPicPath, directory, fileName);
				Picture altPic = pic != null ? FindPictureFileInDirectory(Path.GetDirectoryName(pic.PictureFileName), fileName + "_alt") : null;

				picture = CreatePicture(pic);
				altPicture = CreatePicture(altPic);
			}
		}



		/********************************************************************/
		/// <summary>
		/// Return all the pictures
		/// </summary>
		/********************************************************************/
		public IEnumerable<PictureInfo> GetPictures()
		{
			if (picture != null)
				yield return new PictureInfo(picture, Resources.IDS_SID_PICTURE);

			if (altPicture != null)
				yield return new PictureInfo(altPicture, Resources.IDS_SID_PICTURE_ALT);
		}



		/********************************************************************/
		/// <summary>
		/// Will try to find a picture file
		/// </summary>
		/********************************************************************/
		private Picture FindPictureFile(string cgscPicPath, string directory, string fileName)
		{
			string searchDirectory = string.Empty;

			while (!string.IsNullOrEmpty(directory))
			{
				searchDirectory = Path.Combine(Path.GetFileName(directory), searchDirectory);

				Picture pic = FindPictureFileInDirectory(Path.Combine(cgscPicPath, searchDirectory), fileName);
				if (pic != null)
					return pic;

				directory = Path.GetDirectoryName(directory);
			}

			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Will try to find a picture file in the given directory
		/// </summary>
		/********************************************************************/
		private Picture FindPictureFileInDirectory(string directory, string fileName)
		{
			foreach (ExtensionType extension in validExtensions)
			{
				string fileNameToCheck = Path.Combine(directory, Path.ChangeExtension(fileName, extension.Extension));

				if (File.Exists(fileNameToCheck))
					return new Picture(fileNameToCheck, extension);
			}

			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Will decode the picture file
		/// </summary>
		/********************************************************************/
		private byte[] CreatePicture(Picture pic)
		{
			if (pic == null)
				return null;

			try
			{
				using (ReaderStream rs = new ReaderStream(new FileStream(pic.PictureFileName, FileMode.Open)))
				{
					ushort loadAddr = rs.Read_L_UINT16();

					if (loadAddr == 0x6000)
						return DecodeKoala(GetBytes(rs, pic.ExtensionInfo));

					if (loadAddr == 0x5c00)
						return DecodeDoodle(GetBytes(rs, pic.ExtensionInfo));
				}
			}
			catch
			{
				// Ignore any errors
			}

			return null;
		}



		/********************************************************************/
		/// <summary>
		/// Will read the whole stream and return it. If the stream is RLE
		/// packed, it will depack it
		/// </summary>
		/********************************************************************/
		private byte[] GetBytes(ReaderStream rs, ExtensionType extensionType)
		{
			byte[] allBytes = new byte[rs.Length - 2];

			rs.ReadInto(allBytes, 0, allBytes.Length);

			if (extensionType.RlePacked)
				return RleDepack(allBytes);

			return allBytes;
		}



		/********************************************************************/
		/// <summary>
		/// RLE depack the stream
		/// </summary>
		/********************************************************************/
		private byte[] RleDepack(byte[] bytes)
		{
			List<byte> pictureBytes = new List<byte>();

			for (int i = 0; i < bytes.Length;)
			{
				byte byt = bytes[i++];

				if (byt == 0xfe)
				{
					byt = bytes[i++];
					int count = bytes[i++];

					if (count == 0)
						count = 256;

					pictureBytes.AddRange(Enumerable.Repeat(byt, count));
				}
				else
					pictureBytes.Add(byt);
			}

			return pictureBytes.ToArray();
		}



		/********************************************************************/
		/// <summary>
		/// Will decode a Koala picture
		/// </summary>
		/********************************************************************/
		private byte[] DecodeKoala(byte[] pictureBytes)
		{
			const int MinLength = 8000 + 1000 + 1000 + 1;

			if (pictureBytes == null)
				return null;

			if (pictureBytes.Length < MinLength)
			{
				// Maybe it is RLE packed, so try to depack it
				pictureBytes = RleDepack(pictureBytes);
				if (pictureBytes.Length < MinLength)
					return null;
			}

			Span<byte> bitmap = new Span<byte>(pictureBytes, 0, 8000);
			Span<byte> screenRam = new Span<byte>(pictureBytes, 8000, 1000);
			Span<byte> colorRam = new Span<byte>(pictureBytes, 9000, 1000);
			int backgroundColor = pictureBytes[10000] & 0x0f;

			int[] decodedPictures = new int[320 * 200];

			for (int y = 0; y < 200; y++)
			{
				for (int x = 0; x < 160; x++)
				{
					int cellIndex = ((y / 8) * 40) + (x / 4);

					byte bits = bitmap[(cellIndex * 8) + (y % 8)];
					int bitPair = ((bits >> (6 - ((x % 4) * 2))) & 3);

					int color;

					switch (bitPair)
					{
						case 0x00:
						default:
						{
							color = c64Colors[backgroundColor];
							break;
						}

						case 0x01:
						{
							color = c64Colors[screenRam[cellIndex] >> 4];
							break;
						}

						case 0x02:
						{
							color = c64Colors[screenRam[cellIndex] & 0x0f];
							break;
						}

						case 0x03:
						{
							color = c64Colors[colorRam[cellIndex] & 0x0f];
							break;
						}
					}

					color = (int)(0xff000000 | color);

					decodedPictures[(y * 320) + (x * 2)] = color;
					decodedPictures[(y * 320) + ((x * 2) + 1)] = color;
				}
			}

			return ToPng(decodedPictures);
		}



		/********************************************************************/
		/// <summary>
		/// Will decode a Doodle picture
		/// </summary>
		/********************************************************************/
		private byte[] DecodeDoodle(byte[] pictureBytes)
		{
			const int MinLength = 1000 + 24 + 8000;

			if (pictureBytes == null)
				return null;

			if (pictureBytes.Length < MinLength)
			{
				// Maybe it is RLE packed, so try to depack it
				pictureBytes = RleDepack(pictureBytes);
				if (pictureBytes.Length < MinLength)
					return null;
			}

			Span<byte> screenRam = new Span<byte>(pictureBytes, 0, 1000);
			Span<byte> bitmap = new Span<byte>(pictureBytes, 1024, 8000);

			int[] decodedPictures = new int[320 * 200];

			for (int y = 0; y < 200; y++)
			{
				for (int x = 0; x < 320; x++)
				{
					int cellIndex = ((y / 8) * 40) + (x / 8);

					byte bits = bitmap[(cellIndex * 8) + (y % 8)];
					bool bitOn = ((bits >> (7 - (x % 8))) & 1) == 1;

					int color = bitOn ? c64Colors[screenRam[cellIndex] >> 4] : c64Colors[screenRam[cellIndex] & 0x0f];
					decodedPictures[(y * 320) + x] = (int)(0xff000000 | color);
				}
			}

			return ToPng(decodedPictures);
		}



		/********************************************************************/
		/// <summary>
		/// Convert a raw picture to PNG format
		/// </summary>
		/********************************************************************/
		private byte[] ToPng(int[] decodedPicture)
		{
			IBitmap bitmap = bitmapFactory.Create(decodedPicture, 320, 200);

			using (MemoryStream ms = new MemoryStream())
			{
				bitmap.Save(ms);

				return ms.ToArray();
			}
		}
	}
}
