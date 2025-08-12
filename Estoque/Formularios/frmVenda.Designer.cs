namespace Estoque.Formularios
{
    partial class frmVenda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVenda));
            this.gbListaProdutos = new System.Windows.Forms.GroupBox();
            this.dgListaDeProdutos = new System.Windows.Forms.DataGridView();
            this.gbProduto = new System.Windows.Forms.GroupBox();
            this.lbTotal = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btExcluiItensVenda = new System.Windows.Forms.Button();
            this.tbPrecoUnitario = new System.Windows.Forms.MaskedTextBox();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btRegistrar = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btAddCarrinho = new System.Windows.Forms.Button();
            this.brBuscarProduto = new System.Windows.Forms.Button();
            this.tbValorTotalProduto = new System.Windows.Forms.TextBox();
            this.tbQuantidade = new System.Windows.Forms.TextBox();
            this.tbDescricao = new System.Windows.Forms.TextBox();
            this.tbCodigoBarras = new System.Windows.Forms.TextBox();
            this.gbCliente = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btIdentificar = new System.Windows.Forms.Button();
            this.tbCPFCNPJ = new System.Windows.Forms.TextBox();
            this.tbNomeCliente = new System.Windows.Forms.TextBox();
            this.gbPagamento = new System.Windows.Forms.GroupBox();
            this.btAddItens = new System.Windows.Forms.Button();
            this.btFinalizar = new System.Windows.Forms.Button();
            this.rtbObs = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbVendedor = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbDesconto = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbbFormaPagamento = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbTotal = new System.Windows.Forms.TextBox();
            this.gbEstoque = new System.Windows.Forms.GroupBox();
            this.dgEstoque = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbTotalComDesconto = new System.Windows.Forms.TextBox();
            this.lbTotalDaVenda = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.tbParcela = new System.Windows.Forms.TextBox();
            this.cbQtdParcelas = new System.Windows.Forms.ComboBox();
            this.lbValorParcela = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.gbListaProdutos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgListaDeProdutos)).BeginInit();
            this.gbProduto.SuspendLayout();
            this.gbCliente.SuspendLayout();
            this.gbPagamento.SuspendLayout();
            this.gbEstoque.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEstoque)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbListaProdutos
            // 
            this.gbListaProdutos.Controls.Add(this.dgListaDeProdutos);
            this.gbListaProdutos.Location = new System.Drawing.Point(9, 229);
            this.gbListaProdutos.Name = "gbListaProdutos";
            this.gbListaProdutos.Size = new System.Drawing.Size(636, 268);
            this.gbListaProdutos.TabIndex = 0;
            this.gbListaProdutos.TabStop = false;
            this.gbListaProdutos.Text = "Carrinho de compra";
            // 
            // dgListaDeProdutos
            // 
            this.dgListaDeProdutos.AllowUserToAddRows = false;
            this.dgListaDeProdutos.AllowUserToDeleteRows = false;
            this.dgListaDeProdutos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgListaDeProdutos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgListaDeProdutos.Location = new System.Drawing.Point(3, 16);
            this.dgListaDeProdutos.Name = "dgListaDeProdutos";
            this.dgListaDeProdutos.ReadOnly = true;
            this.dgListaDeProdutos.Size = new System.Drawing.Size(630, 249);
            this.dgListaDeProdutos.TabIndex = 0;
            this.dgListaDeProdutos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgListaDeProdutos_CellContentClick);
            this.dgListaDeProdutos.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgListaDeProdutos_CellValueChanged);
            this.dgListaDeProdutos.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dgListaDeProdutos_RowPostPaint);
            this.dgListaDeProdutos.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgListaDeProdutos_RowsAdded);
            this.dgListaDeProdutos.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgListaDeProdutos_RowsRemoved);
            this.dgListaDeProdutos.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.dgListaDeProdutos_ControlAdded);
            this.dgListaDeProdutos.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.dgListaDeProdutos_ControlRemoved);
            // 
            // gbProduto
            // 
            this.gbProduto.Controls.Add(this.lbTotal);
            this.gbProduto.Controls.Add(this.label8);
            this.gbProduto.Controls.Add(this.btExcluiItensVenda);
            this.gbProduto.Controls.Add(this.tbPrecoUnitario);
            this.gbProduto.Controls.Add(this.btnLimpar);
            this.gbProduto.Controls.Add(this.label5);
            this.gbProduto.Controls.Add(this.btRegistrar);
            this.gbProduto.Controls.Add(this.label4);
            this.gbProduto.Controls.Add(this.label3);
            this.gbProduto.Controls.Add(this.label2);
            this.gbProduto.Controls.Add(this.label1);
            this.gbProduto.Controls.Add(this.btAddCarrinho);
            this.gbProduto.Controls.Add(this.brBuscarProduto);
            this.gbProduto.Controls.Add(this.tbValorTotalProduto);
            this.gbProduto.Controls.Add(this.tbQuantidade);
            this.gbProduto.Controls.Add(this.tbDescricao);
            this.gbProduto.Controls.Add(this.tbCodigoBarras);
            this.gbProduto.Location = new System.Drawing.Point(651, 60);
            this.gbProduto.Name = "gbProduto";
            this.gbProduto.Size = new System.Drawing.Size(318, 283);
            this.gbProduto.TabIndex = 1;
            this.gbProduto.TabStop = false;
            this.gbProduto.Text = "Produto";
            // 
            // lbTotal
            // 
            this.lbTotal.AutoSize = true;
            this.lbTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotal.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbTotal.Location = new System.Drawing.Point(165, 236);
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(109, 31);
            this.lbTotal.TabIndex = 12;
            this.lbTotal.Text = "R$ 0,00";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 246);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(153, 20);
            this.label8.TabIndex = 11;
            this.label8.Text = "TOTAL CARRINHO:";
            // 
            // btExcluiItensVenda
            // 
            this.btExcluiItensVenda.Location = new System.Drawing.Point(232, 143);
            this.btExcluiItensVenda.Name = "btExcluiItensVenda";
            this.btExcluiItensVenda.Size = new System.Drawing.Size(75, 41);
            this.btExcluiItensVenda.TabIndex = 8;
            this.btExcluiItensVenda.Text = "Excluir Item";
            this.btExcluiItensVenda.UseVisualStyleBackColor = true;
            this.btExcluiItensVenda.Click += new System.EventHandler(this.btAlterarPreco_Click);
            // 
            // tbPrecoUnitario
            // 
            this.tbPrecoUnitario.Enabled = false;
            this.tbPrecoUnitario.Location = new System.Drawing.Point(21, 116);
            this.tbPrecoUnitario.Name = "tbPrecoUnitario";
            this.tbPrecoUnitario.Size = new System.Drawing.Size(100, 20);
            this.tbPrecoUnitario.TabIndex = 2;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(232, 100);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 41);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "Limpar Campos";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 142);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Quantidade";
            // 
            // btRegistrar
            // 
            this.btRegistrar.Enabled = false;
            this.btRegistrar.Location = new System.Drawing.Point(140, 200);
            this.btRegistrar.Name = "btRegistrar";
            this.btRegistrar.Size = new System.Drawing.Size(167, 23);
            this.btRegistrar.TabIndex = 9;
            this.btRegistrar.Text = "Registrar venda";
            this.btRegistrar.UseVisualStyleBackColor = true;
            this.btRegistrar.Click += new System.EventHandler(this.btRegistrar_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Preço unitário";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 56);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Descrição Produto";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 184);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Valor total produto";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Código de barras";
            // 
            // btAddCarrinho
            // 
            this.btAddCarrinho.Enabled = false;
            this.btAddCarrinho.Location = new System.Drawing.Point(140, 143);
            this.btAddCarrinho.Name = "btAddCarrinho";
            this.btAddCarrinho.Size = new System.Drawing.Size(75, 41);
            this.btAddCarrinho.TabIndex = 6;
            this.btAddCarrinho.Text = "Adicionar carrinho";
            this.btAddCarrinho.UseVisualStyleBackColor = true;
            this.btAddCarrinho.Click += new System.EventHandler(this.btAddCarrinho_Click);
            // 
            // brBuscarProduto
            // 
            this.brBuscarProduto.Location = new System.Drawing.Point(140, 100);
            this.brBuscarProduto.Name = "brBuscarProduto";
            this.brBuscarProduto.Size = new System.Drawing.Size(75, 41);
            this.brBuscarProduto.TabIndex = 5;
            this.brBuscarProduto.Text = "Buscar produto";
            this.brBuscarProduto.UseVisualStyleBackColor = true;
            this.brBuscarProduto.Click += new System.EventHandler(this.brBuscarProduto_Click);
            // 
            // tbValorTotalProduto
            // 
            this.tbValorTotalProduto.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbValorTotalProduto.Enabled = false;
            this.tbValorTotalProduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbValorTotalProduto.Location = new System.Drawing.Point(21, 200);
            this.tbValorTotalProduto.Name = "tbValorTotalProduto";
            this.tbValorTotalProduto.Size = new System.Drawing.Size(100, 23);
            this.tbValorTotalProduto.TabIndex = 4;
            // 
            // tbQuantidade
            // 
            this.tbQuantidade.Enabled = false;
            this.tbQuantidade.Location = new System.Drawing.Point(21, 158);
            this.tbQuantidade.Name = "tbQuantidade";
            this.tbQuantidade.Size = new System.Drawing.Size(100, 20);
            this.tbQuantidade.TabIndex = 3;
            this.tbQuantidade.TextChanged += new System.EventHandler(this.tbQuantidade_TextChanged);
            // 
            // tbDescricao
            // 
            this.tbDescricao.Location = new System.Drawing.Point(21, 72);
            this.tbDescricao.Name = "tbDescricao";
            this.tbDescricao.Size = new System.Drawing.Size(286, 20);
            this.tbDescricao.TabIndex = 1;
            this.tbDescricao.TextChanged += new System.EventHandler(this.tbDescricao_TextChanged);
            // 
            // tbCodigoBarras
            // 
            this.tbCodigoBarras.Location = new System.Drawing.Point(21, 30);
            this.tbCodigoBarras.Name = "tbCodigoBarras";
            this.tbCodigoBarras.Size = new System.Drawing.Size(286, 20);
            this.tbCodigoBarras.TabIndex = 0;
            // 
            // gbCliente
            // 
            this.gbCliente.Controls.Add(this.label7);
            this.gbCliente.Controls.Add(this.label6);
            this.gbCliente.Controls.Add(this.btIdentificar);
            this.gbCliente.Controls.Add(this.tbCPFCNPJ);
            this.gbCliente.Controls.Add(this.tbNomeCliente);
            this.gbCliente.Location = new System.Drawing.Point(651, 4);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(565, 57);
            this.gbCliente.TabIndex = 2;
            this.gbCliente.TabStop = false;
            this.gbCliente.Text = "Cliente";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(271, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "CPF/CNPJ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(11, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "Nome Cliente";
            // 
            // btIdentificar
            // 
            this.btIdentificar.Location = new System.Drawing.Point(475, 17);
            this.btIdentificar.Name = "btIdentificar";
            this.btIdentificar.Size = new System.Drawing.Size(75, 35);
            this.btIdentificar.TabIndex = 10;
            this.btIdentificar.Text = "Identificar cliente";
            this.btIdentificar.UseVisualStyleBackColor = true;
            this.btIdentificar.Click += new System.EventHandler(this.btIdentificar_Click);
            // 
            // tbCPFCNPJ
            // 
            this.tbCPFCNPJ.Enabled = false;
            this.tbCPFCNPJ.Location = new System.Drawing.Point(274, 30);
            this.tbCPFCNPJ.Name = "tbCPFCNPJ";
            this.tbCPFCNPJ.Size = new System.Drawing.Size(143, 20);
            this.tbCPFCNPJ.TabIndex = 1;
            this.tbCPFCNPJ.Text = "11111111111";
            // 
            // tbNomeCliente
            // 
            this.tbNomeCliente.Enabled = false;
            this.tbNomeCliente.Location = new System.Drawing.Point(9, 30);
            this.tbNomeCliente.Name = "tbNomeCliente";
            this.tbNomeCliente.Size = new System.Drawing.Size(252, 20);
            this.tbNomeCliente.TabIndex = 0;
            this.tbNomeCliente.Text = "Cliente Balcão";
            // 
            // gbPagamento
            // 
            this.gbPagamento.Controls.Add(this.lbTotalDaVenda);
            this.gbPagamento.Controls.Add(this.btAddItens);
            this.gbPagamento.Controls.Add(this.btFinalizar);
            this.gbPagamento.Controls.Add(this.label15);
            this.gbPagamento.Controls.Add(this.rtbObs);
            this.gbPagamento.Controls.Add(this.label13);
            this.gbPagamento.Controls.Add(this.cmbVendedor);
            this.gbPagamento.Controls.Add(this.button1);
            this.gbPagamento.Controls.Add(this.label9);
            this.gbPagamento.Controls.Add(this.tbTotalComDesconto);
            this.gbPagamento.Controls.Add(this.label10);
            this.gbPagamento.Controls.Add(this.tbDesconto);
            this.gbPagamento.Controls.Add(this.label11);
            this.gbPagamento.Controls.Add(this.cbbFormaPagamento);
            this.gbPagamento.Controls.Add(this.label12);
            this.gbPagamento.Controls.Add(this.tbTotal);
            this.gbPagamento.Enabled = false;
            this.gbPagamento.Location = new System.Drawing.Point(994, 62);
            this.gbPagamento.Name = "gbPagamento";
            this.gbPagamento.Size = new System.Drawing.Size(223, 437);
            this.gbPagamento.TabIndex = 7;
            this.gbPagamento.TabStop = false;
            this.gbPagamento.Text = "Pagamento";
            this.gbPagamento.Enter += new System.EventHandler(this.gbPagamento_Enter);
            // 
            // btAddItens
            // 
            this.btAddItens.Location = new System.Drawing.Point(127, 329);
            this.btAddItens.Name = "btAddItens";
            this.btAddItens.Size = new System.Drawing.Size(75, 23);
            this.btAddItens.TabIndex = 19;
            this.btAddItens.Text = "Add itens";
            this.btAddItens.UseVisualStyleBackColor = true;
            this.btAddItens.Click += new System.EventHandler(this.btAddItens_Click);
            // 
            // btFinalizar
            // 
            this.btFinalizar.Location = new System.Drawing.Point(16, 329);
            this.btFinalizar.Name = "btFinalizar";
            this.btFinalizar.Size = new System.Drawing.Size(94, 23);
            this.btFinalizar.TabIndex = 18;
            this.btFinalizar.Text = "Finalizar venda";
            this.btFinalizar.UseVisualStyleBackColor = true;
            this.btFinalizar.Click += new System.EventHandler(this.btFinalizar_Click);
            // 
            // rtbObs
            // 
            this.rtbObs.Location = new System.Drawing.Point(5, 266);
            this.rtbObs.Name = "rtbObs";
            this.rtbObs.Size = new System.Drawing.Size(211, 57);
            this.rtbObs.TabIndex = 17;
            this.rtbObs.Text = "";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(84, 213);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 13);
            this.label13.TabIndex = 10;
            this.label13.Text = "Vendedor";
            // 
            // cmbVendedor
            // 
            this.cmbVendedor.FormattingEnabled = true;
            this.cmbVendedor.Location = new System.Drawing.Point(50, 231);
            this.cmbVendedor.Name = "cmbVendedor";
            this.cmbVendedor.Size = new System.Drawing.Size(121, 21);
            this.cmbVendedor.TabIndex = 16;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(58, 141);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 23);
            this.button1.TabIndex = 14;
            this.button1.Text = "Calcular Desconto";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(82, 98);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 7;
            this.label9.Text = "Total Final";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(84, 55);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 5;
            this.label10.Text = "Desconto";
            // 
            // tbDesconto
            // 
            this.tbDesconto.Enabled = false;
            this.tbDesconto.Location = new System.Drawing.Point(50, 73);
            this.tbDesconto.Name = "tbDesconto";
            this.tbDesconto.Size = new System.Drawing.Size(121, 20);
            this.tbDesconto.TabIndex = 12;
            this.tbDesconto.TextChanged += new System.EventHandler(this.tbDesconto_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(64, 169);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(93, 13);
            this.label11.TabIndex = 3;
            this.label11.Text = "Forma Pagamento";
            // 
            // cbbFormaPagamento
            // 
            this.cbbFormaPagamento.FormattingEnabled = true;
            this.cbbFormaPagamento.Items.AddRange(new object[] {
            "Debito",
            "Credito",
            "Pix",
            "Dinheiro",
            "Caderneta",
            "Cheque"});
            this.cbbFormaPagamento.Location = new System.Drawing.Point(50, 187);
            this.cbbFormaPagamento.Name = "cbbFormaPagamento";
            this.cbbFormaPagamento.Size = new System.Drawing.Size(121, 21);
            this.cbbFormaPagamento.TabIndex = 15;
            this.cbbFormaPagamento.SelectedIndexChanged += new System.EventHandler(this.cbbFormaPagamento_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(95, 12);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(31, 13);
            this.label12.TabIndex = 1;
            this.label12.Text = "Total";
            // 
            // tbTotal
            // 
            this.tbTotal.Enabled = false;
            this.tbTotal.Location = new System.Drawing.Point(50, 30);
            this.tbTotal.Name = "tbTotal";
            this.tbTotal.Size = new System.Drawing.Size(121, 20);
            this.tbTotal.TabIndex = 11;
            this.tbTotal.TextChanged += new System.EventHandler(this.tbTotal_TextChanged);
            // 
            // gbEstoque
            // 
            this.gbEstoque.Controls.Add(this.dgEstoque);
            this.gbEstoque.Location = new System.Drawing.Point(9, 3);
            this.gbEstoque.Name = "gbEstoque";
            this.gbEstoque.Size = new System.Drawing.Size(636, 220);
            this.gbEstoque.TabIndex = 8;
            this.gbEstoque.TabStop = false;
            this.gbEstoque.Text = "Produtos no estoque";
            // 
            // dgEstoque
            // 
            this.dgEstoque.AllowUserToAddRows = false;
            this.dgEstoque.AllowUserToDeleteRows = false;
            this.dgEstoque.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEstoque.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgEstoque.Location = new System.Drawing.Point(3, 16);
            this.dgEstoque.Name = "dgEstoque";
            this.dgEstoque.ReadOnly = true;
            this.dgEstoque.Size = new System.Drawing.Size(630, 201);
            this.dgEstoque.TabIndex = 0;
            this.dgEstoque.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgEstoque_CellDoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.lbValorParcela);
            this.groupBox1.Controls.Add(this.cbQtdParcelas);
            this.groupBox1.Controls.Add(this.tbParcela);
            this.groupBox1.Location = new System.Drawing.Point(651, 348);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(318, 151);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Resumo";
            // 
            // tbTotalComDesconto
            // 
            this.tbTotalComDesconto.Enabled = false;
            this.tbTotalComDesconto.Location = new System.Drawing.Point(50, 116);
            this.tbTotalComDesconto.Name = "tbTotalComDesconto";
            this.tbTotalComDesconto.Size = new System.Drawing.Size(121, 20);
            this.tbTotalComDesconto.TabIndex = 13;
            this.tbTotalComDesconto.TextChanged += new System.EventHandler(this.tbTotalComDesconto_TextChanged);
            // 
            // lbTotalDaVenda
            // 
            this.lbTotalDaVenda.AutoSize = true;
            this.lbTotalDaVenda.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalDaVenda.ForeColor = System.Drawing.Color.Red;
            this.lbTotalDaVenda.Location = new System.Drawing.Point(35, 392);
            this.lbTotalDaVenda.Name = "lbTotalDaVenda";
            this.lbTotalDaVenda.Size = new System.Drawing.Size(136, 39);
            this.lbTotalDaVenda.TabIndex = 21;
            this.lbTotalDaVenda.Text = "R$ 0,00";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(52, 361);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 31);
            this.label15.TabIndex = 20;
            this.label15.Text = "TOTAL:";
            // 
            // tbParcela
            // 
            this.tbParcela.Enabled = false;
            this.tbParcela.Location = new System.Drawing.Point(171, 106);
            this.tbParcela.Name = "tbParcela";
            this.tbParcela.Size = new System.Drawing.Size(100, 20);
            this.tbParcela.TabIndex = 1;
            this.tbParcela.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // cbQtdParcelas
            // 
            this.cbQtdParcelas.FormattingEnabled = true;
            this.cbQtdParcelas.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cbQtdParcelas.Location = new System.Drawing.Point(22, 106);
            this.cbQtdParcelas.Name = "cbQtdParcelas";
            this.cbQtdParcelas.Size = new System.Drawing.Size(99, 21);
            this.cbQtdParcelas.TabIndex = 2;
            this.cbQtdParcelas.SelectedIndexChanged += new System.EventHandler(this.cbQtdParcelas_SelectedIndexChanged);
            // 
            // lbValorParcela
            // 
            this.lbValorParcela.AutoSize = true;
            this.lbValorParcela.Location = new System.Drawing.Point(168, 80);
            this.lbValorParcela.Name = "lbValorParcela";
            this.lbValorParcela.Size = new System.Drawing.Size(70, 13);
            this.lbValorParcela.TabIndex = 3;
            this.lbValorParcela.Text = "Valor Parcela";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(20, 80);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(105, 13);
            this.label14.TabIndex = 4;
            this.label14.Text = "Quantidade parcelas";
            // 
            // frmVenda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1229, 504);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbEstoque);
            this.Controls.Add(this.gbPagamento);
            this.Controls.Add(this.gbCliente);
            this.Controls.Add(this.gbProduto);
            this.Controls.Add(this.gbListaProdutos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmVenda";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Venda";
            this.Load += new System.EventHandler(this.frmVenda_Load);
            this.gbListaProdutos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgListaDeProdutos)).EndInit();
            this.gbProduto.ResumeLayout(false);
            this.gbProduto.PerformLayout();
            this.gbCliente.ResumeLayout(false);
            this.gbCliente.PerformLayout();
            this.gbPagamento.ResumeLayout(false);
            this.gbPagamento.PerformLayout();
            this.gbEstoque.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgEstoque)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbListaProdutos;
        private System.Windows.Forms.DataGridView dgListaDeProdutos;
        private System.Windows.Forms.GroupBox gbProduto;
        private System.Windows.Forms.TextBox tbQuantidade;
        private System.Windows.Forms.TextBox tbDescricao;
        private System.Windows.Forms.TextBox tbCodigoBarras;
        private System.Windows.Forms.Button btAddCarrinho;
        private System.Windows.Forms.Button brBuscarProduto;
        private System.Windows.Forms.TextBox tbValorTotalProduto;
        private System.Windows.Forms.GroupBox gbCliente;
        private System.Windows.Forms.TextBox tbCPFCNPJ;
        private System.Windows.Forms.TextBox tbNomeCliente;
        private System.Windows.Forms.Button btExcluiItensVenda;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btIdentificar;
        private System.Windows.Forms.Button btRegistrar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.MaskedTextBox tbPrecoUnitario;
        private System.Windows.Forms.GroupBox gbPagamento;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbDesconto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbbFormaPagamento;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbTotal;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbVendedor;
        private System.Windows.Forms.RichTextBox rtbObs;
        private System.Windows.Forms.Button btFinalizar;
        private System.Windows.Forms.GroupBox gbEstoque;
        private System.Windows.Forms.DataGridView dgEstoque;
        private System.Windows.Forms.Label lbTotal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btAddItens;
        private System.Windows.Forms.TextBox tbTotalComDesconto;
        private System.Windows.Forms.Label lbTotalDaVenda;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbQtdParcelas;
        private System.Windows.Forms.TextBox tbParcela;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbValorParcela;
    }
}