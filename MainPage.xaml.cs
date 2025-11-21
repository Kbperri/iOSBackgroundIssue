using ArcGIS.Helpers;
using Esri.ArcGISRuntime.Portal;

namespace iOSBackgroundIssue
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object? sender, EventArgs e)
        {
            try
            {
                // Set up the AuthenticationManager to use OAuth for secure ArcGIS Online requests.
                ArcGISLoginPrompt.SetChallengeHandler();

                // Connect to the portal (ArcGIS Online, for example).
                ArcGISPortal arcgisPortal = await ArcGISPortal.CreateAsync(new Uri("https://www.arcgis.com/sharing/rest"), true);
                await Shell.Current.DisplayAlert("Signed In", $"Signed in", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.ToString(), "OK");
            }

            await Shell.Current.DisplayAlert("Finished", $"Finished", "OK");
        }
    }
}
