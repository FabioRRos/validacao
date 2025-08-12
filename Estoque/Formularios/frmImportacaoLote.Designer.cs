namespace Estoque.Formularios
{
    partial class frmImportacaoLote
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmImportacaoLote));
            this.GB1 = new System.Windows.Forms.GroupBox();
            this.btSalvar = new System.Windows.Forms.Button();
            this.btBuscar = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.DtGridCadastrosLote = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.GB1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DtGridCadastrosLote)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GB1
            // 
            this.GB1.Controls.Add(this.btSalvar);
            this.GB1.Controls.Add(this.btBuscar);
            this.GB1.Location = new System.Drawing.Point(4, 0);
            this.GB1.Name = "GB1";
            this.GB1.Size = new System.Drawing.Size(792, 48);
            this.GB1.TabIndex = 1;
            this.GB1.TabStop = false;
            this.GB1.Text = "Selecionar arquivo";
            // 
            // btSalvar
            // 
            this.btSalvar.Location = new System.Drawing.Point(359, 13);
            this.btSalvar.Name = "btSalvar";
            this.btSalvar.Size = new System.Drawing.Size(75, 23);
            this.btSalvar.TabIndex = 1;
            this.btSalvar.Text = "Salvar";
            this.btSalvar.UseVisualStyleBackColor = true;
            this.btSalvar.Click += new System.EventHandler(this.btSalvar_Click);
            // 
            // btBuscar
            // 
            this.btBuscar.Location = new System.Drawing.Point(149, 12);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(75, 23);
            this.btBuscar.TabIndex = 0;
            this.btBuscar.Text = "Buscar";
            this.btBuscar.UseVisualStyleBackColor = true;
            this.btBuscar.Click += new System.EventHandler(this.btBuscar_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.DtGridCadastrosLote);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 369);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Importação de produtos";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // DtGridCadastrosLote
            // 
            this.DtGridCadastrosLote.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DtGridCadastrosLote.Location = new System.Drawing.Point(0, 0);
            this.DtGridCadastrosLote.Name = "DtGridCadastrosLote";
            this.DtGridCadastrosLote.Size = new System.Drawing.Size(792, 366);
            this.DtGridCadastrosLote.TabIndex = 0;
            this.DtGridCadastrosLote.AutoSizeColumnModeChanged += new System.Windows.Forms.DataGridViewAutoSizeColumnModeEventHandler(this.DtGridCadastrosLote_AutoSizeColumnModeChanged);
            this.DtGridCadastrosLote.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DtGridCadastrosLote_CellContentClick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(0, 54);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 395);
            this.tabControl1.TabIndex = 0;
            // 
            // frmImportacaoLote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GB1);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmImportacaoLote";
            this.Text = "Importação Cadastro";
            this.Load += new System.EventHandler(this.frmImportacaoLote_Load);
            this.GB1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DtGridCadastrosLote)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox GB1;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.Button btSalvar;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView DtGridCadastrosLote;
        private System.Windows.Forms.TabControl tabControl1;
    }
}