/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvFormat.Containers;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvUtil.Containers;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvFormat
{
	/// <summary>
	/// 
	/// </summary>
	internal static class Packet_List
	{
		/********************************************************************/
		/// <summary>
		/// Append an AVPacket to the list
		/// </summary>
		/********************************************************************/
		public static c_int FF_Packet_List_Put(PacketList packet_Buffer, AvPacket pkt, CodecFunc.Packet_Copy_Delegate copy, FFPacketListFlag flags)
		{
			PacketListEntry pktl = Mem.Av_MAllocObj<PacketListEntry>();
			c_uint update_End_Point = 1;
			c_int ret;

			if (pktl == null)
				return Error.ENOMEM;

			if (copy != null)
			{
				Get_Packet_Defaults(pktl.Pkt);

				ret = copy(pktl.Pkt, pkt);

				if (ret < 0)
				{
					Mem.Av_Free(pktl);

					return ret;
				}
			}
			else
			{
				ret = Packet.Av_Packet_Make_RefCounted(pkt);

				if (ret < 0)
				{
					Mem.Av_Free(pktl);

					return ret;
				}

				Packet.Av_Packet_Move_Ref(pktl.Pkt, pkt);
			}

			pktl.Next = null;

			if (packet_Buffer.Head != null)
			{
				if ((flags & FFPacketListFlag.Prepend) != 0)
				{
					pktl.Next = packet_Buffer.Head;
					packet_Buffer.Head = pktl;
					update_End_Point = 0;
				}
				else
					packet_Buffer.Tail.Next = pktl;
			}
			else
				packet_Buffer.Head = pktl;

			if (update_End_Point != 0)
			{
				// Add the packet in the buffered packet list
				packet_Buffer.Tail = pktl;
			}

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// Remove the oldest AVPacket in the list and return it.
		///
		/// Note: The pkt will be overwritten completely on success. The
		///       caller owns the packet and must unref it by itself
		/// </summary>
		/********************************************************************/
		public static c_int FF_Packet_List_Get(PacketList pkt_Buffer, AvPacket pkt)
		{
			PacketListEntry pktl = pkt_Buffer.Head;

			if (pktl == null)
				return Error.EAGAIN;

			pktl.Pkt.CopyTo(pkt);
			pkt_Buffer.Head = pktl.Next;

			if (pkt_Buffer.Head == null)
				pkt_Buffer.Tail = null;

			Mem.Av_FreeP(ref pktl);

			return 0;
		}



		/********************************************************************/
		/// <summary>
		/// Wipe the list and unref all the packets in it
		/// </summary>
		/********************************************************************/
		public static void FF_Packet_List_Free(PacketList pkt_Buf)
		{
			PacketListEntry tmp = pkt_Buf.Head;

			while (tmp != null)
			{
				PacketListEntry pktl = tmp;
				tmp = pktl.Next;
				Packet.Av_Packet_Unref(pktl.Pkt);
				Mem.Av_FreeP(ref pktl);
			}

			pkt_Buf.Head = pkt_Buf.Tail = null;
		}

		#region Private methods
		/********************************************************************/
		/// <summary>
		/// 
		/// </summary>
		/********************************************************************/
		private static void Get_Packet_Defaults(AvPacket pkt)
		{
			pkt.Clear();

			pkt.Pts = UtilConstants.Av_NoPts_Value;
			pkt.Dts = UtilConstants.Av_NoPts_Value;
			pkt.Pos = -1;
			pkt.Time_Base = Rational.Av_Make_Q(0, 1);
		}
		#endregion
	}
}
