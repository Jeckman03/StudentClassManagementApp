using C971.Models;
using C971.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class TermDetailPage : ContentPage
{
    private IDatabase<CourseModel> Database { get; set; }
    public ObservableCollection<CourseModel> Courses { get; set; }
    public TermModel Term { get; set; } = new TermModel();
    public CourseModel SelectedCourse { get; set; } = new CourseModel();

    public TermDetailPage(TermModel term)
    {
        InitializeComponent();

        Database = new DatabaseService<CourseModel>();
        Term = term;

        Courses = new ObservableCollection<CourseModel>();

        this.BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCoursesAsync();
    }

    public async Task LoadCoursesAsync()
    {
        try
        {
            Courses.Clear();

            var loadedCourses = await Database.GetItemsAsync();

            foreach (var course in loadedCourses)
            {
                if (course.TermId == Term.Id)
                {
                    Courses.Add(course);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading courses: {ex.Message}");
            throw;
        }
    }

    private async void Add_Course_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddCoursePage(Term));
    }

    private async void Edit_Course_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var course = (CourseModel)button.BindingContext;

        SelectedCourse = course;

        await Navigation.PushAsync(new EditCoursePage(SelectedCourse));

    }

    private async void Select_Course_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CourseDetailPage());
    }

}