namespace Estoque.Formularios
{
    partial class frmBuscarClienteVenda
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBuscarClienteVenda));
            this.dgClientesCadeneta = new System.Windows.Forms.DataGridView();
            this.btBuscar = new System.Windows.Forms.Button();
            this.tbCPFBUSCAR = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgClientesCadeneta)).BeginInit();
            this.SuspendLayout();
            // 
            // dgClientesCadeneta
            // 
            this.dgClientesCadeneta.AllowUserToAddRows = false;
            this.dgClientesCadeneta.AllowUserToDeleteRows = false;
            this.dgClientesCadeneta.AllowUserToOrderColumns = true;
            this.dgClientesCadeneta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgClientesCadeneta.Location = new System.Drawing.Point(12, 156);
            this.dgClientesCadeneta.Name = "dgClientesCadeneta";
            this.dgClientesCadeneta.ReadOnly = true;
            this.dgClientesCadeneta.Size = new System.Drawing.Size(360, 193);
            this.dgClientesCadeneta.TabIndex = 1;
            this.dgClientesCadeneta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgClientesCadeneta_CellContentClick_1);
            this.dgClientesCadeneta.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgClientesCadeneta_CellDoubleClick);
            // 
            // btBuscar
            // 
            this.btBuscar.Location = new System.Drawing.Point(155, 111);
            this.btBuscar.Name = "btBuscar";
            this.btBuscar.Size = new System.Drawing.Size(75, 23);
            this.btBuscar.TabIndex = 2;
            this.btBuscar.Text = "Buscar";
            this.btBuscar.UseVisualStyleBackColor = true;
            this.btBuscar.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbCPFBUSCAR
            // 
            this.tbCPFBUSCAR.Location = new System.Drawing.Point(66, 57);
            this.tbCPFBUSCAR.Name = "tbCPFBUSCAR";
            this.tbCPFBUSCAR.Size = new System.Drawing.Size(253, 20);
            this.tbCPFBUSCAR.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(106, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Digite o CPF ou selecione o cliente";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // frmBuscarClienteVenda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 361);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbCPFBUSCAR);
            this.Controls.Add(this.btBuscar);
            this.Controls.Add(this.dgClientesCadeneta);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmBuscarClienteVenda";
            this.Text = "Buscar Cliente";
            this.Load += new System.EventHandler(this.frmBuscarClienteVenda_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgClientesCadeneta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgClientesCadeneta;
        private System.Windows.Forms.Button btBuscar;
        private System.Windows.Forms.TextBox tbCPFBUSCAR;
        private System.Windows.Forms.Label label1;
    }
}