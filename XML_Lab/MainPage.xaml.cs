using XML_Lab.Strategy;
namespace XML_Lab
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
            ViewModel = new MainPageViewModel();
            BindingContext = ViewModel;

            Application.Current.ModalPopping += OnModalPopping;
        }

        private async void OnModalPopping(object? sender, ModalPoppingEventArgs e)
        {
            if (e.Modal == this)
            {
                await HandleAppClosing();
            }
        }

        protected override bool OnBackButtonPressed()
        {
            Task.Run(HandleAppClosing);
            return true;
        }

        private async Task HandleAppClosing()
        {
            bool result = await DisplayAlert("Підтвердження",
                                             "Чи дійсно ви хочете завершити роботу з програмою?",
                                             "Так", "Ні");

            if (result)
            {
                Microsoft.Maui.Controls.Application.Current?.Quit();
            }
        }
    }
}