namespace Estoque.Formularios
{
    partial class frmRelatorioVendas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRelatorioVendas));
            this.bgVendasRelatorio = new System.Windows.Forms.GroupBox();
            this.dgRelatorioVendas = new System.Windows.Forms.DataGridView();
            this.gbcolunas = new System.Windows.Forms.GroupBox();
            this.cbObs = new System.Windows.Forms.CheckBox();
            this.cbFormaPagamento = new System.Windows.Forms.CheckBox();
            this.cbVendedor = new System.Windows.Forms.CheckBox();
            this.cbData = new System.Windows.Forms.CheckBox();
            this.cbTotalComDesconto = new System.Windows.Forms.CheckBox();
            this.cbDesconto = new System.Windows.Forms.CheckBox();
            this.cbValorVenda = new System.Windows.Forms.CheckBox();
            this.cbCliente = new System.Windows.Forms.CheckBox();
            this.gbFiltro = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboxVendedor = new System.Windows.Forms.ComboBox();
            this.btLimpar = new System.Windows.Forms.Button();
            this.cbCaderneta = new System.Windows.Forms.CheckBox();
            this.cbCheque = new System.Windows.Forms.CheckBox();
            this.cbDinheiro = new System.Windows.Forms.CheckBox();
            this.cbPix = new System.Windows.Forms.CheckBox();
            this.cbCredito = new System.Windows.Forms.CheckBox();
            this.cbDebito = new System.Windows.Forms.CheckBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.mtbDataFinal = new System.Windows.Forms.MaskedTextBox();
            this.mtbDataInicio = new System.Windows.Forms.MaskedTextBox();
            this.gbMetricas = new System.Windows.Forms.GroupBox();
            this.lbVendedor = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbTotalVenda = new System.Windows.Forms.Label();
            this.lbDinheiro = new System.Windows.Forms.Label();
            this.lbCaderneta = new System.Windows.Forms.Label();
            this.lbDebito = new System.Windows.Forms.Label();
            this.lbCredito = new System.Windows.Forms.Label();
            this.lbPix = new System.Windows.Forms.Label();
            this.lbCheque = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.bgVendasRelatorio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgRelatorioVendas)).BeginInit();
            this.gbcolunas.SuspendLayout();
            this.gbFiltro.SuspendLayout();
            this.gbMetricas.SuspendLayout();
            this.SuspendLayout();
            // 
            // bgVendasRelatorio
            // 
            this.bgVendasRelatorio.Controls.Add(this.dgRelatorioVendas);
            this.bgVendasRelatorio.Location = new System.Drawing.Point(2, 157);
            this.bgVendasRelatorio.Name = "bgVendasRelatorio";
            this.bgVendasRelatorio.Size = new System.Drawing.Size(1198, 369);
            this.bgVendasRelatorio.TabIndex = 0;
            this.bgVendasRelatorio.TabStop = false;
            this.bgVendasRelatorio.Text = "Vendas";
            // 
            // dgRelatorioVendas
            // 
            this.dgRelatorioVendas.AllowUserToAddRows = false;
            this.dgRelatorioVendas.AllowUserToDeleteRows = false;
            this.dgRelatorioVendas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgRelatorioVendas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgRelatorioVendas.Location = new System.Drawing.Point(3, 16);
            this.dgRelatorioVendas.Name = "dgRelatorioVendas";
            this.dgRelatorioVendas.ReadOnly = true;
            this.dgRelatorioVendas.Size = new System.Drawing.Size(1192, 350);
            this.dgRelatorioVendas.TabIndex = 0;
            // 
            // gbcolunas
            // 
            this.gbcolunas.Controls.Add(this.cbObs);
            this.gbcolunas.Controls.Add(this.cbFormaPagamento);
            this.gbcolunas.Controls.Add(this.cbVendedor);
            this.gbcolunas.Controls.Add(this.cbData);
            this.gbcolunas.Controls.Add(this.cbTotalComDesconto);
            this.gbcolunas.Controls.Add(this.cbDesconto);
            this.gbcolunas.Controls.Add(this.cbValorVenda);
            this.gbcolunas.Controls.Add(this.cbCliente);
            this.gbcolunas.Location = new System.Drawing.Point(908, 12);
            this.gbcolunas.Name = "gbcolunas";
            this.gbcolunas.Size = new System.Drawing.Size(284, 137);
            this.gbcolunas.TabIndex = 1;
            this.gbcolunas.TabStop = false;
            this.gbcolunas.Text = "Colunas";
            // 
            // cbObs
            // 
            this.cbObs.AutoSize = true;
            this.cbObs.Checked = true;
            this.cbObs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbObs.Location = new System.Drawing.Point(143, 102);
            this.cbObs.Name = "cbObs";
            this.cbObs.Size = new System.Drawing.Size(84, 17);
            this.cbObs.TabIndex = 7;
            this.cbObs.Text = "Observação";
            this.cbObs.UseVisualStyleBackColor = true;
            this.cbObs.CheckedChanged += new System.EventHandler(this.cbObs_CheckedChanged);
            // 
            // cbFormaPagamento
            // 
            this.cbFormaPagamento.AutoSize = true;
            this.cbFormaPagamento.Checked = true;
            this.cbFormaPagamento.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbFormaPagamento.Location = new System.Drawing.Point(143, 79);
            this.cbFormaPagamento.Name = "cbFormaPagamento";
            this.cbFormaPagamento.Size = new System.Drawing.Size(126, 17);
            this.cbFormaPagamento.TabIndex = 6;
            this.cbFormaPagamento.Text = "Forma de pagamento";
            this.cbFormaPagamento.UseVisualStyleBackColor = true;
            this.cbFormaPagamento.CheckedChanged += new System.EventHandler(this.cbFormaPagamento_CheckedChanged);
            // 
            // cbVendedor
            // 
            this.cbVendedor.AutoSize = true;
            this.cbVendedor.Checked = true;
            this.cbVendedor.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbVendedor.Location = new System.Drawing.Point(143, 56);
            this.cbVendedor.Name = "cbVendedor";
            this.cbVendedor.Size = new System.Drawing.Size(72, 17);
            this.cbVendedor.TabIndex = 5;
            this.cbVendedor.Text = "Vendedor";
            this.cbVendedor.UseVisualStyleBackColor = true;
            this.cbVendedor.CheckedChanged += new System.EventHandler(this.cbVendedor_CheckedChanged);
            // 
            // cbData
            // 
            this.cbData.AutoSize = true;
            this.cbData.Checked = true;
            this.cbData.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbData.Location = new System.Drawing.Point(143, 33);
            this.cbData.Name = "cbData";
            this.cbData.Size = new System.Drawing.Size(49, 17);
            this.cbData.TabIndex = 4;
            this.cbData.Text = "Data";
            this.cbData.UseVisualStyleBackColor = true;
            this.cbData.CheckedChanged += new System.EventHandler(this.cbData_CheckedChanged);
            // 
            // cbTotalComDesconto
            // 
            this.cbTotalComDesconto.AutoSize = true;
            this.cbTotalComDesconto.Checked = true;
            this.cbTotalComDesconto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbTotalComDesconto.Location = new System.Drawing.Point(15, 102);
            this.cbTotalComDesconto.Name = "cbTotalComDesconto";
            this.cbTotalComDesconto.Size = new System.Drawing.Size(73, 17);
            this.cbTotalComDesconto.TabIndex = 3;
            this.cbTotalComDesconto.Text = "Valor total";
            this.cbTotalComDesconto.UseVisualStyleBackColor = true;
            this.cbTotalComDesconto.CheckedChanged += new System.EventHandler(this.cbTotalComDesconto_CheckedChanged);
            // 
            // cbDesconto
            // 
            this.cbDesconto.AutoSize = true;
            this.cbDesconto.Checked = true;
            this.cbDesconto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbDesconto.Location = new System.Drawing.Point(15, 79);
            this.cbDesconto.Name = "cbDesconto";
            this.cbDesconto.Size = new System.Drawing.Size(72, 17);
            this.cbDesconto.TabIndex = 2;
            this.cbDesconto.Text = "Desconto";
            this.cbDesconto.UseVisualStyleBackColor = true;
            this.cbDesconto.CheckedChanged += new System.EventHandler(this.cbDesconto_CheckedChanged);
            // 
            // cbValorVenda
            // 
            this.cbValorVenda.AutoSize = true;
            this.cbValorVenda.Checked = true;
            this.cbValorVenda.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbValorVenda.Location = new System.Drawing.Point(15, 56);
            this.cbValorVenda.Name = "cbValorVenda";
            this.cbValorVenda.Size = new System.Drawing.Size(83, 17);
            this.cbValorVenda.TabIndex = 1;
            this.cbValorVenda.Text = "Valor venda";
            this.cbValorVenda.UseVisualStyleBackColor = true;
            this.cbValorVenda.CheckedChanged += new System.EventHandler(this.cbValorVenda_CheckedChanged);
            // 
            // cbCliente
            // 
            this.cbCliente.AutoSize = true;
            this.cbCliente.Checked = true;
            this.cbCliente.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCliente.Location = new System.Drawing.Point(15, 33);
            this.cbCliente.Name = "cbCliente";
            this.cbCliente.Size = new System.Drawing.Size(58, 17);
            this.cbCliente.TabIndex = 0;
            this.cbCliente.Text = "Cliente";
            this.cbCliente.UseVisualStyleBackColor = true;
            this.cbCliente.CheckedChanged += new System.EventHandler(this.cbCliente_CheckedChanged);
            // 
            // gbFiltro
            // 
            this.gbFiltro.Controls.Add(this.label3);
            this.gbFiltro.Controls.Add(this.cboxVendedor);
            this.gbFiltro.Controls.Add(this.btLimpar);
            this.gbFiltro.Controls.Add(this.cbCaderneta);
            this.gbFiltro.Controls.Add(this.cbCheque);
            this.gbFiltro.Controls.Add(this.cbDinheiro);
            this.gbFiltro.Controls.Add(this.cbPix);
            this.gbFiltro.Controls.Add(this.cbCredito);
            this.gbFiltro.Controls.Add(this.cbDebito);
            this.gbFiltro.Controls.Add(this.btnBuscar);
            this.gbFiltro.Controls.Add(this.label2);
            this.gbFiltro.Controls.Add(this.label1);
            this.gbFiltro.Controls.Add(this.mtbDataFinal);
            this.gbFiltro.Controls.Add(this.mtbDataInicio);
            this.gbFiltro.Location = new System.Drawing.Point(12, 12);
            this.gbFiltro.Name = "gbFiltro";
            this.gbFiltro.Size = new System.Drawing.Size(378, 137);
            this.gbFiltro.TabIndex = 2;
            this.gbFiltro.TabStop = false;
            this.gbFiltro.Text = "Filtros";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Vendedor";
            // 
            // cboxVendedor
            // 
            this.cboxVendedor.FormattingEnabled = true;
            this.cboxVendedor.Items.AddRange(new object[] {
            "Todos",
            "FabioRos",
            "AlineUlian"});
            this.cboxVendedor.Location = new System.Drawing.Point(42, 108);
            this.cboxVendedor.Name = "cboxVendedor";
            this.cboxVendedor.Size = new System.Drawing.Size(100, 21);
            this.cboxVendedor.TabIndex = 12;
            // 
            // btLimpar
            // 
            this.btLimpar.Location = new System.Drawing.Point(173, 105);
            this.btLimpar.Name = "btLimpar";
            this.btLimpar.Size = new System.Drawing.Size(75, 23);
            this.btLimpar.TabIndex = 11;
            this.btLimpar.Text = "Limpar";
            this.btLimpar.UseVisualStyleBackColor = true;
            // 
            // cbCaderneta
            // 
            this.cbCaderneta.AutoSize = true;
            this.cbCaderneta.Checked = true;
            this.cbCaderneta.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCaderneta.Location = new System.Drawing.Point(274, 91);
            this.cbCaderneta.Name = "cbCaderneta";
            this.cbCaderneta.Size = new System.Drawing.Size(75, 17);
            this.cbCaderneta.TabIndex = 10;
            this.cbCaderneta.Text = "Caderneta";
            this.cbCaderneta.UseVisualStyleBackColor = true;
            this.cbCaderneta.Visible = false;
            // 
            // cbCheque
            // 
            this.cbCheque.AutoSize = true;
            this.cbCheque.Checked = true;
            this.cbCheque.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCheque.Location = new System.Drawing.Point(274, 111);
            this.cbCheque.Name = "cbCheque";
            this.cbCheque.Size = new System.Drawing.Size(63, 17);
            this.cbCheque.TabIndex = 9;
            this.cbCheque.Text = "Cheque";
            this.cbCheque.UseVisualStyleBackColor = true;
            this.cbCheque.Visible = false;
            // 
            // cbDinheiro
            // 
            this.cbDinheiro.AutoSize = true;
            this.cbDinheiro.Checked = true;
            this.cbDinheiro.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbDinheiro.Location = new System.Drawing.Point(274, 71);
            this.cbDinheiro.Name = "cbDinheiro";
            this.cbDinheiro.Size = new System.Drawing.Size(65, 17);
            this.cbDinheiro.TabIndex = 8;
            this.cbDinheiro.Text = "Dinheiro";
            this.cbDinheiro.UseVisualStyleBackColor = true;
            this.cbDinheiro.Visible = false;
            // 
            // cbPix
            // 
            this.cbPix.AutoSize = true;
            this.cbPix.Checked = true;
            this.cbPix.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbPix.Location = new System.Drawing.Point(274, 51);
            this.cbPix.Name = "cbPix";
            this.cbPix.Size = new System.Drawing.Size(40, 17);
            this.cbPix.TabIndex = 7;
            this.cbPix.Text = "Pix";
            this.cbPix.UseVisualStyleBackColor = true;
            this.cbPix.Visible = false;
            // 
            // cbCredito
            // 
            this.cbCredito.AutoSize = true;
            this.cbCredito.Checked = true;
            this.cbCredito.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbCredito.Location = new System.Drawing.Point(274, 31);
            this.cbCredito.Name = "cbCredito";
            this.cbCredito.Size = new System.Drawing.Size(59, 17);
            this.cbCredito.TabIndex = 6;
            this.cbCredito.Text = "Credito";
            this.cbCredito.UseVisualStyleBackColor = true;
            this.cbCredito.Visible = false;
            // 
            // cbDebito
            // 
            this.cbDebito.AutoSize = true;
            this.cbDebito.Checked = true;
            this.cbDebito.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbDebito.Location = new System.Drawing.Point(274, 11);
            this.cbDebito.Name = "cbDebito";
            this.cbDebito.Size = new System.Drawing.Size(57, 17);
            this.cbDebito.TabIndex = 5;
            this.cbDebito.Text = "Debito";
            this.cbDebito.UseVisualStyleBackColor = true;
            this.cbDebito.Visible = false;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(173, 33);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 4;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Data final";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Data inicio";
            // 
            // mtbDataFinal
            // 
            this.mtbDataFinal.Location = new System.Drawing.Point(42, 69);
            this.mtbDataFinal.Mask = "00/00/0000";
            this.mtbDataFinal.Name = "mtbDataFinal";
            this.mtbDataFinal.Size = new System.Drawing.Size(100, 20);
            this.mtbDataFinal.TabIndex = 1;
            this.mtbDataFinal.ValidatingType = typeof(System.DateTime);
            // 
            // mtbDataInicio
            // 
            this.mtbDataInicio.Location = new System.Drawing.Point(42, 30);
            this.mtbDataInicio.Mask = "00/00/0000";
            this.mtbDataInicio.Name = "mtbDataInicio";
            this.mtbDataInicio.Size = new System.Drawing.Size(100, 20);
            this.mtbDataInicio.TabIndex = 0;
            this.mtbDataInicio.ValidatingType = typeof(System.DateTime);
            // 
            // gbMetricas
            // 
            this.gbMetricas.Controls.Add(this.label11);
            this.gbMetricas.Controls.Add(this.label12);
            this.gbMetricas.Controls.Add(this.label13);
            this.gbMetricas.Controls.Add(this.label14);
            this.gbMetricas.Controls.Add(this.label15);
            this.gbMetricas.Controls.Add(this.label16);
            this.gbMetricas.Controls.Add(this.lbPix);
            this.gbMetricas.Controls.Add(this.lbCheque);
            this.gbMetricas.Controls.Add(this.lbCredito);
            this.gbMetricas.Controls.Add(this.lbDebito);
            this.gbMetricas.Controls.Add(this.lbCaderneta);
            this.gbMetricas.Controls.Add(this.lbDinheiro);
            this.gbMetricas.Controls.Add(this.lbVendedor);
            this.gbMetricas.Controls.Add(this.label5);
            this.gbMetricas.Controls.Add(this.label4);
            this.gbMetricas.Controls.Add(this.lbTotalVenda);
            this.gbMetricas.Location = new System.Drawing.Point(396, 12);
            this.gbMetricas.Name = "gbMetricas";
            this.gbMetricas.Size = new System.Drawing.Size(506, 137);
            this.gbMetricas.TabIndex = 3;
            this.gbMetricas.TabStop = false;
            this.gbMetricas.Text = "Métricas";
            // 
            // lbVendedor
            // 
            this.lbVendedor.AutoSize = true;
            this.lbVendedor.Location = new System.Drawing.Point(115, 57);
            this.lbVendedor.Name = "lbVendedor";
            this.lbVendedor.Size = new System.Drawing.Size(0, 13);
            this.lbVendedor.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Vendedor:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Total de vendas:";
            // 
            // lbTotalVenda
            // 
            this.lbTotalVenda.AutoSize = true;
            this.lbTotalVenda.Location = new System.Drawing.Point(115, 30);
            this.lbTotalVenda.Name = "lbTotalVenda";
            this.lbTotalVenda.Size = new System.Drawing.Size(0, 13);
            this.lbTotalVenda.TabIndex = 0;
            this.lbTotalVenda.Click += new System.EventHandler(this.lbTotalVenda_Click);
            // 
            // lbDinheiro
            // 
            this.lbDinheiro.AutoSize = true;
            this.lbDinheiro.Location = new System.Drawing.Point(355, 12);
            this.lbDinheiro.Name = "lbDinheiro";
            this.lbDinheiro.Size = new System.Drawing.Size(0, 13);
            this.lbDinheiro.TabIndex = 4;
            // 
            // lbCaderneta
            // 
            this.lbCaderneta.AutoSize = true;
            this.lbCaderneta.Location = new System.Drawing.Point(355, 69);
            this.lbCaderneta.Name = "lbCaderneta";
            this.lbCaderneta.Size = new System.Drawing.Size(0, 13);
            this.lbCaderneta.TabIndex = 5;
            // 
            // lbDebito
            // 
            this.lbDebito.AutoSize = true;
            this.lbDebito.Location = new System.Drawing.Point(355, 31);
            this.lbDebito.Name = "lbDebito";
            this.lbDebito.Size = new System.Drawing.Size(0, 13);
            this.lbDebito.TabIndex = 5;
            // 
            // lbCredito
            // 
            this.lbCredito.AutoSize = true;
            this.lbCredito.Location = new System.Drawing.Point(355, 50);
            this.lbCredito.Name = "lbCredito";
            this.lbCredito.Size = new System.Drawing.Size(0, 13);
            this.lbCredito.TabIndex = 6;
            // 
            // lbPix
            // 
            this.lbPix.AutoSize = true;
            this.lbPix.Location = new System.Drawing.Point(355, 88);
            this.lbPix.Name = "lbPix";
            this.lbPix.Size = new System.Drawing.Size(0, 13);
            this.lbPix.TabIndex = 8;
            // 
            // lbCheque
            // 
            this.lbCheque.AutoSize = true;
            this.lbCheque.Location = new System.Drawing.Point(355, 107);
            this.lbCheque.Name = "lbCheque";
            this.lbCheque.Size = new System.Drawing.Size(0, 13);
            this.lbCheque.TabIndex = 7;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(282, 88);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(21, 13);
            this.label11.TabIndex = 14;
            this.label11.Text = "Pix";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(282, 107);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(44, 13);
            this.label12.TabIndex = 13;
            this.label12.Text = "Cheque";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(282, 50);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(40, 13);
            this.label13.TabIndex = 12;
            this.label13.Text = "Credito";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(282, 31);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(38, 13);
            this.label14.TabIndex = 10;
            this.label14.Text = "Debito";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(282, 69);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(56, 13);
            this.label15.TabIndex = 11;
            this.label15.Text = "Caderneta";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(282, 12);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(46, 13);
            this.label16.TabIndex = 9;
            this.label16.Text = "Dinheiro";
            // 
            // frmRelatorioVendas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 531);
            this.Controls.Add(this.gbMetricas);
            this.Controls.Add(this.gbFiltro);
            this.Controls.Add(this.gbcolunas);
            this.Controls.Add(this.bgVendasRelatorio);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRelatorioVendas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Relatório vendas";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRelatorioVendas_FormClosing);
            this.Load += new System.EventHandler(this.frmRelatorioVendas_Load);
            this.bgVendasRelatorio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgRelatorioVendas)).EndInit();
            this.gbcolunas.ResumeLayout(false);
            this.gbcolunas.PerformLayout();
            this.gbFiltro.ResumeLayout(false);
            this.gbFiltro.PerformLayout();
            this.gbMetricas.ResumeLayout(false);
            this.gbMetricas.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox bgVendasRelatorio;
        private System.Windows.Forms.DataGridView dgRelatorioVendas;
        private System.Windows.Forms.GroupBox gbcolunas;
        private System.Windows.Forms.CheckBox cbObs;
        private System.Windows.Forms.CheckBox cbFormaPagamento;
        private System.Windows.Forms.CheckBox cbVendedor;
        private System.Windows.Forms.CheckBox cbData;
        private System.Windows.Forms.CheckBox cbTotalComDesconto;
        private System.Windows.Forms.CheckBox cbDesconto;
        private System.Windows.Forms.CheckBox cbValorVenda;
        private System.Windows.Forms.CheckBox cbCliente;
        private System.Windows.Forms.GroupBox gbFiltro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MaskedTextBox mtbDataFinal;
        private System.Windows.Forms.MaskedTextBox mtbDataInicio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.CheckBox cbCheque;
        private System.Windows.Forms.CheckBox cbDinheiro;
        private System.Windows.Forms.CheckBox cbPix;
        private System.Windows.Forms.CheckBox cbCredito;
        private System.Windows.Forms.CheckBox cbDebito;
        private System.Windows.Forms.CheckBox cbCaderneta;
        private System.Windows.Forms.ComboBox cboxVendedor;
        private System.Windows.Forms.Button btLimpar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox gbMetricas;
        private System.Windows.Forms.Label lbTotalVenda;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbVendedor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbDinheiro;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lbPix;
        private System.Windows.Forms.Label lbCheque;
        private System.Windows.Forms.Label lbCredito;
        private System.Windows.Forms.Label lbDebito;
        private System.Windows.Forms.Label lbCaderneta;
    }
}