using C971.Models;
using C971.Services;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace MauiAppC971.Views;

public partial class AddCoursePage : ContentPage
{
    private IDatabase<CourseModel> CourseDatabase { get; set; }
    private IDatabase<InstructorModel> InstructorDatabase { get; set; }
    private IDatabase<ObjectiveAssesModel> ObjectiveDatabase { get; set; }
    private IDatabase<PerformanceAssesModel> PerformanceDatabase { get; set; }
    private TermModel Term { get; set; }
    private CourseModel Course { get; set; } = new CourseModel();
    private InstructorModel Instructor { get; set; } = new InstructorModel();
    private ObjectiveAssesModel ObjectiveAsses { get; set; } = new ObjectiveAssesModel();
    private PerformanceAssesModel Assessment { get; set; } = new PerformanceAssesModel();


    public AddCoursePage(TermModel term)
    {
        InitializeComponent();

        CourseDatabase = new DatabaseService<CourseModel>();
        InstructorDatabase = new DatabaseService<InstructorModel>();
        ObjectiveDatabase = new DatabaseService<ObjectiveAssesModel>();
        PerformanceDatabase = new DatabaseService<PerformanceAssesModel>();

        Term = term;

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

    private async void Add_Course_Button_Clicked(object sender, EventArgs e)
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
                await DisplayAlert("Success", "Course added successfully.", "OK");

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
            Course.TermId = Term.Id;
            Course.CourseName = CourseName.Text;
            Course.CourseStartDate = CourseStartDate.Date;
            Course.CourseEndDate = CourseEndDate.Date;
            Course.TermId = MainPage.SelectedTerm.Id;
            Course.CourseStatus = CourseStatusPicker.SelectedItem.ToString();
            Course.Notes = CourseNotes.Text;
            Course.InstructorId = Instructor.Id;
            Course.PAId = Assessment.Id;
            Course.OAId = ObjectiveAsses.Id;

            await CourseDatabase.AddAsync(Course);

            return true;
        }
    }

    private async Task<bool> PopulateInstructor()
    {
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
            Assessment.PerformanceName = PerformanceName.Text;
            Assessment.PerformanceStartDate = PerformanceStartDate.Date;
            Assessment.PerformanceEndDate = PerformanceEndDate.Date;

            await PerformanceDatabase.AddAsync(Assessment);

            return true;
        }
    }

    private async Task<bool> PopulateObjectiveAsses()
    {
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