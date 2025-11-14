using ProtheusTest.Models;

namespace ProtheusTest.Views
{
    public partial class TestCaseFormPage : ContentPage
    {
        private TestCase _editing;

        public TestCaseFormPage(TestCase editing = null)
        {
            InitializeComponent();
            _editing = editing;

            if (editing != null)
            {
                Title = "Editar Caso";
                TituloEntry.Text = editing.Titulo;
                ModuloEntry.Text = editing.Modulo;
                DescricaoEditor.Text = editing.Descricao;
                ResponsavelEntry.Text = editing.Responsavel;

                // Forma mais segura:
                StatusPicker.SelectedIndex =
                    StatusPicker.Items.IndexOf(editing.Status);
            }
        }

        private async void Salvar_Clicked(object sender, EventArgs e)
        {
            // Validação básica
            if (string.IsNullOrWhiteSpace(TituloEntry.Text))
            {
                await DisplayAlert("Erro", "O título é obrigatório.", "OK");
                return;
            }

            if (_editing == null)
            {
                // Criando novo item
                var novo = new TestCase
                {
                    Titulo = TituloEntry.Text,
                    Modulo = ModuloEntry.Text,
                    Descricao = DescricaoEditor.Text,
                    Responsavel = ResponsavelEntry.Text,
                    Status = StatusPicker.SelectedItem?.ToString() ?? "Pendente"
                };

                App.TestService.Add(novo);
            }
            else
            {
                // Editando item existente
                _editing.Titulo = TituloEntry.Text;
                _editing.Modulo = ModuloEntry.Text;
                _editing.Descricao = DescricaoEditor.Text;
                _editing.Responsavel = ResponsavelEntry.Text;
                _editing.Status = StatusPicker.SelectedItem?.ToString();

                if (_editing.Status == "Aprovado" || _editing.Status == "Reprovado")
                    _editing.DataConclusao = DateTime.Now;
                else
                    _editing.DataConclusao = null;

                App.TestService.Update(_editing);
            }

            await DisplayAlert("Sucesso", "Dados salvos com sucesso!", "OK");
            await Navigation.PopAsync();
        }
    }
}
