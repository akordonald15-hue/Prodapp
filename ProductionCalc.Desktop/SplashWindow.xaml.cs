using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;
using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace ProductionCalc.Desktop
{
 public partial class SplashWindow : Window
 {
 public SplashWindow()
 {
 InitializeComponent();
 this.Opacity =0;

 // set icon in code to avoid XAML parse issues if icon resource isn't available at parse time
 try
 {
 var iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.ico");
 if (File.Exists(iconPath))
 {
 this.Icon = new BitmapImage(new Uri(iconPath));
 }
 }
 catch { }

 Loaded += SplashWindow_Loaded;
 }

 private async void SplashWindow_Loaded(object sender, RoutedEventArgs e)
 {
 try
 {
 // Wait ~3 seconds to allow animations to run
 await Task.Delay(3000);

 // Fade out
 var fade = new DoubleAnimation(1,0, new Duration(TimeSpan.FromMilliseconds(600)));
 fade.Completed += (s, a) =>
 {
 var login = new LoginWindow();
 login.Show();
 this.Close();
 };

 this.BeginAnimation(Window.OpacityProperty, fade);
 }
 catch
 {
 // Ensure application continues
 var login = new LoginWindow();
 login.Show();
 this.Close();
 }
 }
 }
}