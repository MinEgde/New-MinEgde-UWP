using System;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    internal static class FrameExtensions
    {
        /// <summary>能后退就后退，否则跳到指定的备用页面。</summary>
        public static void GoBackOrNavigate(this Frame frame, Type fallbackPage)
        {
            if (frame.CanGoBack)
            {
                frame.GoBack();
            }
            else
            {
                frame.Navigate(fallbackPage);
            }
        }

        /// <summary>跳转到新页面并清空后退记录（登录/退出登录后不应再能「后退」回去）。</summary>
        public static void NavigateAndClearHistory(this Frame frame, Type pageType)
        {
            frame.Navigate(pageType);
            frame.BackStack.Clear();
        }
    }
}
