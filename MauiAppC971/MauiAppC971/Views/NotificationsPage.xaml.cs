using C971.Models;
using C971.Services;
using System.Collections.ObjectModel;

namespace MauiAppC971.Views;

public partial class NotificationsPage : ContentPage
{
    private IDatabase<CourseModel> courseDatabase;
    private IDatabase<PerformanceAssesModel> performanceDatabase;
    private IDatabase<ObjectiveAssesModel> objectiveDatabase;
    public ObservableCollection<CourseModel> Courses { get; set; } = new ObservableCollection<CourseModel>();
    public ObservableCollection<PerformanceAssesModel> Performances { get; set; } = new ObservableCollection<PerformanceAssesModel>();
    public ObservableCollection<ObjectiveAssesModel> Objectives { get; set; } = new ObservableCollection<ObjectiveAssesModel>();

    public NotificationsPage()
    {
        InitializeComponent();

        courseDatabase = new DatabaseService<CourseModel>();
        performanceDatabase = new DatabaseService<PerformanceAssesModel>();
        objectiveDatabase = new DatabaseService<ObjectiveAssesModel>();

        this.BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var courses = await courseDatabase.GetItemsAsync();
        Courses.Clear();
        foreach (var course in courses)
        {
            if (course.CourseStartDate == DateTime.Today || course.CourseEndDate == DateTime.Today)
            {
                Courses.Add(course);
            }
        }

        var performances = await performanceDatabase.GetItemsAsync();
        foreach (var performance in performances)
        {
            if (performance.PerformanceStartDate == DateTime.Today || performance.PerformanceEndDate == DateTime.Today)
            {
                Performances.Add(performance);
            }
        }

        var objectives = await objectiveDatabase.GetItemsAsync();
        foreach (var objective in objectives)
        {
            if (objective.ObjectiveStartDate == DateTime.Today || objective.ObjectiveEndDate == DateTime.Today)
            {
                Objectives.Add(objective);
            }
        }
    }
}