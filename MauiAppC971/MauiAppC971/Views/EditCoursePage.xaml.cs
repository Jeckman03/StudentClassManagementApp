using C971.Models;
using C971.Services;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class EditCoursePage : ContentPage
{
    private IDatabase<CourseModel> Database { get; set; }
    public CourseModel Course { get; set; }

    public EditCoursePage(CourseModel course)
    {
        InitializeComponent();

        Database = new DatabaseService<CourseModel>();
        Course = course;

        this.BindingContext = this;
    }

    private async void Save_Course_Button_Clicked(object sender, EventArgs e)
    {

    }

    private async void Delete_Course_Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool delete = await DisplayAlert("Delete Course", "Are you sure you want to delete this course?", "Yes", "No");
            if (!delete)
                return;
            await Database.DeleteAsync(Course);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error deleting course: {ex.Message}");
            throw;
        }
    }
}