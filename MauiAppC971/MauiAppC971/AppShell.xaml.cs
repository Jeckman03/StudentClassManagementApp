namespace MauiAppC971
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.AddTermPage), typeof(Views.AddTermPage));
            Routing.RegisterRoute(nameof(Views.EditTermPage), typeof(Views.EditTermPage));
            Routing.RegisterRoute(nameof(Views.TermDetailPage), typeof(Views.TermDetailPage));
            Routing.RegisterRoute(nameof(Views.AddCoursePage), typeof(Views.AddCoursePage));
            Routing.RegisterRoute(nameof(Views.CourseDetailPage), typeof(Views.CourseDetailPage));
            Routing.RegisterRoute(nameof(Views.EditCoursePage), typeof(Views.EditCoursePage));
            Routing.RegisterRoute(nameof(Views.NotificationsPage), typeof(Views.NotificationsPage));
        }
    }
}
