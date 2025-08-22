using C971.Models;
using C971.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class TermDetailPage : ContentPage
{
    private IDatabase<CourseModel> Database { get; set; }
    private IDatabase<InstructorModel> InstructorDatabase { get; set; }
    private IDatabase<ObjectiveAssesModel> ObjectiveDatabase { get; set; }
    private IDatabase<PerformanceAssesModel> PerformanceDatabase { get; set; }
    public ObservableCollection<CourseModel> Courses { get; set; }
    public TermModel Term { get; set; } = new TermModel();
    public CourseModel SelectedCourse { get; set; } = new CourseModel();
    public InstructorModel SelectedInstructor { get; set; } = new InstructorModel();
    public PerformanceAssesModel SelectedPerformance { get; set; } = new PerformanceAssesModel();
    public ObjectiveAssesModel SelectedObjective { get; set; } = new ObjectiveAssesModel();


    public TermDetailPage(TermModel term)
    {
        InitializeComponent();

        Database = new DatabaseService<CourseModel>();
        InstructorDatabase = new DatabaseService<InstructorModel>();
        ObjectiveDatabase = new DatabaseService<ObjectiveAssesModel>();
        PerformanceDatabase = new DatabaseService<PerformanceAssesModel>();
        Term = term;

        Courses = new ObservableCollection<CourseModel>();

        this.BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCoursesAsync();
    }

    private async Task GetInstructor()
    {
        try
        {
            var instructors = await InstructorDatabase.GetItemsAsync();

            foreach (var instructor in instructors)
            {
                if (instructor.Id == SelectedCourse.InstructorId)
                {
                    SelectedInstructor = instructor;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not get instructor information: {ex.Message}");
            throw;
        }
    }

    private async Task GetObjective()
    {
        try
        {
            var objectives = await ObjectiveDatabase.GetItemsAsync();
            foreach (var objective in objectives)
            {
                if (objective.Id == SelectedCourse.OAId)
                {
                    SelectedObjective = objective;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not get objective information: {ex.Message}");
            throw;
        }
    }

    private async Task GetPerformance()
    {
        try
        {
            var performances = await PerformanceDatabase.GetItemsAsync();
            foreach (var performance in performances)
            {
                if (performance.Id == SelectedCourse.PAId)
                {
                    SelectedPerformance = performance;
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Could not get performance information: {ex.Message}");
            throw;
        }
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

        await GetInstructor();
        await GetObjective();
        await GetPerformance();

        await Navigation.PushAsync(new EditCoursePage(SelectedCourse, SelectedInstructor, SelectedObjective, SelectedPerformance));

    }

    private async void Select_Course_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var course = (CourseModel)button.BindingContext;

        SelectedCourse = course;

        await GetInstructor();
        await GetObjective();
        await GetPerformance();

        await Navigation.PushAsync(new CourseDetailPage(SelectedCourse, SelectedInstructor, SelectedObjective, SelectedPerformance));
    }

}