using WiseCart.ViewModels;

namespace WiseCart.Views
{
    public partial class FamilyPage : ContentPage
    {
        public FamilyPage()
        {
            InitializeComponent();
            BindingContext = new FamilyViewModel();
        }
    }
}