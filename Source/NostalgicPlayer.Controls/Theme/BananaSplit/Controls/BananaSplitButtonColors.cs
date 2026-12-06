/******************************************************************************/
/* This source, or parts thereof, may be used in any software as long the     */
/* license of NostalgicPlayer is keep. See the LICENSE file for more          */
/* information.                                                               */
/******************************************************************************/
using System.Drawing;
using Polycode.NostalgicPlayer.Controls.Theme.Interfaces.Controls;

namespace Polycode.NostalgicPlayer.Controls.Theme.BananaSplit.Controls
{
    /// <summary>
    /// Different banana split inspired colors used by buttons
    /// </summary>
    internal class BananaSplitButtonColors : IButtonColors
    {
        private static readonly Color normalBorderColor = Color.FromArgb(190, 150, 90);
        private static readonly Color normalBackgroundStartColor = Color.FromArgb(255, 245, 190);
        private static readonly Color normalBackgroundStopColor = Color.FromArgb(250, 225, 130);
        private static readonly Color normalTextColor = Color.FromArgb(75, 45, 25);

        private static readonly Color hoverBorderColor = Color.FromArgb(225, 100, 130);
        private static readonly Color hoverBackgroundStartColor = Color.FromArgb(255, 215, 225);
        private static readonly Color hoverBackgroundStopColor = Color.FromArgb(250, 180, 200);
        private static readonly Color hoverTextColor = Color.FromArgb(75, 45, 25);

        private static readonly Color pressedBorderColor = Color.FromArgb(140, 95, 50);
        private static readonly Color pressedBackgroundStartColor = Color.FromArgb(240, 205, 110);
        private static readonly Color pressedBackgroundStopColor = Color.FromArgb(225, 185, 90);
        private static readonly Color pressedTextColor = Color.FromArgb(75, 45, 25);

        private static readonly Color focusedBorderColor = Color.FromArgb(200, 30, 50);
        private static readonly Color focusedBackgroundStartColor = Color.FromArgb(255, 249, 215);
        private static readonly Color focusedBackgroundStopColor = Color.FromArgb(252, 232, 160);
        private static readonly Color focusedTextColor = Color.FromArgb(75, 45, 25);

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
