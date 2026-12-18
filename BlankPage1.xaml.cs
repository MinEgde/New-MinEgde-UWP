using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>注册页。</summary>
    public sealed partial class BlankPage1 : Page
    {
        public BlankPage1()
        {
            this.InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage2));

        private void BackButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(MainPage));

        private void DebugSettingsButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage4));
    }
}
