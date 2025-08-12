namespace Estoque.Formularios
{
    partial class frmCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastro));
            this.tabCadastroProduto = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button2 = new System.Windows.Forms.Button();
            this.ckBoxAddCodigo = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbId = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.CbGrupo = new System.Windows.Forms.ComboBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.rtbAnotacao = new System.Windows.Forms.RichTextBox();
            this.tbQuantidade = new System.Windows.Forms.TextBox();
            this.tbPreco = new System.Windows.Forms.TextBox();
            this.tbCodigoBarras = new System.Windows.Forms.TextBox();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbId = new System.Windows.Forms.TextBox();
            this.dtGridProduto = new System.Windows.Forms.DataGridView();
            this.tabPageGrupoProduto = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.tbGrupoProduto = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.tbIdGrupoProduto = new System.Windows.Forms.TextBox();
            this.btnSalvarGrupo = new System.Windows.Forms.Button();
            this.btnCancelarGrupoProduto = new System.Windows.Forms.Button();
            this.btnNovoGrupo = new System.Windows.Forms.Button();
            this.dtGridGrupoProduto = new System.Windows.Forms.DataGridView();
            this.tabCadastroProduto.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridProduto)).BeginInit();
            this.tabPageGrupoProduto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridGrupoProduto)).BeginInit();
            this.SuspendLayout();
            // 
            // tabCadastroProduto
            // 
            this.tabCadastroProduto.Controls.Add(this.tabPage2);
            this.tabCadastroProduto.Controls.Add(this.tabPageGrupoProduto);
            this.tabCadastroProduto.Location = new System.Drawing.Point(12, 12);
            this.tabCadastroProduto.Name = "tabCadastroProduto";
            this.tabCadastroProduto.SelectedIndex = 0;
            this.tabCadastroProduto.Size = new System.Drawing.Size(776, 426);
            this.tabCadastroProduto.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.ckBoxAddCodigo);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label4);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.lbId);
            this.tabPage2.Controls.Add(this.btnSalvar);
            this.tabPage2.Controls.Add(this.CbGrupo);
            this.tabPage2.Controls.Add(this.btnCancelar);
            this.tabPage2.Controls.Add(this.btnNovo);
            this.tabPage2.Controls.Add(this.rtbAnotacao);
            this.tabPage2.Controls.Add(this.tbQuantidade);
            this.tabPage2.Controls.Add(this.tbPreco);
            this.tabPage2.Controls.Add(this.tbCodigoBarras);
            this.tabPage2.Controls.Add(this.tbName);
            this.tabPage2.Controls.Add(this.tbId);
            this.tabPage2.Controls.Add(this.dtGridProduto);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(768, 400);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Cadastrar Produto";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(627, 132);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 23;
            this.button2.Text = "Atualizar Tabela";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // ckBoxAddCodigo
            // 
            this.ckBoxAddCodigo.AutoSize = true;
            this.ckBoxAddCodigo.Location = new System.Drawing.Point(194, 150);
            this.ckBoxAddCodigo.Name = "ckBoxAddCodigo";
            this.ckBoxAddCodigo.Size = new System.Drawing.Size(136, 17);
            this.ckBoxAddCodigo.TabIndex = 20;
            this.ckBoxAddCodigo.Text = "Gerar Código de Barras";
            this.ckBoxAddCodigo.UseVisualStyleBackColor = true;
            this.ckBoxAddCodigo.CheckedChanged += new System.EventHandler(this.ckBoxAddCodigo_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(340, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 13);
            this.label6.TabIndex = 19;
            this.label6.Text = "Anotações e observações";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(191, 88);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 18;
            this.label5.Text = "Quantidade";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(191, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 17;
            this.label4.Text = "Preço";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 13);
            this.label3.TabIndex = 16;
            this.label3.Text = "Grupo de produto";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Código de Barras";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Nome";
            // 
            // lbId
            // 
            this.lbId.AutoSize = true;
            this.lbId.Location = new System.Drawing.Point(15, 5);
            this.lbId.Name = "lbId";
            this.lbId.Size = new System.Drawing.Size(16, 13);
            this.lbId.TabIndex = 13;
            this.lbId.Text = "Id";
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(627, 57);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(75, 23);
            this.btnSalvar.TabIndex = 12;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // CbGrupo
            // 
            this.CbGrupo.FormattingEnabled = true;
            this.CbGrupo.Location = new System.Drawing.Point(18, 148);
            this.CbGrupo.Name = "CbGrupo";
            this.CbGrupo.Size = new System.Drawing.Size(154, 21);
            this.CbGrupo.TabIndex = 11;
            this.CbGrupo.SelectedIndexChanged += new System.EventHandler(this.CbGrupo_SelectedIndexChanged);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(627, 94);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 10;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(627, 21);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(75, 23);
            this.btnNovo.TabIndex = 9;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // rtbAnotacao
            // 
            this.rtbAnotacao.Location = new System.Drawing.Point(343, 65);
            this.rtbAnotacao.Name = "rtbAnotacao";
            this.rtbAnotacao.Size = new System.Drawing.Size(251, 96);
            this.rtbAnotacao.TabIndex = 8;
            this.rtbAnotacao.Text = "";
            // 
            // tbQuantidade
            // 
            this.tbQuantidade.Location = new System.Drawing.Point(194, 104);
            this.tbQuantidade.Name = "tbQuantidade";
            this.tbQuantidade.Size = new System.Drawing.Size(110, 20);
            this.tbQuantidade.TabIndex = 6;
            this.tbQuantidade.TextChanged += new System.EventHandler(this.tbQuantidade_TextChanged);
            // 
            // tbPreco
            // 
            this.tbPreco.Location = new System.Drawing.Point(194, 65);
            this.tbPreco.Name = "tbPreco";
            this.tbPreco.Size = new System.Drawing.Size(110, 20);
            this.tbPreco.TabIndex = 5;
            this.tbPreco.TextChanged += new System.EventHandler(this.tbPreco_TextChanged);
            // 
            // tbCodigoBarras
            // 
            this.tbCodigoBarras.Location = new System.Drawing.Point(18, 104);
            this.tbCodigoBarras.Name = "tbCodigoBarras";
            this.tbCodigoBarras.Size = new System.Drawing.Size(154, 20);
            this.tbCodigoBarras.TabIndex = 3;
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(18, 65);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(154, 20);
            this.tbName.TabIndex = 2;
            // 
            // tbId
            // 
            this.tbId.Location = new System.Drawing.Point(18, 21);
            this.tbId.Name = "tbId";
            this.tbId.Size = new System.Drawing.Size(41, 20);
            this.tbId.TabIndex = 1;
            // 
            // dtGridProduto
            // 
            this.dtGridProduto.AllowUserToAddRows = false;
            this.dtGridProduto.AllowUserToDeleteRows = false;
            this.dtGridProduto.AllowUserToOrderColumns = true;
            this.dtGridProduto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridProduto.Location = new System.Drawing.Point(0, 183);
            this.dtGridProduto.Name = "dtGridProduto";
            this.dtGridProduto.ReadOnly = true;
            this.dtGridProduto.Size = new System.Drawing.Size(768, 217);
            this.dtGridProduto.TabIndex = 0;
            this.dtGridProduto.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridProduto_CellContentClick);
            // 
            // tabPageGrupoProduto
            // 
            this.tabPageGrupoProduto.Controls.Add(this.button1);
            this.tabPageGrupoProduto.Controls.Add(this.label8);
            this.tabPageGrupoProduto.Controls.Add(this.tbGrupoProduto);
            this.tabPageGrupoProduto.Controls.Add(this.label7);
            this.tabPageGrupoProduto.Controls.Add(this.tbIdGrupoProduto);
            this.tabPageGrupoProduto.Controls.Add(this.btnSalvarGrupo);
            this.tabPageGrupoProduto.Controls.Add(this.btnCancelarGrupoProduto);
            this.tabPageGrupoProduto.Controls.Add(this.btnNovoGrupo);
            this.tabPageGrupoProduto.Controls.Add(this.dtGridGrupoProduto);
            this.tabPageGrupoProduto.Location = new System.Drawing.Point(4, 22);
            this.tabPageGrupoProduto.Name = "tabPageGrupoProduto";
            this.tabPageGrupoProduto.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageGrupoProduto.Size = new System.Drawing.Size(768, 400);
            this.tabPageGrupoProduto.TabIndex = 2;
            this.tabPageGrupoProduto.Text = "CadastrarGrupoDeProduto";
            this.tabPageGrupoProduto.UseVisualStyleBackColor = true;
            this.tabPageGrupoProduto.Click += new System.EventHandler(this.tabPageGrupoProduto_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(592, 154);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 22;
            this.button1.Text = "Atualizar Tabela";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_3);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(24, 87);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(36, 13);
            this.label8.TabIndex = 21;
            this.label8.Text = "Grupo";
            // 
            // tbGrupoProduto
            // 
            this.tbGrupoProduto.Location = new System.Drawing.Point(27, 103);
            this.tbGrupoProduto.Name = "tbGrupoProduto";
            this.tbGrupoProduto.Size = new System.Drawing.Size(154, 20);
            this.tbGrupoProduto.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(24, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(16, 13);
            this.label7.TabIndex = 19;
            this.label7.Text = "Id";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // tbIdGrupoProduto
            // 
            this.tbIdGrupoProduto.Location = new System.Drawing.Point(27, 64);
            this.tbIdGrupoProduto.Name = "tbIdGrupoProduto";
            this.tbIdGrupoProduto.Size = new System.Drawing.Size(154, 20);
            this.tbIdGrupoProduto.TabIndex = 17;
            this.tbIdGrupoProduto.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnSalvarGrupo
            // 
            this.btnSalvarGrupo.Location = new System.Drawing.Point(592, 81);
            this.btnSalvarGrupo.Name = "btnSalvarGrupo";
            this.btnSalvarGrupo.Size = new System.Drawing.Size(75, 23);
            this.btnSalvarGrupo.TabIndex = 15;
            this.btnSalvarGrupo.Text = "Salvar";
            this.btnSalvarGrupo.UseVisualStyleBackColor = true;
            this.btnSalvarGrupo.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // btnCancelarGrupoProduto
            // 
            this.btnCancelarGrupoProduto.Location = new System.Drawing.Point(592, 118);
            this.btnCancelarGrupoProduto.Name = "btnCancelarGrupoProduto";
            this.btnCancelarGrupoProduto.Size = new System.Drawing.Size(75, 23);
            this.btnCancelarGrupoProduto.TabIndex = 14;
            this.btnCancelarGrupoProduto.Text = "Cancelar";
            this.btnCancelarGrupoProduto.UseVisualStyleBackColor = true;
            this.btnCancelarGrupoProduto.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnNovoGrupo
            // 
            this.btnNovoGrupo.Location = new System.Drawing.Point(592, 45);
            this.btnNovoGrupo.Name = "btnNovoGrupo";
            this.btnNovoGrupo.Size = new System.Drawing.Size(75, 23);
            this.btnNovoGrupo.TabIndex = 13;
            this.btnNovoGrupo.Text = "Novo";
            this.btnNovoGrupo.UseVisualStyleBackColor = true;
            this.btnNovoGrupo.Click += new System.EventHandler(this.button3_Click);
            // 
            // dtGridGrupoProduto
            // 
            this.dtGridGrupoProduto.AllowUserToAddRows = false;
            this.dtGridGrupoProduto.AllowUserToDeleteRows = false;
            this.dtGridGrupoProduto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridGrupoProduto.Location = new System.Drawing.Point(0, 183);
            this.dtGridGrupoProduto.Name = "dtGridGrupoProduto";
            this.dtGridGrupoProduto.ReadOnly = true;
            this.dtGridGrupoProduto.Size = new System.Drawing.Size(768, 217);
            this.dtGridGrupoProduto.TabIndex = 1;
            // 
            // frmCadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabCadastroProduto);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCadastro";
            this.Text = "Cadastro";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCadastro_FormClosed);
            this.Load += new System.EventHandler(this.frmCadastro_Load);
            this.tabCadastroProduto.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridProduto)).EndInit();
            this.tabPageGrupoProduto.ResumeLayout(false);
            this.tabPageGrupoProduto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridGrupoProduto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabCadastroProduto;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPageGrupoProduto;
        private System.Windows.Forms.DataGridView dtGridProduto;
        private System.Windows.Forms.DataGridView dtGridGrupoProduto;
        private System.Windows.Forms.TextBox tbQuantidade;
        private System.Windows.Forms.TextBox tbPreco;
        private System.Windows.Forms.TextBox tbCodigoBarras;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbId;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.RichTextBox rtbAnotacao;
        private System.Windows.Forms.ComboBox CbGrupo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbId;
        private System.Windows.Forms.CheckBox ckBoxAddCodigo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tbIdGrupoProduto;
        private System.Windows.Forms.Button btnSalvarGrupo;
        private System.Windows.Forms.Button btnCancelarGrupoProduto;
        private System.Windows.Forms.Button btnNovoGrupo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbGrupoProduto;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}