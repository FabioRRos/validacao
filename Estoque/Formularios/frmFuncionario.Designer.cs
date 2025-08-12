namespace Estoque.Formularios
{
    partial class frmFuncionario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFuncionario));
            this.tbLogin = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbSenha = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConfirmarSenha = new System.Windows.Forms.Button();
            this.tbNovaSenha1 = new System.Windows.Forms.TextBox();
            this.tbNovaSenha2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btSalvar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbLogin
            // 
            this.tbLogin.Location = new System.Drawing.Point(49, 65);
            this.tbLogin.Name = "tbLogin";
            this.tbLogin.Size = new System.Drawing.Size(100, 20);
            this.tbLogin.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(78, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Login";
            // 
            // tbSenha
            // 
            this.tbSenha.Location = new System.Drawing.Point(49, 119);
            this.tbSenha.Name = "tbSenha";
            this.tbSenha.Size = new System.Drawing.Size(100, 20);
            this.tbSenha.TabIndex = 2;
            this.tbSenha.TextChanged += new System.EventHandler(this.tbSenha_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Senha";
            // 
            // btnConfirmarSenha
            // 
            this.btnConfirmarSenha.Location = new System.Drawing.Point(59, 161);
            this.btnConfirmarSenha.Name = "btnConfirmarSenha";
            this.btnConfirmarSenha.Size = new System.Drawing.Size(75, 23);
            this.btnConfirmarSenha.TabIndex = 4;
            this.btnConfirmarSenha.Text = "Confirmar";
            this.btnConfirmarSenha.UseVisualStyleBackColor = true;
            this.btnConfirmarSenha.Click += new System.EventHandler(this.btnConfirmarSenha_Click);
            // 
            // tbNovaSenha1
            // 
            this.tbNovaSenha1.Location = new System.Drawing.Point(49, 218);
            this.tbNovaSenha1.Name = "tbNovaSenha1";
            this.tbNovaSenha1.Size = new System.Drawing.Size(100, 20);
            this.tbNovaSenha1.TabIndex = 5;
            this.tbNovaSenha1.TextChanged += new System.EventHandler(this.tbNovaSenha1_TextChanged);
            // 
            // tbNovaSenha2
            // 
            this.tbNovaSenha2.Location = new System.Drawing.Point(49, 268);
            this.tbNovaSenha2.Name = "tbNovaSenha2";
            this.tbNovaSenha2.Size = new System.Drawing.Size(100, 20);
            this.tbNovaSenha2.TabIndex = 6;
            this.tbNovaSenha2.TextChanged += new System.EventHandler(this.tbNovaSenha2_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Nova Senha";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 252);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Repetir nova senha";
            // 
            // btSalvar
            // 
            this.btSalvar.Location = new System.Drawing.Point(31, 306);
            this.btSalvar.Name = "btSalvar";
            this.btSalvar.Size = new System.Drawing.Size(62, 23);
            this.btSalvar.TabIndex = 9;
            this.btSalvar.Text = "Salvar";
            this.btSalvar.UseVisualStyleBackColor = true;
            this.btSalvar.Click += new System.EventHandler(this.btSalvar_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(99, 306);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(62, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Conferir";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmFuncionario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(214, 341);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btSalvar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbNovaSenha2);
            this.Controls.Add(this.tbNovaSenha1);
            this.Controls.Add(this.btnConfirmarSenha);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbSenha);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbLogin);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmFuncionario";
            this.Text = "Funcionário";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmFuncionario_FormClosing);
            this.Load += new System.EventHandler(this.frmFuncionario_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbSenha;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConfirmarSenha;
        private System.Windows.Forms.TextBox tbNovaSenha1;
        private System.Windows.Forms.TextBox tbNovaSenha2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btSalvar;
        private System.Windows.Forms.Button button1;
    }
}