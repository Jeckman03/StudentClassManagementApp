using C971.Models;

namespace MauiAppC971.Views;

public partial class CourseDetailPage : ContentPage
{
    public CourseModel Course { get; set; }
    public InstructorModel SelectedInstructor { get; set; }
    public ObjectiveAssesModel SelectedObjective { get; set; }
    public PerformanceAssesModel SelectedPerformance { get; set; }

    public CourseDetailPage(CourseModel course, InstructorModel instructor, ObjectiveAssesModel objective, PerformanceAssesModel performance)
    {
        InitializeComponent();

        Course = course;
        SelectedInstructor = instructor;
        SelectedObjective = objective;
        SelectedPerformance = performance;

        this.BindingContext = this;
    }

    public async Task ShareNotes(string notes)
    {
        await Share.RequestAsync(new ShareTextRequest
        {
            Text = notes,
            Title = "Share Course Notes"
        });
    }

    private async void Share_Button_Clicked(object sender, EventArgs e)
    {
        await ShareNotes(Course.Notes);
    }
}