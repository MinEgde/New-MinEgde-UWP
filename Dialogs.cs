using System.Threading.Tasks;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>简单的对话框工具。ContentDialog 同一时间只能打开一个，重复打开会抛异常，所以这里做了保护。</summary>
    internal static class Dialogs
    {
        private static bool _isOpen;

        public static async Task<bool> ConfirmAsync(string title, string message)
        {
            if (_isOpen)
            {
                return false;
            }

            _isOpen = true;
            try
            {
                var dialog = new ContentDialog
                {
                    Title = title,
                    Content = message,
                    PrimaryButtonText = "确定",
                    CloseButtonText = "取消",
                    DefaultButton = ContentDialogButton.Close
                };
                ContentDialogResult result = await dialog.ShowAsync();
                return result == ContentDialogResult.Primary;
            }
            finally
            {
                _isOpen = false;
            }
        }
    }
}
