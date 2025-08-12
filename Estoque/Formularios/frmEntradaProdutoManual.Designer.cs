namespace Estoque.Formularios
{
    partial class frmEntradaProdutoManual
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
            this.gbCadastroManual = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btCancelar = new System.Windows.Forms.Button();
            this.tbQuantidade = new System.Windows.Forms.TextBox();
            this.btConfirmar = new System.Windows.Forms.Button();
            this.tbDescricao = new System.Windows.Forms.TextBox();
            this.tbCodBarras = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgEstoque = new System.Windows.Forms.DataGridView();
            this.tbOpcao = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbEntradaAutomatica = new System.Windows.Forms.GroupBox();
            this.pbLoad = new System.Windows.Forms.ProgressBar();
            this.tbCodAutomatico = new System.Windows.Forms.TextBox();
            this.gbCadastroManual.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEstoque)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbOpcao)).BeginInit();
            this.gbEntradaAutomatica.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbCadastroManual
            // 
            this.gbCadastroManual.Controls.Add(this.label5);
            this.gbCadastroManual.Controls.Add(this.label4);
            this.gbCadastroManual.Controls.Add(this.label3);
            this.gbCadastroManual.Controls.Add(this.btCancelar);
            this.gbCadastroManual.Controls.Add(this.tbQuantidade);
            this.gbCadastroManual.Controls.Add(this.btConfirmar);
            this.gbCadastroManual.Controls.Add(this.tbDescricao);
            this.gbCadastroManual.Controls.Add(this.tbCodBarras);
            this.gbCadastroManual.Location = new System.Drawing.Point(12, 37);
            this.gbCadastroManual.Name = "gbCadastroManual";
            this.gbCadastroManual.Size = new System.Drawing.Size(400, 156);
            this.gbCadastroManual.TabIndex = 0;
            this.gbCadastroManual.TabStop = false;
            this.gbCadastroManual.Text = "Entrada manual";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(233, 28);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Quantidade";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Desc. Produto";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Cód. Barras";
            // 
            // btCancelar
            // 
            this.btCancelar.Enabled = false;
            this.btCancelar.Location = new System.Drawing.Point(236, 108);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(100, 20);
            this.btCancelar.TabIndex = 4;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // tbQuantidade
            // 
            this.tbQuantidade.Enabled = false;
            this.tbQuantidade.Location = new System.Drawing.Point(236, 44);
            this.tbQuantidade.Name = "tbQuantidade";
            this.tbQuantidade.Size = new System.Drawing.Size(100, 20);
            this.tbQuantidade.TabIndex = 3;
            // 
            // btConfirmar
            // 
            this.btConfirmar.Enabled = false;
            this.btConfirmar.Location = new System.Drawing.Point(236, 82);
            this.btConfirmar.Name = "btConfirmar";
            this.btConfirmar.Size = new System.Drawing.Size(100, 20);
            this.btConfirmar.TabIndex = 2;
            this.btConfirmar.Text = "Confirmar";
            this.btConfirmar.UseVisualStyleBackColor = true;
            this.btConfirmar.Click += new System.EventHandler(this.btConfirmar_Click);
            // 
            // tbDescricao
            // 
            this.tbDescricao.Location = new System.Drawing.Point(42, 108);
            this.tbDescricao.Name = "tbDescricao";
            this.tbDescricao.Size = new System.Drawing.Size(100, 20);
            this.tbDescricao.TabIndex = 1;
            this.tbDescricao.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // tbCodBarras
            // 
            this.tbCodBarras.Location = new System.Drawing.Point(42, 44);
            this.tbCodBarras.Name = "tbCodBarras";
            this.tbCodBarras.Size = new System.Drawing.Size(100, 20);
            this.tbCodBarras.TabIndex = 0;
            this.tbCodBarras.TextChanged += new System.EventHandler(this.tbCodBarras_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dgEstoque);
            this.groupBox2.Location = new System.Drawing.Point(12, 199);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(760, 239);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "groupBox2";
            // 
            // dgEstoque
            // 
            this.dgEstoque.AllowUserToAddRows = false;
            this.dgEstoque.AllowUserToDeleteRows = false;
            this.dgEstoque.AllowUserToOrderColumns = true;
            this.dgEstoque.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEstoque.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgEstoque.Location = new System.Drawing.Point(3, 16);
            this.dgEstoque.Name = "dgEstoque";
            this.dgEstoque.ReadOnly = true;
            this.dgEstoque.Size = new System.Drawing.Size(754, 220);
            this.dgEstoque.TabIndex = 0;
            this.dgEstoque.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgEstoque_CellContentClick);
            this.dgEstoque.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgEstoque_CellContentDoubleClick);
            // 
            // tbOpcao
            // 
            this.tbOpcao.LargeChange = 2;
            this.tbOpcao.Location = new System.Drawing.Point(355, 2);
            this.tbOpcao.Maximum = 1;
            this.tbOpcao.Name = "tbOpcao";
            this.tbOpcao.Size = new System.Drawing.Size(104, 45);
            this.tbOpcao.TabIndex = 2;
            this.tbOpcao.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(245, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Entrada manual";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(474, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Entrada automatica";
            // 
            // gbEntradaAutomatica
            // 
            this.gbEntradaAutomatica.Controls.Add(this.pbLoad);
            this.gbEntradaAutomatica.Controls.Add(this.tbCodAutomatico);
            this.gbEntradaAutomatica.Enabled = false;
            this.gbEntradaAutomatica.Location = new System.Drawing.Point(418, 37);
            this.gbEntradaAutomatica.Name = "gbEntradaAutomatica";
            this.gbEntradaAutomatica.Size = new System.Drawing.Size(351, 156);
            this.gbEntradaAutomatica.TabIndex = 5;
            this.gbEntradaAutomatica.TabStop = false;
            this.gbEntradaAutomatica.Text = "Entrada automatica";
            this.gbEntradaAutomatica.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // pbLoad
            // 
            this.pbLoad.Location = new System.Drawing.Point(49, 118);
            this.pbLoad.Name = "pbLoad";
            this.pbLoad.Size = new System.Drawing.Size(240, 10);
            this.pbLoad.Step = 25;
            this.pbLoad.TabIndex = 1;
            // 
            // tbCodAutomatico
            // 
            this.tbCodAutomatico.Location = new System.Drawing.Point(49, 66);
            this.tbCodAutomatico.Name = "tbCodAutomatico";
            this.tbCodAutomatico.Size = new System.Drawing.Size(240, 20);
            this.tbCodAutomatico.TabIndex = 0;
            this.tbCodAutomatico.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // frmEntradaProdutoManual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 450);
            this.Controls.Add(this.gbEntradaAutomatica);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbCadastroManual);
            this.Controls.Add(this.tbOpcao);
            this.Name = "frmEntradaProdutoManual";
            this.Text = "Entrada  de produtos";
            this.Load += new System.EventHandler(this.frmEntradaProdutoManual_Load);
            this.gbCadastroManual.ResumeLayout(false);
            this.gbCadastroManual.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgEstoque)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbOpcao)).EndInit();
            this.gbEntradaAutomatica.ResumeLayout(false);
            this.gbEntradaAutomatica.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCadastroManual;
        private System.Windows.Forms.TextBox tbDescricao;
        private System.Windows.Forms.TextBox tbCodBarras;
        private System.Windows.Forms.TextBox tbQuantidade;
        private System.Windows.Forms.Button btConfirmar;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgEstoque;
        private System.Windows.Forms.TrackBar tbOpcao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbEntradaAutomatica;
        private System.Windows.Forms.ProgressBar pbLoad;
        private System.Windows.Forms.TextBox tbCodAutomatico;
    }
}