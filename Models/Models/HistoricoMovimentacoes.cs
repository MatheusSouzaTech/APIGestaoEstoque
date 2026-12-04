using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Models.Models
{
    public class HistoricoMovimentacoes
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public TipoMovimentacao TipoMovimentacao { get; set; }
        public int IdUsuarioResponsavel { get; set; }
        public string Observacoes { get; set; }

    }

    public enum TipoMovimentacao
    {
        [Description("Entrada")]
        Entrada,
        [Description("Saida")]
        Saida
    }
}
