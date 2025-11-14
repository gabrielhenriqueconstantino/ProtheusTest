using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProtheusTest.Models;

namespace ProtheusTest.Services
{
    public class TestCaseService
    {
        private List<TestCase> _cases = new();
        private int _nextId = 1;

        public List<TestCase> GetAll() => _cases;

        public TestCase? GetById(int id) =>
            _cases.FirstOrDefault(x => x.Id == id);

        public void Add(TestCase test)
        {
            test.Id = _nextId++;
            _cases.Add(test);
        }

        public void Update(TestCase test)
        {
            var existing = GetById(test.Id);
            if (existing == null) return;

            existing.Titulo = test.Titulo;
            existing.Modulo = test.Modulo;
            existing.Descricao = test.Descricao;
            existing.Responsavel = test.Responsavel;
            existing.Status = test.Status;
            existing.DataConclusao = test.DataConclusao;
        }

        public void Delete(int id)
        {
            var test = GetById(id);
            if (test != null)
                _cases.Remove(test);
        }
    }
}
