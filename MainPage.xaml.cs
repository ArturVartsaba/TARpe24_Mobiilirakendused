using System.Threading.Tasks;

namespace TARpe24_Mobiilirakendused
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void ValgusfoorBtn_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("Valgusfoor");
        }
    }
}
