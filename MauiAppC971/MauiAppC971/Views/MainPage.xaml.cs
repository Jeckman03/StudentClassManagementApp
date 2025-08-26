using C971.Models;
using C971.Services;
using Plugin.LocalNotification;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TermModel> Terms { get; set; }
    private IDatabase<TermModel> Database { get; set; }
    private IDatabase<CourseModel> CourseDatabase { get; set; }
    private const string NotificationShownKey = "NotificationShown";

    public static TermModel SelectedTerm { get; set; } = new TermModel();

    public MainPage()
    {
        InitializeComponent();

        Terms = new ObservableCollection<TermModel>();

        Database = new DatabaseService<TermModel>();
        CourseDatabase = new DatabaseService<CourseModel>();

        CheckAndShowNotifications();

        this.BindingContext = this;
    }

    private async void CheckAndShowNotifications()
    {
        NotificationRequest request;
        bool notificationAlreadyExists = false;
        var result = await LocalNotificationCenter.Current.RequestNotificationPermission();

        if (!result)
        {
            await DisplayAlert("Permission Denied", "Notifications are disabled. Please enable them in settings.", "OK");
        }

        var courses = await CourseDatabase.GetItemsAsync();

        foreach (var course in courses)
        {
            if (course.CourseStartDate == DateTime.Today || course.CourseEndDate == DateTime.Today)
            {
                if (!notificationAlreadyExists)
                {
                    request = new NotificationRequest
                    {
                        NotificationId = course.Id,
                        Title = "Course Reminder",
                        Description = course.CourseStartDate == DateTime.Today.AddDays(1)
                        ? $"The course '{course.CourseName}' starts soon."
                        : $"The course '{course.CourseName}' ends soon.",
                        ReturningData = course.CourseName,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Now
                        }
                    };

                    await LocalNotificationCenter.Current.Show(request);

                    Preferences.Set(NotificationShownKey, true);
                }
            }
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTermsAsync();
    }

    public async Task LoadTermsAsync()
    {
        try
        {
            Terms.Clear();

            var loadedterms = await Database.GetItemsAsync();

            foreach (var term in loadedterms)
            {
                Terms.Add(term);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading terms: {ex.Message}");
            throw;
        }
    }

    private async void Add_Term_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddTermPage());
    }

    private async void Select_Term_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var term = (TermModel)button.BindingContext;

        SelectedTerm = term;

        await Navigation.PushAsync(new TermDetailPage(SelectedTerm));
    }

    private async void Edit_Term_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var term = (TermModel)button.BindingContext;

        SelectedTerm = term;

        await Navigation.PushAsync(new EditTermPage(SelectedTerm));
    }
}