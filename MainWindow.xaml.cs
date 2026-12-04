using NodeDash.ViewModels;
using Wpf.Ui.Controls;

namespace NodeDash
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
        private void ScrollViewer_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
        {
            if (sender is System.Windows.Controls.ScrollViewer scrollViewer)
            {
                // 56px = 48px Grid height + 8px vertical spacing
                double step = 68.0;
                double newOffset = scrollViewer.VerticalOffset + (e.Delta > 0 ? -step : step);

                scrollViewer.ScrollToVerticalOffset(newOffset);
                e.Handled = true;
            }
        }
    }

}