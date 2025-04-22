using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using ScreenRecorder.Config;

namespace ScreenRecorder.Extension
{
    public static class Extensions
    {
        
        public static Rect ToRect(this Region region)
        {
            return new Rect(region.Left, region.Top, region.Width, region.Height);
        }
        public static void ExecuteIfCan(this ICommand Command,object param = null)
        {
            if (Command.CanExecute(null))
                Command.Execute(param);
        }

        public static string Description(this Enum val)
        {
            var type = val.GetType();
            var memberInfo = type.GetMember(val.ToString());
            var attributes = memberInfo[0].GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attributes == null || attributes.Length != 1)
            {
                //如果没有定义描述，就把当前枚举值的对应名称返回
                return val.ToString();
            }
            return (attributes.Single() as DescriptionAttribute).Description;
        }
        public static void ShowAndFocus(this Window W)
        {
            if (W.IsVisible)
            {
                W.WindowState = WindowState.Normal;
            }

            W.Show();

            W.Activate();
        }

        /// <summary>
        /// Obtain the handle of the window used by the pop-up control
        /// It is recommended for use in the OnOpen Event Handler. The handle value changes each time the corresponding event is called.
        /// </summary>
        /// <returns>popup window handle</returns>
        public static IntPtr GetPopupWindowHandle(this System.Windows.Controls.Primitives.Popup popup)
        {
            /// There is no way to get the handle of the pop-up window in the usual way, so it is obtained by reflection.
            /// Popup.cs code may not work if changed!!!
            /// Last commit hash for code referenced: 58e7355
            /// https://github.com/dotnet/wpf/blob/main/src/Microsoft.DotNet.Wpf/src/PresentationFramework/System/Windows/Controls/Primitives/Popup.cs
            try
            {
                var secHelper = popup.GetType().GetField("_secHelper", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(popup);
                if (secHelper?.GetType().GetProperty("Handle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(secHelper) is IntPtr popupHandle)
                {
                    return popupHandle;
                }
                else
                {
                    return IntPtr.Zero;
                }
            }
            catch
            {
                return IntPtr.Zero;
            }
        }
    }
}
