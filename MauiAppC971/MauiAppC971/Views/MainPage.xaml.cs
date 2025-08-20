using C971.Models;
using System.Collections.ObjectModel;

namespace MauiAppC971.Views;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TermModel> Terms { get; set; }

    public MainPage()
    {
        InitializeComponent();
        Terms = new ObservableCollection<TermModel>()
        {
            new TermModel { Title = "Term 1", TermStartDate = DateTime.Now, TermEndDate = DateTime.Now.AddMonths(3) },
            new TermModel { Title = "Term 2", TermStartDate = DateTime.Now.AddMonths(4), TermEndDate = DateTime.Now.AddMonths(6) }
        };
        this.BindingContext = this;
    }

    private async void Add_Term_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditTermPage());
    }

    private async void Select_Term_Button_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TermDetailPage());
    }
}