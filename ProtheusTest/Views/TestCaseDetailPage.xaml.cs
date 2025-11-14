using ProtheusTest.Models;

namespace ProtheusTest.Views
{
    public partial class TestCaseDetailPage : ContentPage
    {
        private TestCase _case;

        public TestCaseDetailPage(int id)
        {
            InitializeComponent();

            _case = App.TestService.GetById(id);
            BindingContext = _case;
        }

        private async void Editar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TestCaseFormPage(_case));
        }

        private async void Excluir_Clicked(object sender, EventArgs e)
        {
            var confirmar = await DisplayAlert("Confirmar", "Deseja excluir este caso?", "Sim", "Não");

            if (!confirmar) return;

            App.TestService.Delete(_case.Id);
            await Navigation.PopAsync();
        }
    }
}

