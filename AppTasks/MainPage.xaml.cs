using AppTasks.ViewModel;

namespace AppTasks
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Start both flames pulsing forever
            await Task.WhenAll(
                AnimateFireAsync(LeftFire, 0),
                AnimateFireAsync(RightFire, 50) // small delay for natural variation
            );
        }

        private async Task AnimateFireAsync(Image image, int startDelay)
        {
            await Task.Delay(startDelay);

            // Loop forever while the page is visible
            while (true)
            {
                // Pulse up slightly
                await image.ScaleTo(1.5, 300, Easing.CubicInOut);
                await image.FadeTo(0.9, 200, Easing.CubicInOut);

                // Pulse down slightly
                await image.ScaleTo(1.3, 300, Easing.CubicInOut);
                await image.FadeTo(1.0, 200, Easing.CubicInOut);
            }
        }

    }
}
