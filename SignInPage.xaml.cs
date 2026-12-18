using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>登录页（应用启动后的第一页）。</summary>
    public sealed partial class SignInPage : Page
    {
        public SignInPage()
        {
            this.InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e) => SignIn();

        private void PasswordInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                SignIn();
            }
        }

        private void SignIn()
        {
            string name = NameInput.Text.Trim();
            string password = PasswordInput.Password;

            if (name.Length == 0 || password.Length == 0)
            {
                ShowError("请输入用户名和密码。");
                return;
            }

            if (!AccountStore.Verify(name, password))
            {
                ShowError("用户名或密码错误。还没有账号的话请先点 Sign UP 注册。");
                return;
            }

            Frame.NavigateAndClearHistory(typeof(HomePage));
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void SignUpButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(SignUpPage));

        private void DebugSettingsButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(DebugSettingsPage));
    }
}
