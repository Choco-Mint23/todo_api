using Microsoft.Maui.Controls;

namespace ToDoApp.Pages
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            var user = DataService.Instance.CurrentUser;
            if (user != null)
            {
                UsernameLabel.Text = user.full_name;
                EmailLabel.Text    = user.email;
            }
        }

        void OnSignOutClicked(object sender, EventArgs e)
        {
            DataService.Instance.CurrentUser = null;
            // Return to sign-in screen
            Application.Current.MainPage = new NavigationPage(new SignInPage());
        }
    }
}
