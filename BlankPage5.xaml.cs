using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>错误页：点击按钮退出应用。</summary>
    public sealed partial class BlankPage5 : Page
    {
        public BlankPage5()
        {
            this.InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e) => Application.Current.Exit();
    }
}
