using C971.Models;
using C971.Services;
using System.Collections.ObjectModel;

namespace MauiAppC971.Views;

public partial class NotificationsPage : ContentPage
{
    private IDatabase<CourseModel> courseDatabase;
    public ObservableCollection<CourseModel> Courses { get; set; } = new ObservableCollection<CourseModel>();

    public NotificationsPage()
    {
        InitializeComponent();

        courseDatabase = new DatabaseService<CourseModel>();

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
    }
}