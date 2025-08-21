using C971.Models;
using C971.Services;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class AddTermPage : ContentPage
{
    private IDatabase<TermModel> Database { get; set; }
    public TermModel Term { get; set; } = new TermModel();

    public AddTermPage()
    {
        InitializeComponent();

        Database = new DatabaseService<TermModel>();

        this.BindingContext = this;
    }

    private async void Add_Term_Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(TermName.Text))
            {
                await DisplayAlert("Error", "Please enter a term name.", "OK");
                return;
            }
            else if (StartDate.Date < DateTime.Now)
            {
                await DisplayAlert("Error", "Please enter a valid start date.", "OK");
                return;
            }
            else if (StartDate.Date > EndDate.Date)
            {
                await DisplayAlert("Error", "Start date cannot be after end date.", "OK");
                return;
            }
            else
            {
                Term.Title = TermName.Text;
                Term.TermStartDate = StartDate.Date;
                Term.TermEndDate = EndDate.Date;
                await Database.AddAsync(Term);
                await DisplayAlert("Success", "Term added successfully.", "OK");
                // Navigate back to the previous page
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error in Add_Term_Button_Clicked: {ex.Message}");
            throw;
        }
    }
}