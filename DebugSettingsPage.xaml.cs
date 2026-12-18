using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>调试设置页（原 BlankPage3 / BlankPage4 合并而来）。</summary>
    public sealed partial class DebugSettingsPage : Page
    {
        public DebugSettingsPage()
        {
            this.InitializeComponent();
        }

        private void TestErrorButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(ErrorPage));

        private void BackButton_Click(object sender, RoutedEventArgs e) => Frame.GoBackOrNavigate(typeof(SignInPage));
    }
}
