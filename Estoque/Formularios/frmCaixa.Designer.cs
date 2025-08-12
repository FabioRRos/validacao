namespace Estoque.Formularios
{
    partial class frmCaixa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaixa));
            this.tbCaixa = new System.Windows.Forms.TabControl();
            this.tpAbertura = new System.Windows.Forms.TabPage();
            this.rtbObservacao = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbSenha = new System.Windows.Forms.TextBox();
            this.btConfirmarEntrada = new System.Windows.Forms.Button();
            this.cbFuncionario = new System.Windows.Forms.ComboBox();
            this.tbValorEntrada = new System.Windows.Forms.TextBox();
            this.tpFechamento = new System.Windows.Forms.TabPage();
            this.rtbObservacaoFechamento = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tbSenhaFechamento = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.cbFuncionarioFechamento = new System.Windows.Forms.ComboBox();
            this.tbValorFechamento = new System.Windows.Forms.TextBox();
            this.tpSangria = new System.Windows.Forms.TabPage();
            this.rtbJustificativa = new System.Windows.Forms.RichTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tbSenhaSangria = new System.Windows.Forms.TextBox();
            this.btConfirmarSangria = new System.Windows.Forms.Button();
            this.cbFuncionarioSangria = new System.Windows.Forms.ComboBox();
            this.tbSangriaValor = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tbCaixa.SuspendLayout();
            this.tpAbertura.SuspendLayout();
            this.tpFechamento.SuspendLayout();
            this.tpSangria.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbCaixa
            // 
            this.tbCaixa.Controls.Add(this.tpAbertura);
            this.tbCaixa.Controls.Add(this.tpFechamento);
            this.tbCaixa.Controls.Add(this.tpSangria);
            this.tbCaixa.Location = new System.Drawing.Point(1, 0);
            this.tbCaixa.Name = "tbCaixa";
            this.tbCaixa.SelectedIndex = 0;
            this.tbCaixa.Size = new System.Drawing.Size(213, 438);
            this.tbCaixa.TabIndex = 0;
            // 
            // tpAbertura
            // 
            this.tpAbertura.Controls.Add(this.rtbObservacao);
            this.tpAbertura.Controls.Add(this.label3);
            this.tpAbertura.Controls.Add(this.label2);
            this.tpAbertura.Controls.Add(this.label1);
            this.tpAbertura.Controls.Add(this.tbSenha);
            this.tpAbertura.Controls.Add(this.btConfirmarEntrada);
            this.tpAbertura.Controls.Add(this.cbFuncionario);
            this.tpAbertura.Controls.Add(this.tbValorEntrada);
            this.tpAbertura.Location = new System.Drawing.Point(4, 22);
            this.tpAbertura.Name = "tpAbertura";
            this.tpAbertura.Padding = new System.Windows.Forms.Padding(3);
            this.tpAbertura.Size = new System.Drawing.Size(205, 412);
            this.tpAbertura.TabIndex = 0;
            this.tpAbertura.Text = "Abertura";
            this.tpAbertura.UseVisualStyleBackColor = true;
            // 
            // rtbObservacao
            // 
            this.rtbObservacao.Location = new System.Drawing.Point(6, 237);
            this.rtbObservacao.Name = "rtbObservacao";
            this.rtbObservacao.Size = new System.Drawing.Size(192, 147);
            this.rtbObservacao.TabIndex = 5;
            this.rtbObservacao.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(83, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Senha";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(81, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Usuário";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(67, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Valor entrada";
            // 
            // tbSenha
            // 
            this.tbSenha.Location = new System.Drawing.Point(52, 145);
            this.tbSenha.Name = "tbSenha";
            this.tbSenha.Size = new System.Drawing.Size(100, 20);
            this.tbSenha.TabIndex = 3;
            this.tbSenha.TextChanged += new System.EventHandler(this.tbSenha_TextChanged);
            // 
            // btConfirmarEntrada
            // 
            this.btConfirmarEntrada.Location = new System.Drawing.Point(65, 183);
            this.btConfirmarEntrada.Name = "btConfirmarEntrada";
            this.btConfirmarEntrada.Size = new System.Drawing.Size(75, 23);
            this.btConfirmarEntrada.TabIndex = 4;
            this.btConfirmarEntrada.Text = "Dar entrada";
            this.btConfirmarEntrada.UseVisualStyleBackColor = true;
            this.btConfirmarEntrada.Click += new System.EventHandler(this.btConfirmarEntrada_Click);
            // 
            // cbFuncionario
            // 
            this.cbFuncionario.FormattingEnabled = true;
            this.cbFuncionario.Location = new System.Drawing.Point(52, 100);
            this.cbFuncionario.Name = "cbFuncionario";
            this.cbFuncionario.Size = new System.Drawing.Size(100, 21);
            this.cbFuncionario.TabIndex = 1;
            // 
            // tbValorEntrada
            // 
            this.tbValorEntrada.Location = new System.Drawing.Point(52, 39);
            this.tbValorEntrada.Name = "tbValorEntrada";
            this.tbValorEntrada.Size = new System.Drawing.Size(100, 20);
            this.tbValorEntrada.TabIndex = 0;
            this.tbValorEntrada.TextChanged += new System.EventHandler(this.tbValorEntrada_TextChanged);
            // 
            // tpFechamento
            // 
            this.tpFechamento.Controls.Add(this.rtbObservacaoFechamento);
            this.tpFechamento.Controls.Add(this.label4);
            this.tpFechamento.Controls.Add(this.label5);
            this.tpFechamento.Controls.Add(this.label6);
            this.tpFechamento.Controls.Add(this.tbSenhaFechamento);
            this.tpFechamento.Controls.Add(this.button1);
            this.tpFechamento.Controls.Add(this.cbFuncionarioFechamento);
            this.tpFechamento.Controls.Add(this.tbValorFechamento);
            this.tpFechamento.Location = new System.Drawing.Point(4, 22);
            this.tpFechamento.Name = "tpFechamento";
            this.tpFechamento.Padding = new System.Windows.Forms.Padding(3);
            this.tpFechamento.Size = new System.Drawing.Size(205, 412);
            this.tpFechamento.TabIndex = 1;
            this.tpFechamento.Text = "Fechamento";
            this.tpFechamento.UseVisualStyleBackColor = true;
            // 
            // rtbObservacaoFechamento
            // 
            this.rtbObservacaoFechamento.Location = new System.Drawing.Point(6, 220);
            this.rtbObservacaoFechamento.Name = "rtbObservacaoFechamento";
            this.rtbObservacaoFechamento.Size = new System.Drawing.Size(192, 169);
            this.rtbObservacaoFechamento.TabIndex = 4;
            this.rtbObservacaoFechamento.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(83, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Senha";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(81, 69);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Usuário";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(72, 24);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Valor Caixa";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // tbSenhaFechamento
            // 
            this.tbSenhaFechamento.Location = new System.Drawing.Point(52, 130);
            this.tbSenhaFechamento.Name = "tbSenhaFechamento";
            this.tbSenhaFechamento.Size = new System.Drawing.Size(100, 20);
            this.tbSenhaFechamento.TabIndex = 2;
            this.tbSenhaFechamento.TextChanged += new System.EventHandler(this.tbSenhaFechamento_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(52, 164);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Fechar Caixa";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbFuncionarioFechamento
            // 
            this.cbFuncionarioFechamento.FormattingEnabled = true;
            this.cbFuncionarioFechamento.Location = new System.Drawing.Point(52, 85);
            this.cbFuncionarioFechamento.Name = "cbFuncionarioFechamento";
            this.cbFuncionarioFechamento.Size = new System.Drawing.Size(100, 21);
            this.cbFuncionarioFechamento.TabIndex = 1;
            // 
            // tbValorFechamento
            // 
            this.tbValorFechamento.Location = new System.Drawing.Point(52, 43);
            this.tbValorFechamento.Name = "tbValorFechamento";
            this.tbValorFechamento.Size = new System.Drawing.Size(100, 20);
            this.tbValorFechamento.TabIndex = 0;
            this.tbValorFechamento.TextChanged += new System.EventHandler(this.tbValorFechamento_TextChanged);
            // 
            // tpSangria
            // 
            this.tpSangria.Controls.Add(this.label10);
            this.tpSangria.Controls.Add(this.rtbJustificativa);
            this.tpSangria.Controls.Add(this.label7);
            this.tpSangria.Controls.Add(this.label8);
            this.tpSangria.Controls.Add(this.label9);
            this.tpSangria.Controls.Add(this.tbSenhaSangria);
            this.tpSangria.Controls.Add(this.btConfirmarSangria);
            this.tpSangria.Controls.Add(this.cbFuncionarioSangria);
            this.tpSangria.Controls.Add(this.tbSangriaValor);
            this.tpSangria.Location = new System.Drawing.Point(4, 22);
            this.tpSangria.Name = "tpSangria";
            this.tpSangria.Padding = new System.Windows.Forms.Padding(3);
            this.tpSangria.Size = new System.Drawing.Size(205, 412);
            this.tpSangria.TabIndex = 2;
            this.tpSangria.Text = "Sangria";
            this.tpSangria.UseVisualStyleBackColor = true;
            // 
            // rtbJustificativa
            // 
            this.rtbJustificativa.Location = new System.Drawing.Point(10, 193);
            this.rtbJustificativa.Name = "rtbJustificativa";
            this.rtbJustificativa.Size = new System.Drawing.Size(192, 169);
            this.rtbJustificativa.TabIndex = 19;
            this.rtbJustificativa.Text = "";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(83, 114);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(38, 13);
            this.label7.TabIndex = 22;
            this.label7.Text = "Senha";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(81, 69);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 13);
            this.label8.TabIndex = 21;
            this.label8.Text = "Usuário";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(72, 24);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 13);
            this.label9.TabIndex = 20;
            this.label9.Text = "Valor Sangria";
            // 
            // tbSenhaSangria
            // 
            this.tbSenhaSangria.Location = new System.Drawing.Point(52, 130);
            this.tbSenhaSangria.Name = "tbSenhaSangria";
            this.tbSenhaSangria.PasswordChar = '*';
            this.tbSenhaSangria.Size = new System.Drawing.Size(100, 20);
            this.tbSenhaSangria.TabIndex = 17;
            // 
            // btConfirmarSangria
            // 
            this.btConfirmarSangria.Location = new System.Drawing.Point(43, 368);
            this.btConfirmarSangria.Name = "btConfirmarSangria";
            this.btConfirmarSangria.Size = new System.Drawing.Size(99, 23);
            this.btConfirmarSangria.TabIndex = 18;
            this.btConfirmarSangria.Text = "Concluir retirada";
            this.btConfirmarSangria.UseVisualStyleBackColor = true;
            this.btConfirmarSangria.Click += new System.EventHandler(this.btConfirmarSangria_Click);
            // 
            // cbFuncionarioSangria
            // 
            this.cbFuncionarioSangria.FormattingEnabled = true;
            this.cbFuncionarioSangria.Location = new System.Drawing.Point(52, 85);
            this.cbFuncionarioSangria.Name = "cbFuncionarioSangria";
            this.cbFuncionarioSangria.Size = new System.Drawing.Size(100, 21);
            this.cbFuncionarioSangria.TabIndex = 16;
            // 
            // tbSangriaValor
            // 
            this.tbSangriaValor.Location = new System.Drawing.Point(52, 43);
            this.tbSangriaValor.Name = "tbSangriaValor";
            this.tbSangriaValor.Size = new System.Drawing.Size(100, 20);
            this.tbSangriaValor.TabIndex = 15;
            this.tbSangriaValor.TextChanged += new System.EventHandler(this.tbSangriaValor_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(72, 177);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(62, 13);
            this.label10.TabIndex = 23;
            this.label10.Text = "Justificativa";
            // 
            // frmCaixa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(216, 450);
            this.Controls.Add(this.tbCaixa);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCaixa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Caixa";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCaixa_FormClosing);
            this.Load += new System.EventHandler(this.frmCaixa_Load);
            this.tbCaixa.ResumeLayout(false);
            this.tpAbertura.ResumeLayout(false);
            this.tpAbertura.PerformLayout();
            this.tpFechamento.ResumeLayout(false);
            this.tpFechamento.PerformLayout();
            this.tpSangria.ResumeLayout(false);
            this.tpSangria.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbCaixa;
        private System.Windows.Forms.TabPage tpAbertura;
        private System.Windows.Forms.TabPage tpFechamento;
        private System.Windows.Forms.TabPage tpSangria;
        private System.Windows.Forms.TextBox tbValorEntrada;
        private System.Windows.Forms.ComboBox cbFuncionario;
        private System.Windows.Forms.TextBox tbSenha;
        private System.Windows.Forms.Button btConfirmarEntrada;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox rtbObservacao;
        private System.Windows.Forms.RichTextBox rtbObservacaoFechamento;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbSenhaFechamento;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cbFuncionarioFechamento;
        private System.Windows.Forms.TextBox tbValorFechamento;
        private System.Windows.Forms.RichTextBox rtbJustificativa;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbSenhaSangria;
        private System.Windows.Forms.Button btConfirmarSangria;
        private System.Windows.Forms.ComboBox cbFuncionarioSangria;
        private System.Windows.Forms.TextBox tbSangriaValor;
        private System.Windows.Forms.Label label10;
    }
}