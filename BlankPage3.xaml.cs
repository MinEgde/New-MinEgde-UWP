using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>调试设置页。</summary>
    public sealed partial class BlankPage3 : Page
    {
        public BlankPage3()
        {
            this.InitializeComponent();
        }

        private void TestErrorButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage5));

        private void BackButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(BlankPage2));
    }
}
