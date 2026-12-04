using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace NodeDash.Services
{
    public class ProgressBarSmoother
    {
        public static double GetSmoothValue(DependencyObject obj)
        {
            return (double)obj.GetValue(SmoothValueProperty);
        }

        public static void SetSmoothValue(DependencyObject obj, double value)
        {
            obj.SetValue(SmoothValueProperty, value);
        }

        public static readonly DependencyProperty SmoothValueProperty =
            DependencyProperty.RegisterAttached("SmoothValue", typeof(double), typeof(ProgressBarSmoother), new PropertyMetadata(0.0, Changing));

        private static void Changing(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            double NewValue;
            if (!double.IsFinite((double)e.NewValue))
            {
                NewValue = 0.0;
            }
            else
            {
                NewValue = (double)e.NewValue;
            }
            var anim = new DoubleAnimation(NewValue, new TimeSpan(0, 0, 0, 0, 250));

            if (d is ProgressBar Pbar)
            {
                Pbar.BeginAnimation(ProgressBar.ValueProperty, anim, HandoffBehavior.SnapshotAndReplace);
            }
        }
    }
}
