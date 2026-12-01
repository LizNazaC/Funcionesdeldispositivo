using Funcionesdeldispositivo.ViewModels;

namespace Funcionesdeldispositivo;

public partial class MainPage : ContentPage
{
    private readonly PersonasViewModel _viewModel;

    public MainPage(PersonasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarPersonasAsync();
    }
}
