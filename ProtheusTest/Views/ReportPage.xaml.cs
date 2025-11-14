using System;
using System.Linq;
using Microsoft.Maui.Controls;
using ProtheusTest.Models;

namespace ProtheusTest.Views
{
    public partial class ReportPage : ContentPage
    {
        public ReportPage()
        {
            InitializeComponent();
            Atualizar();
        }

        private void Atualizar()
        {
            var lista = App.TestService.GetAll() ?? new List<TestCase>();

            LblTotal.Text = $"Total de testes: {lista.Count}";
            LblPendentes.Text = $"Pendentes: {lista.Count(x => x.Status == "Pendente")}";
            LblExecucao.Text = $"Em Execução: {lista.Count(x => x.Status == "Em Execução")}";
            LblAprovados.Text = $"Aprovados: {lista.Count(x => x.Status == "Aprovado")}";
            LblReprovados.Text = $"Reprovados: {lista.Count(x => x.Status == "Reprovado")}";
        }
    }
}
