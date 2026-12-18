using System;
using System.Threading.Tasks;
using Windows.Foundation.Collections;
using Windows.Storage.Streams;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>主页：显示当前 Windows 用户的名字和头像。</summary>
    public sealed partial class HomePage : Page
    {
        private const string DefaultAvatarUri = "ms-appx:///Assets/default-user.png";

        public HomePage()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadUserProfileAsync();
        }

        private async Task LoadUserProfileAsync()
        {
            LoadingBar.Visibility = Visibility.Visible;
            try
            {
                var users = await Windows.System.User.FindAllAsync();
                if (users == null || users.Count == 0)
                {
                    ShowFallbackProfile();
                    return;
                }

                var currentUser = users[0];
                UserNameText.Text = await GetUserNameAsync(currentUser);
                await LoadAvatarAsync(currentUser);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"自动获取用户信息异常: {ex.Message}");
                ShowFallbackProfile();
            }
            finally
            {
                LoadingBar.Visibility = Visibility.Collapsed;
            }
        }

        private static async Task<string> GetUserNameAsync(Windows.System.User user)
        {
            IPropertySet properties = await user.GetPropertiesAsync(new string[]
            {
                Windows.System.KnownUserProperties.DisplayName,
                Windows.System.KnownUserProperties.AccountName
            });

            string name = GetString(properties, Windows.System.KnownUserProperties.DisplayName);
            if (string.IsNullOrEmpty(name))
                name = GetString(properties, Windows.System.KnownUserProperties.AccountName);
            if (string.IsNullOrEmpty(name))
                name = Environment.UserName;

            return string.IsNullOrEmpty(name) ? "未知用户" : name;
        }

        private static string GetString(IPropertySet properties, string key)
        {
            return properties.ContainsKey(key) ? properties[key] as string : null;
        }

        private async Task LoadAvatarAsync(Windows.System.User user)
        {
            try
            {
                var streamReference = await user.GetPictureAsync(Windows.System.UserPictureSize.Size64x64);
                if (streamReference == null)
                {
                    SetDefaultAvatar();
                    return;
                }

                using (IRandomAccessStream stream = await streamReference.OpenReadAsync())
                {
                    var bitmapImage = new BitmapImage();
                    await bitmapImage.SetSourceAsync(stream);
                    AvatarBrush.ImageSource = bitmapImage;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"读取头像文件失败: {ex.Message}");
                SetDefaultAvatar();
            }
        }

        private void ShowFallbackProfile()
        {
            UserNameText.Text = Environment.UserName;
            SetDefaultAvatar();
        }

        private void SetDefaultAvatar()
        {
            AvatarBrush.ImageSource = new BitmapImage(new Uri(DefaultAvatarUri));
        }

        private void SignOutButton_Click(object sender, RoutedEventArgs e) => Frame.NavigateAndClearHistory(typeof(SignInPage));

        private void DebugSettingsButton_Click(object sender, RoutedEventArgs e) => Frame.Navigate(typeof(DebugSettingsPage));
    }
}
