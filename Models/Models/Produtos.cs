using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Models
{
    public class Produtos
    {
        public int Id { get; set; }

        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime DataAtualizacao { get; set; }
        public bool Ativo { get; set; }
        public int CategoriaId { get; set; }
    }
}
