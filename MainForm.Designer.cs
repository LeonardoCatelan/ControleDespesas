namespace ControleDespesas
{
    partial class MainForm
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
            btnNova = new Button();
            gridDespesas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridDespesas).BeginInit();
            SuspendLayout();
            // 
            // btnNova
            // 
            btnNova.Location = new Point(30, 36);
            btnNova.Name = "btnNova";
            btnNova.Size = new Size(150, 34);
            btnNova.TabIndex = 0;
            btnNova.Text = "Nova Despesa";
            btnNova.UseVisualStyleBackColor = true;
            btnNova.Click += btnNova_Click;
            // 
            // gridDespesas
            // 
            gridDespesas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDespesas.Location = new Point(205, 122);
            gridDespesas.Name = "gridDespesas";
            gridDespesas.RowHeadersWidth = 62;
            gridDespesas.Size = new Size(360, 225);
            gridDespesas.TabIndex = 1;
            gridDespesas.CellContentClick += dataGridView1_CellContentClick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gridDespesas);
            Controls.Add(btnNova);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)gridDespesas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnNova;

        

        private DataGridView gridDespesas;

        //Se precisar criar um Botão, ir no form, botão direito e abrir designer
        //daí usa o atalho para abrir a toolbox: Ctrl + Alt + x
        //Então ir em controles comuns > Botão e arrastar
        //Para mudar o nome do botão, apertar F4 com o botão selecionado
        //E ir em "Name" para alterar o nome do botão em código
        //E em "Text" para alterar o texto que está no botão.
    }
}