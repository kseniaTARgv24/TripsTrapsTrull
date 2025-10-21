namespace TripsTrapsTrull
{
    public partial class Rules : ContentPage
    {
        public Rules()
        {
            InitializeComponent();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}