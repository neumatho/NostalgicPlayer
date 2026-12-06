/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.Desert.Controls
{
    /// <summary>
    /// Different desert inspired colors used by buttons
    /// </summary>
    internal class DesertButtonColors : IButtonColors
    {
        private static readonly Color normalBorderColor = Color.FromArgb(195, 160, 120);
        private static readonly Color normalBackgroundStartColor = Color.FromArgb(248, 238, 218);
        private static readonly Color normalBackgroundStopColor = Color.FromArgb(235, 215, 180);
        private static readonly Color normalTextColor = Color.FromArgb(85, 50, 30);

        private static readonly Color hoverBorderColor = Color.FromArgb(90, 150, 190);
        private static readonly Color hoverBackgroundStartColor = Color.FromArgb(220, 236, 245);
        private static readonly Color hoverBackgroundStopColor = Color.FromArgb(190, 215, 232);
        private static readonly Color hoverTextColor = Color.FromArgb(85, 50, 30);

        private static readonly Color pressedBorderColor = Color.FromArgb(150, 105, 65);
        private static readonly Color pressedBackgroundStartColor = Color.FromArgb(225, 195, 155);
        private static readonly Color pressedBackgroundStopColor = Color.FromArgb(210, 175, 130);
        private static readonly Color pressedTextColor = Color.FromArgb(85, 50, 30);

        private static readonly Color focusedBorderColor = Color.FromArgb(200, 95, 55);
        private static readonly Color focusedBackgroundStartColor = Color.FromArgb(252, 244, 228);
        private static readonly Color focusedBackgroundStopColor = Color.FromArgb(242, 225, 195);
        private static readonly Color focusedTextColor = Color.FromArgb(85, 50, 30);

        private static readonly Color disabledBorderColor = Color.FromArgb(180, 180, 180);
        private static readonly Color disabledBackgroundStartColor = Color.FromArgb(235, 235, 235);
        private static readonly Color disabledBackgroundStopColor = Color.FromArgb(235, 235, 235);
        private static readonly Color disabledTextColor = Color.FromArgb(168, 168, 168);

        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color NormalBorderColor => normalBorderColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color NormalBackgroundStartColor => normalBackgroundStartColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color NormalBackgroundStopColor => normalBackgroundStopColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color NormalTextColor => normalTextColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color HoverBorderColor => hoverBorderColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color HoverBackgroundStartColor => hoverBackgroundStartColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color HoverBackgroundStopColor => hoverBackgroundStopColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color HoverTextColor => hoverTextColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color PressedBorderColor => pressedBorderColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color PressedBackgroundStartColor => pressedBackgroundStartColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color PressedBackgroundStopColor => pressedBackgroundStopColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color PressedTextColor => pressedTextColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color FocusedBorderColor => focusedBorderColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color FocusedBackgroundStartColor => focusedBackgroundStartColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color FocusedBackgroundStopColor => focusedBackgroundStopColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color FocusedTextColor => focusedTextColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color DisabledBorderColor => disabledBorderColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color DisabledBackgroundStartColor => disabledBackgroundStartColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color DisabledBackgroundStopColor => disabledBackgroundStopColor;



        /********************************************************************/
        /// <summary>
        /// 
        /// </summary>
        /********************************************************************/
        public Color DisabledTextColor => disabledTextColor;
    }
}
