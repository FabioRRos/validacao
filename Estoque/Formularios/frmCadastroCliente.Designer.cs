namespace Estoque.Formularios
{
    partial class frmCadastroCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastroCliente));
            this.gbdadosCliente = new System.Windows.Forms.GroupBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.mtbCelular = new System.Windows.Forms.MaskedTextBox();
            this.mtbTelefone = new System.Windows.Forms.MaskedTextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.TPCPF = new System.Windows.Forms.TabPage();
            this.mtbCPF = new System.Windows.Forms.MaskedTextBox();
            this.TPCNPJ = new System.Windows.Forms.TabPage();
            this.mtbCNPJ = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbNome = new System.Windows.Forms.TextBox();
            this.gbOutrodDados = new System.Windows.Forms.GroupBox();
            this.tbPais = new System.Windows.Forms.TextBox();
            this.tbEstado = new System.Windows.Forms.TextBox();
            this.tbCidade = new System.Windows.Forms.TextBox();
            this.tbBairro = new System.Windows.Forms.TextBox();
            this.tbRua = new System.Windows.Forms.TextBox();
            this.tbNumero = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.mtbCEP = new System.Windows.Forms.MaskedTextBox();
            this.tbnSalvar = new System.Windows.Forms.Button();
            this.gbdadosCliente.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.TPCPF.SuspendLayout();
            this.TPCNPJ.SuspendLayout();
            this.gbOutrodDados.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbdadosCliente
            // 
            this.gbdadosCliente.Controls.Add(this.tbEmail);
            this.gbdadosCliente.Controls.Add(this.label11);
            this.gbdadosCliente.Controls.Add(this.mtbCelular);
            this.gbdadosCliente.Controls.Add(this.mtbTelefone);
            this.gbdadosCliente.Controls.Add(this.tabControl1);
            this.gbdadosCliente.Controls.Add(this.label3);
            this.gbdadosCliente.Controls.Add(this.label2);
            this.gbdadosCliente.Controls.Add(this.label1);
            this.gbdadosCliente.Controls.Add(this.tbNome);
            this.gbdadosCliente.Location = new System.Drawing.Point(12, 29);
            this.gbdadosCliente.Name = "gbdadosCliente";
            this.gbdadosCliente.Size = new System.Drawing.Size(200, 292);
            this.gbdadosCliente.TabIndex = 16;
            this.gbdadosCliente.TabStop = false;
            this.gbdadosCliente.Text = "Dados do Cliente";
            this.gbdadosCliente.Enter += new System.EventHandler(this.gbdadosCliente_Enter);
            // 
            // tbEmail
            // 
            this.tbEmail.Location = new System.Drawing.Point(6, 248);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(188, 20);
            this.tbEmail.TabIndex = 24;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(31, 232);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(35, 13);
            this.label11.TabIndex = 23;
            this.label11.Text = "E-mail";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // mtbCelular
            // 
            this.mtbCelular.Location = new System.Drawing.Point(34, 200);
            this.mtbCelular.Mask = "(00)00000-0000";
            this.mtbCelular.Name = "mtbCelular";
            this.mtbCelular.Size = new System.Drawing.Size(119, 20);
            this.mtbCelular.TabIndex = 22;
            // 
            // mtbTelefone
            // 
            this.mtbTelefone.Location = new System.Drawing.Point(34, 148);
            this.mtbTelefone.Mask = "(00)0000-0000";
            this.mtbTelefone.Name = "mtbTelefone";
            this.mtbTelefone.Size = new System.Drawing.Size(119, 20);
            this.mtbTelefone.TabIndex = 21;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.TPCPF);
            this.tabControl1.Controls.Add(this.TPCNPJ);
            this.tabControl1.Location = new System.Drawing.Point(34, 65);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(126, 52);
            this.tabControl1.TabIndex = 20;
            // 
            // TPCPF
            // 
            this.TPCPF.Controls.Add(this.mtbCPF);
            this.TPCPF.Location = new System.Drawing.Point(4, 22);
            this.TPCPF.Name = "TPCPF";
            this.TPCPF.Padding = new System.Windows.Forms.Padding(3);
            this.TPCPF.Size = new System.Drawing.Size(118, 26);
            this.TPCPF.TabIndex = 0;
            this.TPCPF.Text = "CPF";
            this.TPCPF.UseVisualStyleBackColor = true;
            // 
            // mtbCPF
            // 
            this.mtbCPF.Location = new System.Drawing.Point(3, 3);
            this.mtbCPF.Mask = "000.000.000-00";
            this.mtbCPF.Name = "mtbCPF";
            this.mtbCPF.Size = new System.Drawing.Size(112, 20);
            this.mtbCPF.TabIndex = 0;
            this.mtbCPF.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbCPF_MaskInputRejected);
            this.mtbCPF.Click += new System.EventHandler(this.mtbCPF_Click);
            // 
            // TPCNPJ
            // 
            this.TPCNPJ.Controls.Add(this.mtbCNPJ);
            this.TPCNPJ.Location = new System.Drawing.Point(4, 22);
            this.TPCNPJ.Name = "TPCNPJ";
            this.TPCNPJ.Padding = new System.Windows.Forms.Padding(3);
            this.TPCNPJ.Size = new System.Drawing.Size(118, 26);
            this.TPCNPJ.TabIndex = 1;
            this.TPCNPJ.Text = "CNPJ";
            this.TPCNPJ.UseVisualStyleBackColor = true;
            // 
            // mtbCNPJ
            // 
            this.mtbCNPJ.Location = new System.Drawing.Point(3, 3);
            this.mtbCNPJ.Mask = "00.000.000/0000-00";
            this.mtbCNPJ.Name = "mtbCNPJ";
            this.mtbCNPJ.Size = new System.Drawing.Size(112, 20);
            this.mtbCNPJ.TabIndex = 1;
            this.mtbCNPJ.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbCNPJ_MaskInputRejected);
            this.mtbCNPJ.Click += new System.EventHandler(this.mtbCNPJ_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 19;
            this.label3.Text = "Celular";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "Telefone";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Nome Cliente";
            // 
            // tbNome
            // 
            this.tbNome.Location = new System.Drawing.Point(34, 39);
            this.tbNome.Name = "tbNome";
            this.tbNome.Size = new System.Drawing.Size(126, 20);
            this.tbNome.TabIndex = 16;
            // 
            // gbOutrodDados
            // 
            this.gbOutrodDados.Controls.Add(this.tbPais);
            this.gbOutrodDados.Controls.Add(this.tbEstado);
            this.gbOutrodDados.Controls.Add(this.tbCidade);
            this.gbOutrodDados.Controls.Add(this.tbBairro);
            this.gbOutrodDados.Controls.Add(this.tbRua);
            this.gbOutrodDados.Controls.Add(this.tbNumero);
            this.gbOutrodDados.Controls.Add(this.label10);
            this.gbOutrodDados.Controls.Add(this.label9);
            this.gbOutrodDados.Controls.Add(this.label8);
            this.gbOutrodDados.Controls.Add(this.label7);
            this.gbOutrodDados.Controls.Add(this.label6);
            this.gbOutrodDados.Controls.Add(this.label5);
            this.gbOutrodDados.Controls.Add(this.label4);
            this.gbOutrodDados.Controls.Add(this.mtbCEP);
            this.gbOutrodDados.Location = new System.Drawing.Point(218, 29);
            this.gbOutrodDados.Name = "gbOutrodDados";
            this.gbOutrodDados.Size = new System.Drawing.Size(200, 292);
            this.gbOutrodDados.TabIndex = 17;
            this.gbOutrodDados.TabStop = false;
            this.gbOutrodDados.Text = "Dados adicionais";
            // 
            // tbPais
            // 
            this.tbPais.Location = new System.Drawing.Point(105, 248);
            this.tbPais.Name = "tbPais";
            this.tbPais.Size = new System.Drawing.Size(75, 20);
            this.tbPais.TabIndex = 35;
            // 
            // tbEstado
            // 
            this.tbEstado.Location = new System.Drawing.Point(6, 248);
            this.tbEstado.Name = "tbEstado";
            this.tbEstado.Size = new System.Drawing.Size(75, 20);
            this.tbEstado.TabIndex = 34;
            // 
            // tbCidade
            // 
            this.tbCidade.Location = new System.Drawing.Point(6, 200);
            this.tbCidade.Name = "tbCidade";
            this.tbCidade.Size = new System.Drawing.Size(171, 20);
            this.tbCidade.TabIndex = 33;
            // 
            // tbBairro
            // 
            this.tbBairro.Location = new System.Drawing.Point(6, 148);
            this.tbBairro.Name = "tbBairro";
            this.tbBairro.Size = new System.Drawing.Size(174, 20);
            this.tbBairro.TabIndex = 32;
            // 
            // tbRua
            // 
            this.tbRua.Location = new System.Drawing.Point(6, 96);
            this.tbRua.Name = "tbRua";
            this.tbRua.Size = new System.Drawing.Size(174, 20);
            this.tbRua.TabIndex = 31;
            // 
            // tbNumero
            // 
            this.tbNumero.Location = new System.Drawing.Point(127, 39);
            this.tbNumero.Name = "tbNumero";
            this.tbNumero.Size = new System.Drawing.Size(53, 20);
            this.tbNumero.TabIndex = 30;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(102, 232);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(27, 13);
            this.label10.TabIndex = 29;
            this.label10.Text = "Pais";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 232);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(40, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = "Estado";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 184);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 13);
            this.label8.TabIndex = 27;
            this.label8.Text = "Cidade";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 132);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 26;
            this.label7.Text = "Bairro";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(124, 23);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 13);
            this.label6.TabIndex = 25;
            this.label6.Text = "Número";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Rua";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "CEP";
            // 
            // mtbCEP
            // 
            this.mtbCEP.Location = new System.Drawing.Point(6, 39);
            this.mtbCEP.Mask = "00000-000";
            this.mtbCEP.Name = "mtbCEP";
            this.mtbCEP.Size = new System.Drawing.Size(100, 20);
            this.mtbCEP.TabIndex = 0;
            this.mtbCEP.Leave += new System.EventHandler(this.mtbCEP_Leave);
            // 
            // tbnSalvar
            // 
            this.tbnSalvar.Location = new System.Drawing.Point(174, 346);
            this.tbnSalvar.Name = "tbnSalvar";
            this.tbnSalvar.Size = new System.Drawing.Size(75, 23);
            this.tbnSalvar.TabIndex = 18;
            this.tbnSalvar.Text = "Salvar";
            this.tbnSalvar.UseVisualStyleBackColor = true;
            this.tbnSalvar.Click += new System.EventHandler(this.tbnSalvar_Click);
            // 
            // frmCadastroCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(438, 390);
            this.Controls.Add(this.tbnSalvar);
            this.Controls.Add(this.gbOutrodDados);
            this.Controls.Add(this.gbdadosCliente);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCadastroCliente";
            this.Text = "Cadastrar Cliente";
            this.Load += new System.EventHandler(this.frmCadastroCliente_Load);
            this.gbdadosCliente.ResumeLayout(false);
            this.gbdadosCliente.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.TPCPF.ResumeLayout(false);
            this.TPCPF.PerformLayout();
            this.TPCNPJ.ResumeLayout(false);
            this.TPCNPJ.PerformLayout();
            this.gbOutrodDados.ResumeLayout(false);
            this.gbOutrodDados.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbdadosCliente;
        private System.Windows.Forms.MaskedTextBox mtbCelular;
        private System.Windows.Forms.MaskedTextBox mtbTelefone;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage TPCPF;
        private System.Windows.Forms.MaskedTextBox mtbCPF;
        private System.Windows.Forms.TabPage TPCNPJ;
        private System.Windows.Forms.MaskedTextBox mtbCNPJ;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbNome;
        private System.Windows.Forms.GroupBox gbOutrodDados;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox mtbCEP;
        private System.Windows.Forms.TextBox tbNumero;
        private System.Windows.Forms.TextBox tbPais;
        private System.Windows.Forms.TextBox tbEstado;
        private System.Windows.Forms.TextBox tbCidade;
        private System.Windows.Forms.TextBox tbBairro;
        private System.Windows.Forms.TextBox tbRua;
        private System.Windows.Forms.Button tbnSalvar;
    }
}