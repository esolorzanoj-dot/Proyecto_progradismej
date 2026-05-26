using CapaNegocio;
using CapaEntidad;
using System;
using Microsoft.Maui.Controls;

namespace SistemaEnviosMaui.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void btnIngresar_Clicked(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text;
            string clave = txtPassword.Text;

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(clave))
            {
                await DisplayAlert("Atención", "Por favor llene todos los campos", "OK");
                return;
            }

            indicador.IsVisible = true;
            indicador.IsRunning = true;

            Usuario user = new CN_Usuario().Login(correo, clave);

            indicador.IsRunning = false;
            indicador.IsVisible = false;

            if (user != null)
            {
                await DisplayAlert("Éxito", "Bienvenido " + user.NombreCompleto, "OK");
                Application.Current.MainPage = new PrincipalPage(user);
            }
            else
            {
                await DisplayAlert("Error", "Correo o contraseña incorrectos", "OK");
            }
        }

        private void OnOjoClicked(object sender, EventArgs e)
        {
            txtPassword.IsPassword = !txtPassword.IsPassword;

            // Cambia el ícono según el estado
            if (sender is Label ojo)
                ojo.Text = txtPassword.IsPassword ? "👁️" : "🙈";
        }

        private void OnSalirClicked(object sender, EventArgs e)
        {
        }

        private void OnRegistroClicked(object sender, EventArgs e)
        {
        }
    }
}
