using Microsoft.Maui.Controls;

namespace ToDoApp
{
    public partial class SignUpPage : ContentPage
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        async void OnSignUpClicked(object sender, EventArgs e)
        {
            string firstName = FirstNameEntry.Text?.Trim() ?? "";
            string lastName  = LastNameEntry.Text?.Trim()  ?? "";
            string email     = EmailEntry.Text?.Trim()     ?? "";
            string password  = PasswordEntry.Text          ?? "";
            string confirm   = ConfirmPasswordEntry.Text   ?? "";

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName)  ||
                string.IsNullOrWhiteSpace(email)     ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            if (password != confirm)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            // Call the sign-up API
            (bool success, string message) =
                await ApiService.Instance.SignUpAsync(firstName, lastName, email, password, confirm);

            if (!success)
            {
                await DisplayAlert("Error", message, "OK");
                return;
            }

            await DisplayAlert("Success", "Account created! Please sign in.", "OK");
            await Navigation.PopAsync();
        }

        async void OnSignInClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
