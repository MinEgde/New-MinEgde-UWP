using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>登录后的主框架：左侧导航 + 右侧内容。</summary>
    public sealed partial class ShellPage : Page
    {
        public ShellPage()
        {
            this.InitializeComponent();
        }

        private void Nav_Loaded(object sender, RoutedEventArgs e)
        {
            if (Nav.SelectedItem == null)
            {
                // 还没填 RCON 密码时，直接带用户去「服务器设置」
                Nav.SelectedItem = Nav.MenuItems[ServerConnection.IsConfigured ? 0 : 4];
            }
        }

        private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            NavigationViewItem item = args.SelectedItem as NavigationViewItem;
            if (item == null)
            {
                return;
            }

            Nav.Header = item.Content;

            Type page;
            switch (item.Tag as string)
            {
                case "dashboard": page = typeof(DashboardPage); break;
                case "players": page = typeof(PlayersPage); break;
                case "console": page = typeof(ConsolePage); break;
                case "broadcast": page = typeof(BroadcastPage); break;
                case "settings": page = typeof(ServerSettingsPage); break;
                default: return;
            }

            ContentFrame.Navigate(page);
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e)
        {
            var ignored = ServerConnection.DisconnectAsync();
            Frame.NavigateAndClearHistory(typeof(SignInPage));
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Exit();
    }
}
