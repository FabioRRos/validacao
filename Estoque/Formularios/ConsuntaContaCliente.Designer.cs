namespace Estoque.Formularios
{
    partial class frmCaderneta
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaderneta));
            this.dgvListaCaderneta = new System.Windows.Forms.DataGridView();
            this.gbboxCaderneta = new System.Windows.Forms.GroupBox();
            this.gpbPesquisa = new System.Windows.Forms.GroupBox();
            this.mtbClienteCaderneta = new System.Windows.Forms.MaskedTextBox();
            this.lbIdentificacaoCliente = new System.Windows.Forms.Label();
            this.BtLimpar = new System.Windows.Forms.Button();
            this.btBuscar = new System.Windows.Forms.Button();
            this.cbID = new System.Windows.Forms.CheckBox();
            this.cbNome = new System.Windows.Forms.CheckBox();
            this.cbCPF = new System.Windows.Forms.CheckBox();
            this.tbMovimentacaoCleinte = new System.Windows.Forms.TabControl();
            this.tpStatusDivida = new System.Windows.Forms.TabPage();
            this.gbVendasCliente = new System.Windows.Forms.GroupBox();
            this.dgMovimentacao = new System.Windows.Forms.DataGridView();
            this.btCancelarResumo = new System.Windows.Forms.Button();
            this.gbItensVendaSelecionada = new System.Windows.Forms.GroupBox();
            this.dgItensDaVenda = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.tbSomaDivida = new System.Windows.Forms.TextBox();
            this.tpAtualizacaiCliente = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.cbFormaPagamento = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbVendedor = new System.Windows.Forms.ComboBox();
            this.btSalvar = new System.Windows.Forms.Button();
            this.btCancelar = new System.Windows.Forms.Button();
            this.btPagamento = new System.Windows.Forms.Button();
            this.gbMovimentacao = new System.Windows.Forms.GroupBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.tbdivitaResultante = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbValorPagamento = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbSomaDividaB = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgClientesCadeneta = new System.Windows.Forms.DataGridView();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaCaderneta)).BeginInit();
            this.gbboxCaderneta.SuspendLayout();
            this.gpbPesquisa.SuspendLayout();
            this.tbMovimentacaoCleinte.SuspendLayout();
            this.tpStatusDivida.SuspendLayout();
            this.gbVendasCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMovimentacao)).BeginInit();
            this.gbItensVendaSelecionada.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgItensDaVenda)).BeginInit();
            this.tpAtualizacaiCliente.SuspendLayout();
            this.gbMovimentacao.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgClientesCadeneta)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListaCaderneta
            // 
            this.dgvListaCaderneta.AllowUserToAddRows = false;
            this.dgvListaCaderneta.AllowUserToDeleteRows = false;
            this.dgvListaCaderneta.AllowUserToOrderColumns = true;
            this.dgvListaCaderneta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListaCaderneta.Location = new System.Drawing.Point(3, 375);
            this.dgvListaCaderneta.Name = "dgvListaCaderneta";
            this.dgvListaCaderneta.ReadOnly = true;
            this.dgvListaCaderneta.Size = new System.Drawing.Size(1128, 239);
            this.dgvListaCaderneta.TabIndex = 0;
            this.dgvListaCaderneta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListaCaderneta_CellContentClick);
            // 
            // gbboxCaderneta
            // 
            this.gbboxCaderneta.Controls.Add(this.gpbPesquisa);
            this.gbboxCaderneta.Controls.Add(this.tbMovimentacaoCleinte);
            this.gbboxCaderneta.Controls.Add(this.groupBox1);
            this.gbboxCaderneta.Location = new System.Drawing.Point(3, 34);
            this.gbboxCaderneta.Name = "gbboxCaderneta";
            this.gbboxCaderneta.Size = new System.Drawing.Size(1128, 331);
            this.gbboxCaderneta.TabIndex = 1;
            this.gbboxCaderneta.TabStop = false;
            this.gbboxCaderneta.Text = "Cliente";
            // 
            // gpbPesquisa
            // 
            this.gpbPesquisa.Controls.Add(this.textBox1);
            this.gpbPesquisa.Controls.Add(this.mtbClienteCaderneta);
            this.gpbPesquisa.Controls.Add(this.lbIdentificacaoCliente);
            this.gpbPesquisa.Controls.Add(this.BtLimpar);
            this.gpbPesquisa.Controls.Add(this.btBuscar);
            this.gpbPesquisa.Controls.Add(this.cbID);
            this.gpbPesquisa.Controls.Add(this.cbNome);
            this.gpbPesquisa.Controls.Add(this.cbCPF);
            this.gpbPesquisa.Location = new System.Drawing.Point(6, 31);
            this.gpbPesquisa.Name = "gpbPesquisa";
            this.gpbPesquisa.Size = new System.Drawing.Size(200, 279);
            this.gpbPesquisa.TabIndex = 10;
            this.gpbPesquisa.TabStop = false;
            this.gpbPesquisa.Text = "Pesquisa";
            // 
            // mtbClienteCaderneta
            // 
            this.mtbClienteCaderneta.Location = new System.Drawing.Point(28, 98);
            this.mtbClienteCaderneta.Mask = "000.000.000-00";
            this.mtbClienteCaderneta.Name = "mtbClienteCaderneta";
            this.mtbClienteCaderneta.Size = new System.Drawing.Size(152, 20);
            this.mtbClienteCaderneta.TabIndex = 16;
            this.mtbClienteCaderneta.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbClienteCaderneta_MaskInputRejected);
            // 
            // lbIdentificacaoCliente
            // 
            this.lbIdentificacaoCliente.AutoSize = true;
            this.lbIdentificacaoCliente.Location = new System.Drawing.Point(24, 74);
            this.lbIdentificacaoCliente.Name = "lbIdentificacaoCliente";
            this.lbIdentificacaoCliente.Size = new System.Drawing.Size(76, 13);
            this.lbIdentificacaoCliente.TabIndex = 15;
            this.lbIdentificacaoCliente.Text = "CPF do cliente";
            // 
            // BtLimpar
            // 
            this.BtLimpar.Location = new System.Drawing.Point(89, 181);
            this.BtLimpar.Name = "BtLimpar";
            this.BtLimpar.Size = new System.Drawing.Size(91, 23);
            this.BtLimpar.TabIndex = 14;
            this.BtLimpar.Text = "Limpar";
            this.BtLimpar.UseVisualStyleBackColor = true;
            this.BtLimpar.Click += new System.EventHandler(this.BtLimpar_Click);
            // 
            // btBuscar
            // 
            this.btBuscar.Location = new System.Drawing.Point(89, 135);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(91, 23);
            this.btBuscar.TabIndex = 13;
            this.btBuscar.Text = "Buscar";
            this.btBuscar.UseVisualStyleBackColor = true;
            this.btBuscar.Click += new System.EventHandler(this.btBuscar_Click);
            // 
            // cbID
            // 
            this.cbID.AutoSize = true;
            this.cbID.Location = new System.Drawing.Point(21, 185);
            this.cbID.Name = "cbID";
            this.cbID.Size = new System.Drawing.Size(37, 17);
            this.cbID.TabIndex = 12;
            this.cbID.Text = "ID";
            this.cbID.UseVisualStyleBackColor = true;
            this.cbID.CheckedChanged += new System.EventHandler(this.cbID_CheckedChanged_1);
            // 
            // cbNome
            // 
            this.cbNome.AutoSize = true;
            this.cbNome.Location = new System.Drawing.Point(21, 158);
            this.cbNome.Name = "cbNome";
            this.cbNome.Size = new System.Drawing.Size(54, 17);
            this.cbNome.TabIndex = 11;
            this.cbNome.Text = "Nome";
            this.cbNome.UseVisualStyleBackColor = true;
            this.cbNome.CheckedChanged += new System.EventHandler(this.cbNome_CheckedChanged_1);
            // 
            // cbCPF
            // 
            this.cbCPF.AutoSize = true;
            this.cbCPF.Checked = true;
            this.cbCPF.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCPF.Location = new System.Drawing.Point(21, 135);
            this.cbCPF.Name = "cbCPF";
            this.cbCPF.Size = new System.Drawing.Size(46, 17);
            this.cbCPF.TabIndex = 10;
            this.cbCPF.Text = "CPF";
            this.cbCPF.UseVisualStyleBackColor = true;
            this.cbCPF.CheckedChanged += new System.EventHandler(this.cbCPF_CheckedChanged_1);
            // 
            // tbMovimentacaoCleinte
            // 
            this.tbMovimentacaoCleinte.Controls.Add(this.tpStatusDivida);
            this.tbMovimentacaoCleinte.Controls.Add(this.tpAtualizacaiCliente);
            this.tbMovimentacaoCleinte.Enabled = false;
            this.tbMovimentacaoCleinte.Location = new System.Drawing.Point(207, 9);
            this.tbMovimentacaoCleinte.Name = "tbMovimentacaoCleinte";
            this.tbMovimentacaoCleinte.SelectedIndex = 0;
            this.tbMovimentacaoCleinte.Size = new System.Drawing.Size(507, 301);
            this.tbMovimentacaoCleinte.TabIndex = 8;
            // 
            // tpStatusDivida
            // 
            this.tpStatusDivida.Controls.Add(this.gbVendasCliente);
            this.tpStatusDivida.Controls.Add(this.btCancelarResumo);
            this.tpStatusDivida.Controls.Add(this.gbItensVendaSelecionada);
            this.tpStatusDivida.Controls.Add(this.label1);
            this.tpStatusDivida.Controls.Add(this.tbSomaDivida);
            this.tpStatusDivida.Location = new System.Drawing.Point(4, 22);
            this.tpStatusDivida.Name = "tpStatusDivida";
            this.tpStatusDivida.Padding = new System.Windows.Forms.Padding(3);
            this.tpStatusDivida.Size = new System.Drawing.Size(499, 275);
            this.tpStatusDivida.TabIndex = 0;
            this.tpStatusDivida.Text = "Resumo financeiro";
            this.tpStatusDivida.UseVisualStyleBackColor = true;
            // 
            // gbVendasCliente
            // 
            this.gbVendasCliente.Controls.Add(this.dgMovimentacao);
            this.gbVendasCliente.Location = new System.Drawing.Point(17, 93);
            this.gbVendasCliente.Name = "gbVendasCliente";
            this.gbVendasCliente.Size = new System.Drawing.Size(248, 144);
            this.gbVendasCliente.TabIndex = 4;
            this.gbVendasCliente.TabStop = false;
            this.gbVendasCliente.Text = "Movimentação";
            // 
            // dgMovimentacao
            // 
            this.dgMovimentacao.AllowUserToAddRows = false;
            this.dgMovimentacao.AllowUserToDeleteRows = false;
            this.dgMovimentacao.AllowUserToOrderColumns = true;
            this.dgMovimentacao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMovimentacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgMovimentacao.Location = new System.Drawing.Point(3, 16);
            this.dgMovimentacao.Name = "dgMovimentacao";
            this.dgMovimentacao.ReadOnly = true;
            this.dgMovimentacao.Size = new System.Drawing.Size(242, 125);
            this.dgMovimentacao.TabIndex = 0;
            this.dgMovimentacao.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgMovimentacao_CellContentClick);
            this.dgMovimentacao.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgMovimentacao_CellDoubleClick);
            // 
            // btCancelarResumo
            // 
            this.btCancelarResumo.Location = new System.Drawing.Point(43, 246);
            this.btCancelarResumo.Name = "btCancelarResumo";
            this.btCancelarResumo.Size = new System.Drawing.Size(99, 23);
            this.btCancelarResumo.TabIndex = 3;
            this.btCancelarResumo.Text = "Cancelar";
            this.btCancelarResumo.UseVisualStyleBackColor = true;
            this.btCancelarResumo.Click += new System.EventHandler(this.btCancelarResumo_Click);
            // 
            // gbItensVendaSelecionada
            // 
            this.gbItensVendaSelecionada.Controls.Add(this.dgItensDaVenda);
            this.gbItensVendaSelecionada.Location = new System.Drawing.Point(282, 36);
            this.gbItensVendaSelecionada.Name = "gbItensVendaSelecionada";
            this.gbItensVendaSelecionada.Size = new System.Drawing.Size(200, 201);
            this.gbItensVendaSelecionada.TabIndex = 2;
            this.gbItensVendaSelecionada.TabStop = false;
            this.gbItensVendaSelecionada.Text = "Itens da venda";
            // 
            // dgItensDaVenda
            // 
            this.dgItensDaVenda.AllowUserToAddRows = false;
            this.dgItensDaVenda.AllowUserToDeleteRows = false;
            this.dgItensDaVenda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItensDaVenda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgItensDaVenda.Location = new System.Drawing.Point(3, 16);
            this.dgItensDaVenda.Name = "dgItensDaVenda";
            this.dgItensDaVenda.ReadOnly = true;
            this.dgItensDaVenda.Size = new System.Drawing.Size(194, 182);
            this.dgItensDaVenda.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Saldo devedor";
            // 
            // tbSomaDivida
            // 
            this.tbSomaDivida.Enabled = false;
            this.tbSomaDivida.Location = new System.Drawing.Point(33, 52);
            this.tbSomaDivida.Name = "tbSomaDivida";
            this.tbSomaDivida.Size = new System.Drawing.Size(128, 20);
            this.tbSomaDivida.TabIndex = 0;
            this.tbSomaDivida.TextChanged += new System.EventHandler(this.tbSomaDivida_TextChanged);
            // 
            // tpAtualizacaiCliente
            // 
            this.tpAtualizacaiCliente.Controls.Add(this.label5);
            this.tpAtualizacaiCliente.Controls.Add(this.cbFormaPagamento);
            this.tpAtualizacaiCliente.Controls.Add(this.label13);
            this.tpAtualizacaiCliente.Controls.Add(this.cmbVendedor);
            this.tpAtualizacaiCliente.Controls.Add(this.btSalvar);
            this.tpAtualizacaiCliente.Controls.Add(this.btCancelar);
            this.tpAtualizacaiCliente.Controls.Add(this.btPagamento);
            this.tpAtualizacaiCliente.Controls.Add(this.gbMovimentacao);
            this.tpAtualizacaiCliente.Cursor = System.Windows.Forms.Cursors.Default;
            this.tpAtualizacaiCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpAtualizacaiCliente.Location = new System.Drawing.Point(4, 22);
            this.tpAtualizacaiCliente.Name = "tpAtualizacaiCliente";
            this.tpAtualizacaiCliente.Padding = new System.Windows.Forms.Padding(3);
            this.tpAtualizacaiCliente.Size = new System.Drawing.Size(499, 275);
            this.tpAtualizacaiCliente.TabIndex = 1;
            this.tpAtualizacaiCliente.Text = "Movimentação do Cliente";
            this.tpAtualizacaiCliente.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(298, 159);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Forma de pagamento";
            // 
            // cbFormaPagamento
            // 
            this.cbFormaPagamento.FormattingEnabled = true;
            this.cbFormaPagamento.Items.AddRange(new object[] {
            "Débito",
            "Crédito",
            "Pix",
            "Dinheiro",
            "Cheque"});
            this.cbFormaPagamento.Location = new System.Drawing.Point(291, 185);
            this.cbFormaPagamento.Name = "cbFormaPagamento";
            this.cbFormaPagamento.Size = new System.Drawing.Size(121, 21);
            this.cbFormaPagamento.TabIndex = 13;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(325, 111);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 13);
            this.label13.TabIndex = 12;
            this.label13.Text = "Vendedor";
            // 
            // cmbVendedor
            // 
            this.cmbVendedor.FormattingEnabled = true;
            this.cmbVendedor.Location = new System.Drawing.Point(291, 129);
            this.cmbVendedor.Name = "cmbVendedor";
            this.cmbVendedor.Size = new System.Drawing.Size(121, 21);
            this.cmbVendedor.TabIndex = 11;
            // 
            // btSalvar
            // 
            this.btSalvar.Enabled = false;
            this.btSalvar.Location = new System.Drawing.Point(302, 230);
            this.btSalvar.Name = "btSalvar";
            this.btSalvar.Size = new System.Drawing.Size(99, 23);
            this.btSalvar.TabIndex = 3;
            this.btSalvar.Text = "Salvar";
            this.btSalvar.UseVisualStyleBackColor = true;
            this.btSalvar.Click += new System.EventHandler(this.btSalvar_Click);
            // 
            // btCancelar
            // 
            this.btCancelar.Location = new System.Drawing.Point(302, 74);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(99, 23);
            this.btCancelar.TabIndex = 2;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // btPagamento
            // 
            this.btPagamento.Location = new System.Drawing.Point(302, 36);
            this.btPagamento.Name = "btPagamento";
            this.btPagamento.Size = new System.Drawing.Size(99, 23);
            this.btPagamento.TabIndex = 0;
            this.btPagamento.Text = "Novo Pagamento";
            this.btPagamento.UseVisualStyleBackColor = true;
            this.btPagamento.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // gbMovimentacao
            // 
            this.gbMovimentacao.Controls.Add(this.btnCalcular);
            this.gbMovimentacao.Controls.Add(this.tbdivitaResultante);
            this.gbMovimentacao.Controls.Add(this.label4);
            this.gbMovimentacao.Controls.Add(this.tbValorPagamento);
            this.gbMovimentacao.Controls.Add(this.label3);
            this.gbMovimentacao.Controls.Add(this.label2);
            this.gbMovimentacao.Controls.Add(this.tbSomaDividaB);
            this.gbMovimentacao.Location = new System.Drawing.Point(15, 6);
            this.gbMovimentacao.Name = "gbMovimentacao";
            this.gbMovimentacao.Size = new System.Drawing.Size(186, 261);
            this.gbMovimentacao.TabIndex = 1;
            this.gbMovimentacao.TabStop = false;
            this.gbMovimentacao.Text = "Pagamento";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Enabled = false;
            this.btnCalcular.Location = new System.Drawing.Point(31, 208);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 8;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // tbdivitaResultante
            // 
            this.tbdivitaResultante.Enabled = false;
            this.tbdivitaResultante.Location = new System.Drawing.Point(18, 160);
            this.tbdivitaResultante.Name = "tbdivitaResultante";
            this.tbdivitaResultante.Size = new System.Drawing.Size(128, 20);
            this.tbdivitaResultante.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Saldo dívida restante";
            // 
            // tbValorPagamento
            // 
            this.tbValorPagamento.Enabled = false;
            this.tbValorPagamento.Location = new System.Drawing.Point(18, 103);
            this.tbValorPagamento.Name = "tbValorPagamento";
            this.tbValorPagamento.Size = new System.Drawing.Size(128, 20);
            this.tbValorPagamento.TabIndex = 5;
            this.tbValorPagamento.TextChanged += new System.EventHandler(this.tbValorPagamento_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Valor de pagamento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Saldo devedor";
            // 
            // tbSomaDividaB
            // 
            this.tbSomaDividaB.Enabled = false;
            this.tbSomaDividaB.Location = new System.Drawing.Point(18, 46);
            this.tbSomaDividaB.Name = "tbSomaDividaB";
            this.tbSomaDividaB.Size = new System.Drawing.Size(128, 20);
            this.tbSomaDividaB.TabIndex = 2;
            this.tbSomaDividaB.TextChanged += new System.EventHandler(this.tbSomaDividaB_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgClientesCadeneta);
            this.groupBox1.Location = new System.Drawing.Point(732, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 259);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Clientes na caderneta";
            // 
            // dgClientesCadeneta
            // 
            this.dgClientesCadeneta.AllowUserToAddRows = false;
            this.dgClientesCadeneta.AllowUserToDeleteRows = false;
            this.dgClientesCadeneta.AllowUserToOrderColumns = true;
            this.dgClientesCadeneta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgClientesCadeneta.Location = new System.Drawing.Point(0, 22);
            this.dgClientesCadeneta.Name = "dgClientesCadeneta";
            this.dgClientesCadeneta.ReadOnly = true;
            this.dgClientesCadeneta.Size = new System.Drawing.Size(378, 237);
            this.dgClientesCadeneta.TabIndex = 0;
            this.dgClientesCadeneta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgClientesCadeneta_CellContentClick);
            this.dgClientesCadeneta.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgClientesCadeneta_CellDoubleClick);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(23, 237);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 17;
            // 
            // frmCaderneta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 617);
            this.Controls.Add(this.gbboxCaderneta);
            this.Controls.Add(this.dgvListaCaderneta);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCaderneta";
            this.Text = " Caderneta";
            this.Load += new System.EventHandler(this.frmCaderneta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListaCaderneta)).EndInit();
            this.gbboxCaderneta.ResumeLayout(false);
            this.gpbPesquisa.ResumeLayout(false);
            this.gpbPesquisa.PerformLayout();
            this.tbMovimentacaoCleinte.ResumeLayout(false);
            this.tpStatusDivida.ResumeLayout(false);
            this.tpStatusDivida.PerformLayout();
            this.gbVendasCliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgMovimentacao)).EndInit();
            this.gbItensVendaSelecionada.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgItensDaVenda)).EndInit();
            this.tpAtualizacaiCliente.ResumeLayout(false);
            this.tpAtualizacaiCliente.PerformLayout();
            this.gbMovimentacao.ResumeLayout(false);
            this.gbMovimentacao.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgClientesCadeneta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListaCaderneta;
        private System.Windows.Forms.GroupBox gbboxCaderneta;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgClientesCadeneta;
        private System.Windows.Forms.TabControl tbMovimentacaoCleinte;
        private System.Windows.Forms.TabPage tpStatusDivida;
        private System.Windows.Forms.TextBox tbSomaDivida;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbItensVendaSelecionada;
        private System.Windows.Forms.TabPage tpAtualizacaiCliente;
        private System.Windows.Forms.Button btSalvar;
        private System.Windows.Forms.Button btCancelar;
        private System.Windows.Forms.Button btPagamento;
        private System.Windows.Forms.GroupBox gbMovimentacao;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.TextBox tbdivitaResultante;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbValorPagamento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbSomaDividaB;
        private System.Windows.Forms.GroupBox gpbPesquisa;
        private System.Windows.Forms.MaskedTextBox mtbClienteCaderneta;
        private System.Windows.Forms.Label lbIdentificacaoCliente;
        private System.Windows.Forms.Button BtLimpar;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.CheckBox cbID;
        private System.Windows.Forms.CheckBox cbNome;
        private System.Windows.Forms.CheckBox cbCPF;
        private System.Windows.Forms.Button btCancelarResumo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbVendedor;
        private System.Windows.Forms.GroupBox gbVendasCliente;
        private System.Windows.Forms.DataGridView dgItensDaVenda;
        private System.Windows.Forms.DataGridView dgMovimentacao;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbFormaPagamento;
        private System.Windows.Forms.TextBox textBox1;
    }
}