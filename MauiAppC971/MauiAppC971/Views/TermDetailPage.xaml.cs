using C971.Models;
using System.Collections.ObjectModel;

namespace MauiAppC971.Views;

public partial class TermDetailPage : ContentPage
{

    public ObservableCollection<CourseModel> Courses { get; set; }

    public TermDetailPage()
    {
        InitializeComponent();

        Courses = new ObservableCollection<CourseModel>()
        {
            new CourseModel() { CourseName = "Course 1", CourseStartDate = DateTime.Now, CourseEndDate = DateTime.Now.AddMonths(3)},
            new CourseModel() { CourseName = "Course 2", CourseStartDate = DateTime.Now, CourseEndDate = DateTime.Now.AddMonths(3)}
        };

        this.BindingContext = this;
    }

    private async void Add_Course_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddCoursePage());
    }

    private async void Edit_Course_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditCoursePage());
    }

    private async void Select_Course_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CourseDetailPage());
    }
}