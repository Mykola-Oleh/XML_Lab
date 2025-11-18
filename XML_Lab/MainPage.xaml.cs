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

        }
        private async void ExitButtonClicked(object sender, EventArgs e)
        {
            bool answear = await DisplayAlert("Підтвердження", "Ви дійсно хочете вийти?", "Так", "Ні");
            if (answear)
            {
                System.Environment.Exit(0);
            }
        }
    }
}