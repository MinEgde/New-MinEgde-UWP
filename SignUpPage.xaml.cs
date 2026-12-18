using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>注册页。</summary>
    public sealed partial class SignUpPage : Page
    {
        private const int MaxNameLength = 64;
        private const int MinPasswordLength = 6;

        public SignUpPage()
        {
            this.InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e) => SignUp();

        private void ConfirmInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                SignUp();
            }
        }

        private void SignUp()
        {
            string name = NameInput.Text.Trim();
            string password = PasswordInput.Password;

            if (name.Length == 0)
            {
                ShowError("请输入用户名。");
                return;
            }

            if (name.Length > MaxNameLength)
            {
                ShowError("用户名不能超过 " + MaxNameLength + " 个字符。");
                return;
            }

            if (password.Length < MinPasswordLength)
            {
                ShowError("密码至少需要 " + MinPasswordLength + " 位。");
                return;
            }

            if (password != ConfirmInput.Password)
            {
                ShowError("两次输入的密码不一致。");
                return;
            }

            if (!AccountStore.Register(name, password))
            {
                ShowError("该用户名已被注册。");
                return;
            }

            Frame.NavigateAndClearHistory(typeof(HomePage));
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e) => Frame.GoBackOrNavigate(typeof(SignInPage));

        private void DebugSettingsButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(DebugSettingsPage));
    }
}
