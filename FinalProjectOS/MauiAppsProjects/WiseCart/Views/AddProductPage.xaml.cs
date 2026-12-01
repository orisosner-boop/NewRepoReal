using WiseCart.ViewModels;

namespace WiseCart.Views
{
    public partial class AddProductPage : ContentPage
    {
        public AddProductPage()
        {
            InitializeComponent();
            BindingContext = new AddProductViewModel();
        }
    }
}