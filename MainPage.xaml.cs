using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>登录入口页：负责跳转到各个子页面。</summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage2));

        private void SignUpButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage1));

        private void DebugSettingsButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage4));
    }
}
