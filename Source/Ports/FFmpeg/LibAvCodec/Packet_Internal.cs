/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System;
using System.Collections.Generic;
using Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec.Containers;

namespace Polycode.NostalgicPlayer.Ports.FFmpeg.LibAvCodec
{
	/// <summary>
	/// 
	/// </summary>
	internal static class Packet_Internal
	{
		/********************************************************************/
		/// <summary>
		/// The handle of each side data type: a short, stable name made of
		/// lower case letters, digits and underscores, for use where a name
		/// has to be typed, such as in the options of a filter.
		/// handle(type, handle) is called for each type.
		///
		/// Every type below AV_PKT_DATA_NB has one, which the
		/// packet_side_data_handle test checks. A handle that has been
		/// released must not change
		/// </summary>
		/********************************************************************/
		public static IEnumerable<T> FF_Packet_Side_Data_Handles<T>(Func<AvPacketSideDataType, string, T> handle)
		{
			yield return handle(AvPacketSideDataType.Palette, "palette");
			yield return handle(AvPacketSideDataType.New_ExtraData, "new_extradata");
			yield return handle(AvPacketSideDataType.Param_Change, "param_change");
			yield return handle(AvPacketSideDataType.H263_Mb_Info, "h263_mb_info");
			yield return handle(AvPacketSideDataType.ReplayGain, "replaygain");
			yield return handle(AvPacketSideDataType.DisplayMatrix, "displaymatrix");
			yield return handle(AvPacketSideDataType.Stereo3D, "stereo3d");
			yield return handle(AvPacketSideDataType.Audio_Service_Type, "audio_service_type");
			yield return handle(AvPacketSideDataType.Quality_Stats, "quality_stats");
			yield return handle(AvPacketSideDataType.Fallback_Track, "fallback_track");
			yield return handle(AvPacketSideDataType.Cpb_Properties, "cpb_properties");
			yield return handle(AvPacketSideDataType.Skip_Samples, "skip_samples");
			yield return handle(AvPacketSideDataType.Jp_DualMono, "jp_dualmono");
			yield return handle(AvPacketSideDataType.Strings_Metadata, "strings_metadata");
			yield return handle(AvPacketSideDataType.Subtitle_Position, "subtitle_position");
			yield return handle(AvPacketSideDataType.Matroska_BlockAdditional, "matroska_blockadditional");
			yield return handle(AvPacketSideDataType.WebVtt_Identifier, "webvtt_identifier");
			yield return handle(AvPacketSideDataType.WebVtt_Settings, "webvtt_settings");
			yield return handle(AvPacketSideDataType.Metadata_Update, "metadata_update");
			yield return handle(AvPacketSideDataType.MpegTs_Stream_Id, "mpegts_stream_id");
			yield return handle(AvPacketSideDataType.Mastering_Display_Metadata, "mastering_display_metadata");
			yield return handle(AvPacketSideDataType.Content_Light_Level, "content_light_level");
			yield return handle(AvPacketSideDataType.Spherical, "spherical");
			yield return handle(AvPacketSideDataType.A53_CC, "a53_cc");
			yield return handle(AvPacketSideDataType.Encryption_Init_Info, "encryption_init_info");
			yield return handle(AvPacketSideDataType.Encryption_Info, "encryption_info");
			yield return handle(AvPacketSideDataType.Afd, "afd");
			yield return handle(AvPacketSideDataType.Prft, "prft");
			yield return handle(AvPacketSideDataType.Icc_Profile, "icc_profile");
			yield return handle(AvPacketSideDataType.Dovi_Conf, "dovi_conf");
			yield return handle(AvPacketSideDataType.S12M_TimeCode, "s12m_timecode");
			yield return handle(AvPacketSideDataType.Dynamic_Hdr10_Plus, "hdr10_plus");
			yield return handle(AvPacketSideDataType.Dynamic_Hdr_Smpte_2094_App5, "hdr_smpte_2094_app5");
			yield return handle(AvPacketSideDataType.Ambient_Viewing_Environment, "ambient_viewing_environment");
			yield return handle(AvPacketSideDataType.Iamf_Mix_Gain_Param, "iamf_mix_gain_param");
			yield return handle(AvPacketSideDataType.Iamf_Demixing_Info_Param, "iamf_demixing_info_param");
			yield return handle(AvPacketSideDataType.Iamf_Recon_Gain_Info_Param, "iamf_recon_gain_info_param");
			yield return handle(AvPacketSideDataType.Frame_Cropping, "frame_cropping");
			yield return handle(AvPacketSideDataType.Lcevc, "lcevc");
			yield return handle(AvPacketSideDataType._3D_Reference_Displays, "3d_reference_displays");
			yield return handle(AvPacketSideDataType.Rtcp_Sr, "rtcp_sr");
			yield return handle(AvPacketSideDataType.Exif, "exif");
			yield return handle(AvPacketSideDataType.Hevc_Conf, "hevc_conf");
			yield return handle(AvPacketSideDataType.Gain_Map_Params, "gain_map_params");
		}
	}
}
