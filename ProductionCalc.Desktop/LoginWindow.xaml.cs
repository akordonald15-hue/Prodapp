using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ProductionCalc.Core.Auth;
using System.IO;
using System.Windows.Media.Imaging;

namespace ProductionCalc.Desktop
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();

            // Some environments/edge-cases can result in InitializeComponent not populating named fields.
            // Attempt a manual LoadComponent fallback for the specific assembly/resource used at runtime.
            try
            {
                if (txtUsername == null || txtPassword == null || ErrorPanel == null)
                {
                    System.Diagnostics.Debug.WriteLine("LoginWindow: Named controls null after InitializeComponent - attempting LoadComponent fallback.");
                    var uri = new Uri("/ProductionCalc.Desk;component/LoginWindow.xaml", UriKind.Relative);
                    Application.LoadComponent(this, uri);
                }
            }
            catch (Exception ex)
            {
                // Don't crash the constructor; fall back to hooking up on Loaded and show a diagnostic.
                System.Diagnostics.Debug.WriteLine("LoginWindow: LoadComponent fallback failed: " + ex);
            }

            // Wire up UI events after the visual tree is loaded to ensure named controls exist.
            Loaded += LoginWindow_Loaded;

            var iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.ico");
            if (File.Exists(iconPath))
            {
                this.Icon = new BitmapImage(new Uri(iconPath));
            }
        }

        private void LoginWindow_Loaded(object? sender, RoutedEventArgs e)
        {
            // Unsubscribe to avoid double wiring if Loaded fires again
            Loaded -= LoginWindow_Loaded;

            if (txtUsername != null)
                txtUsername.TextChanged += InputChanged_ResetError;

            if (txtPassword != null)
                txtPassword.PasswordChanged += InputChanged_ResetError;

            // If controls are still null, log for diagnostics
            if (txtUsername == null || txtPassword == null)
            {
                System.Diagnostics.Debug.WriteLine("LoginWindow: Controls still null on Loaded. UI will show an error if interaction is attempted.");
            }
        }

        private void InputChanged_ResetError(object? sender, RoutedEventArgs e)
        {
            // Hide and reset error panel when user edits inputs
            if (ErrorPanel != null)
                ErrorPanel.Visibility = Visibility.Collapsed;

            if (ErrorTitle != null)
                ErrorTitle.Text = string.Empty;

            if (ErrorMessage != null)
                ErrorMessage.Text = string.Empty;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            // Protect against cases where XAML wasn't loaded correctly
            if (txtUsername == null || txtPassword == null || btnSignIn == null)
            {
                ShowError("UI not ready", "The login UI failed to initialise. Please restart the application.");
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password;

            // Validation
            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("Username required", "Enter your username to continue.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Password required", "Enter your password to continue.");
                txtPassword.Focus();
                return;
            }

            try
            {
                // Loading state
                btnSignIn.IsEnabled = false;
                btnSignIn.Content = "Signing in...";

                // Run potentially blocking login on background thread to keep UI responsive
                var user = await Task.Run(() => _authService.Login(username, password));

                if (user == null)
                {
                    ShowError("Unable to sign in", "The username or password you entered is incorrect.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    btnSignIn.IsEnabled = true;
                    btnSignIn.Content = "Sign In";
                    return;
                }

                // Start session
                SessionManager.StartSession(user);

                // Role-based navigation
                Window nextWindow;
                switch (user.Role)
                {
                    case "Operator":
                        nextWindow = new MainWindow();
                        break;
                    case "Supervisor":
                        nextWindow = new SupervisorDashboard(user);
                        break;
                    case "Admin":
                        nextWindow = new AdminDashboard(user);
                        break;
                    default:
                        // Unknown role - clear session and show error
                        SessionManager.EndSession();
                        ShowError("Account access unavailable", "Your account does not have a recognised system role. Please contact the system administrator.");
                        btnSignIn.IsEnabled = true;
                        btnSignIn.Content = "Sign In";
                        return;
                }

                // Ensure the opened window is maximized at runtime so it matches the full-page layout in designer
                nextWindow.ResizeMode = ResizeMode.CanResize;
                nextWindow.WindowState = WindowState.Maximized;

                // Open next and close login
                nextWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                // Log internally
                System.Diagnostics.Debug.WriteLine(ex);
                ShowError("Something went wrong", "We couldn't sign you in right now. Please try again.");
                if (btnSignIn != null)
                {
                    btnSignIn.IsEnabled = true;
                    btnSignIn.Content = "Sign In";
                }
            }
        }

        private void ShowError(string title, string message)
        {
            if (ErrorTitle != null)
                ErrorTitle.Text = title;

            if (ErrorMessage != null)
                ErrorMessage.Text = message;

            if (ErrorPanel != null)
                ErrorPanel.Visibility = Visibility.Visible;
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
                this.DragMove();
        }
    }
}
