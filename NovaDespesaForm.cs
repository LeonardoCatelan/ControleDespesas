using ControleDespesas.Domain;
using ControleDespesas.Infra;

namespace ControleDespesas
{
    public partial class NovaDespesaForm : Form
    {
        public NovaDespesaForm()
        {
            InitializeComponent();

            btnSalvar.Click += btnSalvar_Click;
            btnCancelar.Click += (_, __) => Close();
        }

        private void btnSalvar_Click(object? sender, EventArgs e)
        {
            var descricao = txtDescricao.Text.Trim();
            var valor = numValor.Value;
            var vencimento = dtVencimento.Value.Date;
            var paga = chkPaga.Checked;

            if (string.IsNullOrWhiteSpace(descricao))
            {
                MessageBox.Show("Informe a descrição.");
                return;
            }

            if (valor <= 0)
            {
                MessageBox.Show("O valor deve ser maior que zero.");
                return;
            }

            var despesa = new Despesa
            {
                Descricao = descricao,
                Valor = (decimal)valor,
                Vencimento = vencimento,
                Paga = paga
            };

            using var db = new AppDbContext();
            db.Despesas.Add(despesa);
            db.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
