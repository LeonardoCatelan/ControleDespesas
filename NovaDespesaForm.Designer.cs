namespace ControleDespesas
{
    partial class NovaDespesaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtDescricao = new TextBox();
            dtVencimento = new DateTimePicker();
            chkPaga = new CheckBox();
            btnSalvar = new Button();
            btnCancelar = new Button();
            numValor = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numValor).BeginInit();
            SuspendLayout();
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(12, 12);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(295, 31);
            txtDescricao.TabIndex = 0;
            // 
            // dtVencimento
            // 
            dtVencimento.Location = new Point(12, 140);
            dtVencimento.Name = "dtVencimento";
            dtVencimento.Size = new Size(300, 31);
            dtVencimento.TabIndex = 2;
            // 
            // chkPaga
            // 
            chkPaga.AutoSize = true;
            chkPaga.Location = new Point(12, 213);
            chkPaga.Name = "chkPaga";
            chkPaga.Size = new Size(76, 29);
            chkPaga.TabIndex = 3;
            chkPaga.Text = "Paga";
            chkPaga.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(159, 357);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(112, 34);
            btnSalvar.TabIndex = 4;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(450, 357);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(112, 34);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // numValor
            // 
            numValor.DecimalPlaces = 2;
            numValor.Location = new Point(12, 77);
            numValor.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numValor.Name = "numValor";
            numValor.Size = new Size(180, 31);
            numValor.TabIndex = 6;
            // 
            // NovaDespesaForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 450);
            Controls.Add(numValor);
            Controls.Add(btnCancelar);
            Controls.Add(btnSalvar);
            Controls.Add(chkPaga);
            Controls.Add(dtVencimento);
            Controls.Add(txtDescricao);
            Name = "NovaDespesaForm";
            Text = "NovaDespesaForm";
            ((System.ComponentModel.ISupportInitialize)numValor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDescricao;
        private DateTimePicker dtVencimento;
        private CheckBox chkPaga;
        private Button btnSalvar;
        private Button btnCancelar;
        private NumericUpDown numValor;
    }
}