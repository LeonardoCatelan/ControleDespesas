using ControleDespesas.Infra;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ControleDespesas
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            /*
            Load += MainForm_Load;
            btnNova.Click += BtnNova_Click;
            */
            CarregarGrid();
        }

        private void CarregarGrid()
        {
            using var db = new AppDbContext();

            var lista = db.Despesas
                .AsNoTracking()
                .OrderBy(x => x.Vencimento)
                .Select(x => new
                {
                    x.Id,
                    x.Descricao,
                    x.Valor,
                    Vencimento = x.Vencimento.ToString("dd/MM/yyyy"),
                    Status = x.Paga ? "Paga" : "Em aberto"
                })
                .ToList();

            gridDespesas.DataSource = lista;
            gridDespesas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDespesas.ReadOnly = true;
            gridDespesas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDespesas.MultiSelect = false;

        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            using var form = new NovaDespesaForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                CarregarGrid();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
