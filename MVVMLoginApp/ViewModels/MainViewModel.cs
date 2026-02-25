using MVVMLoginApp.Models;

namespace MVVMLoginApp.ViewModels
{
    // MainViewModel controls which page is currently shown.
    // MainWindow binds its ContentControl to CurrentView.
    public class MainViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private BaseViewModel? _currentView;
        // Keep the currently logged in user so we can navigate back to Dashboard from Settings
        private User? _loggedInUser;
        public BaseViewModel? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public MainViewModel()
        {
            _authService = new AuthService();

            // Start on the Login page
            NavigateToLogin();
        }

        private void NavigateToLogin()
        {
            CurrentView = new LoginViewModel(_authService, OnLoginSuccess);
        }

        private void OnLoginSuccess(User user)
        {
            // Switch to Dashboard when login succeeds
            _loggedInUser = user;
            CurrentView = new DashboardViewModel(user, NavigateToLogin);
        }

        // Add this method to MainViewModel:
        private void NavigateToSettings()
        {
            CurrentView = new SettingsViewModel(NavigateToDashboard);
        }

        // Navigate back to the Dashboard using the stored user
        private void NavigateToDashboard()
        {
            if (_loggedInUser != null)
            {
                CurrentView = new DashboardViewModel(_loggedInUser, NavigateToLogin);
            }
            else
            {
                // If we don't have a user (shouldn't happen), go to Login
                NavigateToLogin();
            }
        }

        // Then wherever you want to trigger it (e.g., from DashboardViewModel),
        // pass the NavigateToSettings action as a parameter.
    }
}