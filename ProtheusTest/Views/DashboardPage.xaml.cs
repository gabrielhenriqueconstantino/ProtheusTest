using System;
using Microsoft.Maui.Controls;

namespace ProtheusTest.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
        }

        private async void AbrirListaTests(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TestCaseListPage());
        }

        private async void AbrirNovoTeste(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TestCaseFormPage());
        }

        private async void AbrirRelatorios(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ReportPage());
        }
    }
}
