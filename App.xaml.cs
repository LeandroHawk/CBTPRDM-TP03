using PackageTrackerApp.Views;

namespace PackageTrackerApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new TrackingPage());
        }
    }
}