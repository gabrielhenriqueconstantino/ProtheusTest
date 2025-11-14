using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProtheusTest.Models;

namespace ProtheusTest.Views
{
    public partial class TestCaseListPage : ContentPage
    {
        public TestCaseListPage()
        {
            InitializeComponent();
            CarregarLista();
        }

        private void CarregarLista()
        {
            ListTests.ItemsSource = App.TestService.GetAll();
        }

        private async void AbrirDetalhes(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is TestCase item)
            {
                await Navigation.PushAsync(new TestCaseDetailPage(item.Id));
            }
        }
    }
}

