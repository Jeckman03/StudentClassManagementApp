using C971.Models;
using C971.Services;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class EditTermPage : ContentPage
{
    private IDatabase<TermModel> Database { get; set; }
    public TermModel Term { get; set; } = new TermModel();

    public EditTermPage(TermModel term)
    {
        InitializeComponent();

        Term = term;
        Database = new DatabaseService<TermModel>();

        this.BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Term = MainPage.SelectedTerm;

    }

    private async void Delete_Term_Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool delete = await DisplayAlert("Delete Term", "Are you sure you want to delete this term?", "Yes", "No");
            if (!delete)
                return;
            await Database.DeleteAsync(Term);

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error deleting term: {ex.Message}");
            throw;
        }
    }

    private async void Save_Term_Button_Clicked(object sender, EventArgs e)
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
                await DisplayAlert("Saved", "Term changes saved successfully.", "OK");
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error in saving term changes: {ex.Message}");
            throw;
        }
    }
}