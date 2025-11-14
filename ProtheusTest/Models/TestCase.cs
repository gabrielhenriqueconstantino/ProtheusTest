using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProtheusTest.Models
{
    public class TestCase
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Modulo { get; set; }
        public string Descricao { get; set; }
        public string Responsavel { get; set; }

        public string Status { get; set; } // Pendente, Em Execução, Aprovado, Reprovado

        public DateTime DataCriacao { get; set; } = DateTime.Now;
        public DateTime? DataConclusao { get; set; }
    }
}

