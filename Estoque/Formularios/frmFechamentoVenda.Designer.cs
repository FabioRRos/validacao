namespace Estoque.Formularios
{
    partial class frmFechamentoVenda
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
            this.gbPagamento = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btIdentificar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.tbCPFCNPJ = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNomeCliente = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbVendedor = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbAplicarDesconto = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbDesconto = new System.Windows.Forms.TextBox();
            this.LbValorTotal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbValorManual = new System.Windows.Forms.CheckBox();
            this.lbValorParcela = new System.Windows.Forms.Label();
            this.tbValorParcela = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cbQuantidadeParcela = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cbbFormaPagamento = new System.Windows.Forms.ComboBox();
            this.lbTotalFinal = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.gbResumo = new System.Windows.Forms.GroupBox();
            this.tbValorPago = new System.Windows.Forms.TextBox();
            this.tbTroco = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.gbPagamento.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbResumo.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPagamento
            // 
            this.gbPagamento.Controls.Add(this.label4);
            this.gbPagamento.Controls.Add(this.btIdentificar);
            this.gbPagamento.Controls.Add(this.label3);
            this.gbPagamento.Controls.Add(this.tbCPFCNPJ);
            this.gbPagamento.Controls.Add(this.label2);
            this.gbPagamento.Controls.Add(this.tbNomeCliente);
            this.gbPagamento.Controls.Add(this.label13);
            this.gbPagamento.Controls.Add(this.cmbVendedor);
            this.gbPagamento.Location = new System.Drawing.Point(212, 12);
            this.gbPagamento.Name = "gbPagamento";
            this.gbPagamento.Size = new System.Drawing.Size(313, 174);
            this.gbPagamento.TabIndex = 8;
            this.gbPagamento.TabStop = false;
            this.gbPagamento.Text = "Identificação";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "Vendedor";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // btIdentificar
            // 
            this.btIdentificar.Location = new System.Drawing.Point(185, 55);
            this.btIdentificar.Name = "btIdentificar";
            this.btIdentificar.Size = new System.Drawing.Size(75, 35);
            this.btIdentificar.TabIndex = 23;
            this.btIdentificar.Text = "Identificar cliente";
            this.btIdentificar.UseVisualStyleBackColor = true;
            this.btIdentificar.Click += new System.EventHandler(this.btIdentificar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 52);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 22;
            this.label3.Text = "CPF/CNPJ";
            // 
            // tbCPFCNPJ
            // 
            this.tbCPFCNPJ.Enabled = false;
            this.tbCPFCNPJ.Location = new System.Drawing.Point(4, 63);
            this.tbCPFCNPJ.Name = "tbCPFCNPJ";
            this.tbCPFCNPJ.Size = new System.Drawing.Size(143, 20);
            this.tbCPFCNPJ.TabIndex = 21;
            this.tbCPFCNPJ.Text = "11111111111";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 20;
            this.label2.Text = "Nome Cliente";
            // 
            // tbNomeCliente
            // 
            this.tbNomeCliente.Enabled = false;
            this.tbNomeCliente.Location = new System.Drawing.Point(4, 29);
            this.tbNomeCliente.Name = "tbNomeCliente";
            this.tbNomeCliente.Size = new System.Drawing.Size(277, 20);
            this.tbNomeCliente.TabIndex = 19;
            this.tbNomeCliente.Text = "Cliente Balcão";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(71, 67);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 13);
            this.label13.TabIndex = 10;
            this.label13.Text = "Vendedor";
            // 
            // cmbVendedor
            // 
            this.cmbVendedor.FormattingEnabled = true;
            this.cmbVendedor.Location = new System.Drawing.Point(4, 122);
            this.cmbVendedor.Name = "cmbVendedor";
            this.cmbVendedor.Size = new System.Drawing.Size(277, 21);
            this.cmbVendedor.TabIndex = 16;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbTotalFinal);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cbAplicarDesconto);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.tbDesconto);
            this.groupBox1.Controls.Add(this.LbValorTotal);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(194, 174);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Fechamento";
            // 
            // cbAplicarDesconto
            // 
            this.cbAplicarDesconto.AutoSize = true;
            this.cbAplicarDesconto.Location = new System.Drawing.Point(75, 75);
            this.cbAplicarDesconto.Name = "cbAplicarDesconto";
            this.cbAplicarDesconto.Size = new System.Drawing.Size(104, 17);
            this.cbAplicarDesconto.TabIndex = 15;
            this.cbAplicarDesconto.Text = "AplicarDesconto";
            this.cbAplicarDesconto.UseVisualStyleBackColor = true;
            this.cbAplicarDesconto.CheckedChanged += new System.EventHandler(this.cbAplicarDesconto_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(21, 76);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 13;
            this.label10.Text = "Desconto";
            // 
            // tbDesconto
            // 
            this.tbDesconto.Enabled = false;
            this.tbDesconto.Location = new System.Drawing.Point(19, 92);
            this.tbDesconto.Name = "tbDesconto";
            this.tbDesconto.Size = new System.Drawing.Size(158, 20);
            this.tbDesconto.TabIndex = 14;
            this.tbDesconto.Text = "R$ 0,00";
            this.tbDesconto.TextChanged += new System.EventHandler(this.tbDesconto_TextChanged);
            // 
            // LbValorTotal
            // 
            this.LbValorTotal.AutoSize = true;
            this.LbValorTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbValorTotal.ForeColor = System.Drawing.Color.Lime;
            this.LbValorTotal.Location = new System.Drawing.Point(27, 43);
            this.LbValorTotal.Name = "LbValorTotal";
            this.LbValorTotal.Size = new System.Drawing.Size(48, 25);
            this.LbValorTotal.TabIndex = 1;
            this.LbValorTotal.Text = "total";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Total:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gbResumo);
            this.groupBox2.Controls.Add(this.cbValorManual);
            this.groupBox2.Controls.Add(this.lbValorParcela);
            this.groupBox2.Controls.Add(this.tbValorParcela);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.cbQuantidadeParcela);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.cbbFormaPagamento);
            this.groupBox2.Location = new System.Drawing.Point(12, 192);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(513, 138);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Forma de pagamento";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // cbValorManual
            // 
            this.cbValorManual.AutoSize = true;
            this.cbValorManual.Enabled = false;
            this.cbValorManual.Location = new System.Drawing.Point(109, 93);
            this.cbValorManual.Name = "cbValorManual";
            this.cbValorManual.Size = new System.Drawing.Size(81, 17);
            this.cbValorManual.TabIndex = 22;
            this.cbValorManual.Text = "Inserir Valor";
            this.cbValorManual.UseVisualStyleBackColor = true;
            this.cbValorManual.CheckedChanged += new System.EventHandler(this.cbValorManual_CheckedChanged);
            // 
            // lbValorParcela
            // 
            this.lbValorParcela.AutoSize = true;
            this.lbValorParcela.Location = new System.Drawing.Point(10, 74);
            this.lbValorParcela.Name = "lbValorParcela";
            this.lbValorParcela.Size = new System.Drawing.Size(70, 13);
            this.lbValorParcela.TabIndex = 21;
            this.lbValorParcela.Text = "Valor Parcela";
            // 
            // tbValorParcela
            // 
            this.tbValorParcela.Enabled = false;
            this.tbValorParcela.Location = new System.Drawing.Point(8, 90);
            this.tbValorParcela.Name = "tbValorParcela";
            this.tbValorParcela.Size = new System.Drawing.Size(95, 20);
            this.tbValorParcela.TabIndex = 20;
            this.tbValorParcela.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(156, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "QTD";
            // 
            // cbQuantidadeParcela
            // 
            this.cbQuantidadeParcela.Enabled = false;
            this.cbQuantidadeParcela.FormattingEnabled = true;
            this.cbQuantidadeParcela.Items.AddRange(new object[] {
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
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24"});
            this.cbQuantidadeParcela.Location = new System.Drawing.Point(154, 50);
            this.cbQuantidadeParcela.Name = "cbQuantidadeParcela";
            this.cbQuantidadeParcela.Size = new System.Drawing.Size(38, 21);
            this.cbQuantidadeParcela.TabIndex = 18;
            this.cbQuantidadeParcela.SelectedIndexChanged += new System.EventHandler(this.cbQuantidadeParcela_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(10, 34);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(93, 13);
            this.label11.TabIndex = 16;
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
            this.cbbFormaPagamento.Location = new System.Drawing.Point(8, 50);
            this.cbbFormaPagamento.Name = "cbbFormaPagamento";
            this.cbbFormaPagamento.Size = new System.Drawing.Size(121, 21);
            this.cbbFormaPagamento.TabIndex = 17;
            this.cbbFormaPagamento.SelectedIndexChanged += new System.EventHandler(this.cbbFormaPagamento_SelectedIndexChanged);
            // 
            // lbTotalFinal
            // 
            this.lbTotalFinal.AutoSize = true;
            this.lbTotalFinal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalFinal.ForeColor = System.Drawing.Color.Red;
            this.lbTotalFinal.Location = new System.Drawing.Point(27, 131);
            this.lbTotalFinal.Name = "lbTotalFinal";
            this.lbTotalFinal.Size = new System.Drawing.Size(66, 31);
            this.lbTotalFinal.TabIndex = 17;
            this.lbTotalFinal.Text = "total";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 118);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 13);
            this.label7.TabIndex = 16;
            this.label7.Text = "Valor Final";
            // 
            // gbResumo
            // 
            this.gbResumo.Controls.Add(this.button2);
            this.gbResumo.Controls.Add(this.label9);
            this.gbResumo.Controls.Add(this.label8);
            this.gbResumo.Controls.Add(this.tbTroco);
            this.gbResumo.Controls.Add(this.tbValorPago);
            this.gbResumo.Location = new System.Drawing.Point(200, 12);
            this.gbResumo.Name = "gbResumo";
            this.gbResumo.Size = new System.Drawing.Size(307, 114);
            this.gbResumo.TabIndex = 23;
            this.gbResumo.TabStop = false;
            this.gbResumo.Text = "Resumo";
            // 
            // tbValorPago
            // 
            this.tbValorPago.Enabled = false;
            this.tbValorPago.Location = new System.Drawing.Point(9, 38);
            this.tbValorPago.Name = "tbValorPago";
            this.tbValorPago.Size = new System.Drawing.Size(127, 20);
            this.tbValorPago.TabIndex = 1;
            this.tbValorPago.TextChanged += new System.EventHandler(this.tbValorPago_TextChanged);
            // 
            // tbTroco
            // 
            this.tbTroco.Enabled = false;
            this.tbTroco.Location = new System.Drawing.Point(170, 38);
            this.tbTroco.Name = "tbTroco";
            this.tbTroco.Size = new System.Drawing.Size(111, 20);
            this.tbTroco.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Valor Pago";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(167, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(35, 13);
            this.label9.TabIndex = 5;
            this.label9.Text = "Troco";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(87, 85);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(104, 23);
            this.button2.TabIndex = 20;
            this.button2.Text = "Finalizar venda";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmFechamentoVenda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 336);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbPagamento);
            this.Name = "frmFechamentoVenda";
            this.Text = "frmFechamentoVenda";
            this.Load += new System.EventHandler(this.frmFechamentoVenda_Load);
            this.gbPagamento.ResumeLayout(false);
            this.gbPagamento.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbResumo.ResumeLayout(false);
            this.gbResumo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPagamento;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbVendedor;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label LbValorTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbQuantidadeParcela;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbbFormaPagamento;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbCPFCNPJ;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNomeCliente;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbDesconto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btIdentificar;
        private System.Windows.Forms.Label lbValorParcela;
        private System.Windows.Forms.TextBox tbValorParcela;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox cbValorManual;
        private System.Windows.Forms.CheckBox cbAplicarDesconto;
        private System.Windows.Forms.Label lbTotalFinal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gbResumo;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbTroco;
        private System.Windows.Forms.TextBox tbValorPago;
    }
}