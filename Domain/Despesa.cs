using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDespesas.Domain
{
    public class Despesa
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public DateTime Vencimento { get; set; }
        public bool Paga { get; set; }

        public DateTime? DataPagamento {  get; set; }
        public string? Observacoes {  get; set; }
    }
}
