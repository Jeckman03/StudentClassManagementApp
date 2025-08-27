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
    private IDatabase<PerformanceAssesModel> PerformanceDatabase { get; set; }
    private IDatabase<ObjectiveAssesModel> ObjectiveDatabase { get; set; }
    private IDatabase<InstructorModel> InstrutorDatabase { get; set; }

    private const string NotificationShownKey = "NotificationShown";

    public static TermModel SelectedTerm { get; set; } = new TermModel();

    public MainPage()
    {
        InitializeComponent();

        Terms = new ObservableCollection<TermModel>();

        Database = new DatabaseService<TermModel>();
        CourseDatabase = new DatabaseService<CourseModel>();
        PerformanceDatabase = new DatabaseService<PerformanceAssesModel>();
        ObjectiveDatabase = new DatabaseService<ObjectiveAssesModel>();
        InstrutorDatabase = new DatabaseService<InstructorModel>();

        CheckAndShowCourseNotifications();
        CheckAndShowPerformanceAssesmentNotifications();
        CheckAndShowObjectiveAssesmentNotifications();

        this.BindingContext = this;
    }

    private async Task AddDummyCode()
    {
        var term = new TermModel
        {
            Title = "Term 1",
            TermStartDate = DateTime.Now,
            TermEndDate = DateTime.Now.AddMonths(4)
        };

        var performance = new PerformanceAssesModel
        {
            PerformanceName = "Performance 1",
            PerformanceStartDate = DateTime.Today,
            PerformanceEndDate = DateTime.Today.AddMonths(1)
        };

        var objective = new ObjectiveAssesModel
        {
            ObjectiveName = "Objective 1",
            ObjectiveStartDate = DateTime.Today,
            ObjectiveEndDate = DateTime.Today.AddMonths(1)
        };

        var instructor = new InstructorModel
        {
            InstructorName = "Anika Patel",
            InstructorPhone = "555-123-4567",
            InstructorEmail = "anika.patel@strimeuniversity.edu"
        };

        var course = new CourseModel
        {
            CourseName = "Course 1",
            CourseStartDate = DateTime.Today,
            CourseEndDate = DateTime.Today.AddMonths(2),
            CourseStatus = "In Progress",
            TermId = term.Id,
            InstructorId = instructor.Id,
            PAId = performance.Id,
            OAId = objective.Id,
        };

        await Database.AddAsync(term);
        await CourseDatabase.AddAsync(course);
        await PerformanceDatabase.AddAsync(performance);
        await ObjectiveDatabase.AddAsync(objective);
        await InstrutorDatabase.AddAsync(instructor);

    }

    private async void CheckAndShowCourseNotifications()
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
                        Description = course.CourseStartDate == DateTime.Today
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

    private async void CheckAndShowPerformanceAssesmentNotifications()
    {
        NotificationRequest request;
        bool notificationAlreadyExists = false;
        var result = await LocalNotificationCenter.Current.RequestNotificationPermission();

        if (!result)
        {
            await DisplayAlert("Permission Denied", "Notifications are disabled. Please enable them in settings.", "OK");
        }

        var performances = await PerformanceDatabase.GetItemsAsync();

        foreach (var performance in performances)
        {
            if (performance.PerformanceStartDate == DateTime.Today || performance.PerformanceEndDate == DateTime.Today)
            {
                if (!notificationAlreadyExists)
                {
                    request = new NotificationRequest
                    {
                        NotificationId = performance.Id,
                        Title = "Assessment Reminder",
                        Description = performance.PerformanceStartDate == DateTime.Today
                        ? $"The performance assessment '{performance.PerformanceName}' starts soon."
                        : $"The performance assessment '{performance.PerformanceName}' ends soon.",
                        ReturningData = performance.PerformanceName,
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

    private async void CheckAndShowObjectiveAssesmentNotifications()
    {
        NotificationRequest request;
        bool notificationAlreadyExists = false;
        var result = await LocalNotificationCenter.Current.RequestNotificationPermission();

        if (!result)
        {
            await DisplayAlert("Permission Denied", "Notifications are disabled. Please enable them in settings.", "OK");
        }

        var objectives = await ObjectiveDatabase.GetItemsAsync();

        foreach (var objective in objectives)
        {
            if (objective.ObjectiveStartDate == DateTime.Today || objective.ObjectiveEndDate == DateTime.Today)
            {
                if (!notificationAlreadyExists)
                {
                    request = new NotificationRequest
                    {
                        NotificationId = objective.Id,
                        Title = "Assessment Reminder",
                        Description = objective.ObjectiveStartDate == DateTime.Today
                        ? $"The objective assessment '{objective.ObjectiveName}' starts soon."
                        : $"The objective assessment '{objective.ObjectiveName}' ends soon.",
                        ReturningData = objective.ObjectiveName,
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
        await AddDummyCode();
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