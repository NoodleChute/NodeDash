using NodeDash.ViewModels;
using System.Diagnostics;
using System.Windows;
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
                double step = 68.0;
                double currentIndex = Math.Round(scrollViewer.VerticalOffset / step);
                double targetIndex = currentIndex + (e.Delta > 0 ? -1 : 1);

                scrollViewer.ScrollToVerticalOffset(targetIndex * step);
                e.Handled = true;
            }
        }
        public void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {

            if(DataContext is NodeDash.ViewModels.MainViewModel viewModel)
            {
                viewModel.WindowHeight = e.NewSize.Height;
            }
            
        }
    }
}