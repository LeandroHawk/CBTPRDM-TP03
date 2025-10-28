using PackageTrackerApp.ViewModels;

namespace PackageTrackerApp.Views
{
    public partial class TrackingPage : ContentPage
    {
        private TrackingViewModel _viewModel;

        public TrackingPage()
        {
            InitializeComponent();
            _viewModel = new TrackingViewModel();
            BindingContext = _viewModel;
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_viewModel.TrackingCode))
            {
                await DisplayAlert("Erro", "Insira um código de rastreamento válido.", "OK");
                return;
            }

            await _viewModel.FetchPackageInfoAsync();
            await Navigation.PushAsync(new ResultsPage { BindingContext = _viewModel });
        }
    }
}