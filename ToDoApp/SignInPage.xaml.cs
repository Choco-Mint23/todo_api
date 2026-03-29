using Microsoft.Maui.Controls;

namespace ToDoApp
{
    public partial class SignInPage : ContentPage
    {
        public SignInPage()
        {
            InitializeComponent();
        }

        async void OnSignInClicked(object sender, EventArgs e)
        {
            string email    = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text      ?? "";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please enter your email and password.", "OK");
                return;
            }

            // Call the sign-in API
            (UserClass user, string message) =
                await ApiService.Instance.SignInAsync(email, password);

            if (user == null)
            {
                await DisplayAlert("Error", message, "OK");
                return;
            }

            DataService.Instance.CurrentUser = user;

            // Switch to the Shell (tab bar) after successful login
            Application.Current.MainPage = new AppShell();
        }

        async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }
    }
}
