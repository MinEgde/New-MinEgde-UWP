using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>错误页：可以返回上一页，或正常退出应用。</summary>
    public sealed partial class ErrorPage : Page
    {
        public ErrorPage()
        {
            this.InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Frame.GoBackOrNavigate(typeof(SignInPage));

        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Exit();
    }
}
