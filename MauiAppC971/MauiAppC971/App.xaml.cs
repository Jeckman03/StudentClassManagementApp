using Plugin.LocalNotification;

namespace MauiAppC971
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            LocalNotificationCenter.Current.NotificationActionTapped += Current_NotificationActionTapped;
        }

        private async void Current_NotificationActionTapped(Plugin.LocalNotification.EventArgs.NotificationEventArgs e)
        {
            await Shell.Current.GoToAsync("//NotificationsPage");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}