using C971.Models;
using C971.Services;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace MauiAppC971.Views;

public partial class EditCoursePage : ContentPage
{
    private IDatabase<CourseModel> CourseDatabase { get; set; }
    private IDatabase<InstructorModel> InstructorDatabase { get; set; }
    private IDatabase<ObjectiveAssesModel> ObjectiveDatabase { get; set; }
    private IDatabase<PerformanceAssesModel> PerformanceDatabase { get; set; }
    private TermModel Term { get; set; }
    public InstructorModel Instructor { get; set; }
    public ObjectiveAssesModel ObjectiveAsses { get; set; }
    public PerformanceAssesModel PerformanceAsses { get; set; }
    public CourseModel Course { get; set; }

    public EditCoursePage(CourseModel course, InstructorModel instructor, ObjectiveAssesModel objective, PerformanceAssesModel performance)
    {
        InitializeComponent();

        CourseDatabase = new DatabaseService<CourseModel>();
        InstructorDatabase = new DatabaseService<InstructorModel>();
        ObjectiveDatabase = new DatabaseService<ObjectiveAssesModel>();
        PerformanceDatabase = new DatabaseService<PerformanceAssesModel>();
        Course = course;
        Instructor = instructor;
        ObjectiveAsses = objective;
        PerformanceAsses = performance;

        List<string> CourseStatuses = new List<string>()
    {
        "In Progress",
        "Completed",
        "Dropped",
        "Plan to Take"
    };

        CourseStatusPicker.ItemsSource = CourseStatuses;

        this.BindingContext = this;
    }

    private async void Save_Course_Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Load Instructor, Objective, and Performance 
            if (await PopulateInstructor() == false)
                return;
            else if (await PopulatePerformanceAsses() == false)
                return;
            else if (await PopulateObjectiveAsses() == false)
                return;
            else if (await PopulateCourse() == false)
                return;
            else
            {
                await CourseDatabase.AddAsync(Course);

                await DisplayAlert("Success", "Course updated successfully.", "OK");

                // Navigate back to the previous page
                await Navigation.PopAsync();
            }

        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error adding course: {ex.Message}");
            throw;
        }
    }

    private async void Delete_Course_Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool delete = await DisplayAlert("Delete Course", "Are you sure you want to delete this course?", "Yes", "No");
            if (!delete)
                return;
            await CourseDatabase.DeleteAsync(Course);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error deleting course: {ex.Message}");
            throw;
        }
    }



    private async Task<bool> PopulateCourse()
    {

        if (string.IsNullOrWhiteSpace(CourseName.Text))
        {
            await DisplayAlert("Error", "Please enter a course name.", "OK");
            return false;
        }
        else if (CourseStartDate.Date < DateTime.Now)
        {
            await DisplayAlert("Error", "Please enter a valid start date.", "OK");
            return false;
        }
        else if (CourseStartDate.Date > CourseEndDate.Date)
        {
            await DisplayAlert("Error", "Start date cannot be after end date.", "OK");
            return false;
        }
        else if (CourseStatusPicker == null)
        {
            await DisplayAlert("Error", "Please select a course status.", "OK");
            return false;
        }
        else
        {
            Course.TermId = Course.TermId;
            Course.CourseName = CourseName.Text;
            Course.CourseStartDate = CourseStartDate.Date;
            Course.CourseEndDate = CourseEndDate.Date;
            Course.CourseStatus = CourseStatusPicker.SelectedItem.ToString();
            Course.Notes = CourseNotes.Text;
            Course.InstructorId = Instructor.Id;
            Course.PAId = PerformanceAsses.Id;
            Course.OAId = ObjectiveAsses.Id;

            return true;
        }
    }

    private async Task<bool> PopulateInstructor()
    {
        Instructor = new InstructorModel();

        if (string.IsNullOrWhiteSpace(InstructorName.Text))
        {
            await DisplayAlert("Error", "Please enter an instructor name.", "OK");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(InstructorPhone.Text) || ValidatePhoneNumber(InstructorPhone.Text))
        {
            await DisplayAlert("Error", "Please enter a valid phone number.", "OK");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(InstructorEmail.Text))
        {
            await DisplayAlert("Error", "Please Enter a valid email address.", "OK");
            return false;
        }
        else
        {
            Instructor.InstructorName = InstructorName.Text;
            Instructor.InstructorPhone = InstructorPhone.Text;
            Instructor.InstructorEmail = InstructorEmail.Text;

            await InstructorDatabase.AddAsync(Instructor);

            return true;
        }
    }

    private async Task<bool> PopulatePerformanceAsses()
    {
        PerformanceAsses = new PerformanceAssesModel();

        if (string.IsNullOrWhiteSpace(PerformanceName.Text))
        {
            await DisplayAlert("Error", "Please enter a performance assessment name.", "OK");
            return false;
        }
        else if (PerformanceStartDate.Date < DateTime.Now)
        {
            await DisplayAlert("Error", "Please enter a valid performance start date.", "OK");
            return false;
        }
        else if (PerformanceStartDate.Date > PerformanceEndDate.Date)
        {
            await DisplayAlert("Error", "Performance tart date cannot be after end date.", "OK");
            return false;
        }
        else
        {
            PerformanceAsses.PerformanceName = PerformanceName.Text;
            PerformanceAsses.PerformanceStartDate = PerformanceStartDate.Date;
            PerformanceAsses.PerformanceEndDate = PerformanceEndDate.Date;

            await PerformanceDatabase.AddAsync(PerformanceAsses);

            return true;
        }
    }

    private async Task<bool> PopulateObjectiveAsses()
    {
        ObjectiveAsses = new ObjectiveAssesModel();

        if (string.IsNullOrWhiteSpace(ObjectiveName.Text))
        {
            await DisplayAlert("Error", "Please enter a objective assessment name.", "OK");
            return false;
        }
        else if (ObjectiveStartDate.Date < DateTime.Now)
        {
            await DisplayAlert("Error", "Please enter a valid objective start date.", "OK");
            return false;
        }
        else if (ObjectiveStartDate.Date > ObjectiveEndDate.Date)
        {
            await DisplayAlert("Error", "Objective start date cannot be after end date.", "OK");
            return false;
        }
        else
        {
            ObjectiveAsses.ObjectiveName = ObjectiveName.Text;
            ObjectiveAsses.ObjectiveStartDate = ObjectiveStartDate.Date;
            ObjectiveAsses.ObjectiveEndDate = ObjectiveEndDate.Date;

            await ObjectiveDatabase.AddAsync(ObjectiveAsses);

            return true;
        }

    }

    private bool ValidatePhoneNumber(string phoneNumber)
    {
        // A simple regex for demonstration; consider a more robust one for production
        string pattern = @"^\+?[0-9]{7,15}$";
        return Regex.IsMatch(phoneNumber, pattern);
    }
}