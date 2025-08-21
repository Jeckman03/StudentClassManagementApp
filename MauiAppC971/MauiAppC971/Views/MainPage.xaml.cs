using C971.Models;
using C971.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace MauiAppC971.Views;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TermModel> Terms { get; set; }
    private IDatabase<TermModel> Database { get; set; }

    public static TermModel SelectedTerm { get; set; } = new TermModel();

    public MainPage()
    {
        InitializeComponent();

        Terms = new ObservableCollection<TermModel>();

        Database = new DatabaseService<TermModel>();

        this.BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTermsAsync();
    }

    public async Task LoadTermsAsync()
    {
        try
        {
            Terms.Clear();

            var loadedterms = await Database.GetItemsAsync();

            foreach (var term in loadedterms)
            {
                Terms.Add(term);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error loading terms: {ex.Message}");
            throw;
        }
    }

    private async void Add_Term_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddTermPage());
    }

    private async void Select_Term_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var term = (TermModel)button.BindingContext;

        SelectedTerm = term;

        await Navigation.PushAsync(new TermDetailPage(SelectedTerm));
    }

    private async void Edit_Term_Button_Clicked(object sender, EventArgs e)
    {
        var button = (Button)sender;

        var term = (TermModel)button.BindingContext;

        SelectedTerm = term;

        await Navigation.PushAsync(new EditTermPage(SelectedTerm));
    }
}