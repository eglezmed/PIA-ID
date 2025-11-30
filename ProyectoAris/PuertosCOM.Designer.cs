namespace ProyectoAris {
    partial class PuertosCOM {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing&&(components!=null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.CerrarButton = new System.Windows.Forms.Button();
            this.ReloasButton = new System.Windows.Forms.Button();
            this.infoLabel = new System.Windows.Forms.Label();
            this.groupBoxPuertos = new System.Windows.Forms.GroupBox();
            this.labelColDes = new System.Windows.Forms.Label();
            this.labelColTra = new System.Windows.Forms.Label();
            this.labelColAsc = new System.Windows.Forms.Label();
            this.labelIntDel = new System.Windows.Forms.Label();
            this.labelEst = new System.Windows.Forms.Label();
            this.groupBoxPuertos.SuspendLayout();
            this.SuspendLayout();
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(227, 190);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(4);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(100, 28);
            this.CerrarButton.TabIndex = 6;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.CerrarButton_Click);
            // 
            // ReloasButton
            // 
            this.ReloasButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ReloasButton.Location = new System.Drawing.Point(119, 190);
            this.ReloasButton.Margin = new System.Windows.Forms.Padding(4);
            this.ReloasButton.Name = "ReloasButton";
            this.ReloasButton.Size = new System.Drawing.Size(100, 28);
            this.ReloasButton.TabIndex = 5;
            this.ReloasButton.Text = "Buscar";
            this.ReloasButton.UseVisualStyleBackColor = true;
            this.ReloasButton.Click += new System.EventHandler(this.ReloadButton_Click);
            // 
            // infoLabel
            // 
            this.infoLabel.AutoSize = true;
            this.infoLabel.Location = new System.Drawing.Point(16, 11);
            this.infoLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(97, 16);
            this.infoLabel.TabIndex = 3;
            this.infoLabel.Text = "Buscar puertos";
            // 
            // groupBoxPuertos
            // 
            this.groupBoxPuertos.Controls.Add(this.labelColDes);
            this.groupBoxPuertos.Controls.Add(this.labelColTra);
            this.groupBoxPuertos.Controls.Add(this.labelColAsc);
            this.groupBoxPuertos.Controls.Add(this.labelIntDel);
            this.groupBoxPuertos.Controls.Add(this.labelEst);
            this.groupBoxPuertos.Location = new System.Drawing.Point(19, 41);
            this.groupBoxPuertos.Name = "groupBoxPuertos";
            this.groupBoxPuertos.Size = new System.Drawing.Size(308, 142);
            this.groupBoxPuertos.TabIndex = 4;
            this.groupBoxPuertos.TabStop = false;
            this.groupBoxPuertos.Text = "Puertos";
            // 
            // labelColDes
            // 
            this.labelColDes.AutoSize = true;
            this.labelColDes.Enabled = false;
            this.labelColDes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColDes.Location = new System.Drawing.Point(6, 99);
            this.labelColDes.Name = "labelColDes";
            this.labelColDes.Size = new System.Drawing.Size(156, 20);
            this.labelColDes.TabIndex = 4;
            this.labelColDes.Text = "Colón Descendente";
            // 
            // labelColTra
            // 
            this.labelColTra.AutoSize = true;
            this.labelColTra.Enabled = false;
            this.labelColTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColTra.Location = new System.Drawing.Point(6, 79);
            this.labelColTra.Name = "labelColTra";
            this.labelColTra.Size = new System.Drawing.Size(141, 20);
            this.labelColTra.TabIndex = 3;
            this.labelColTra.Text = "Colón Transverso";
            // 
            // labelColAsc
            // 
            this.labelColAsc.AutoSize = true;
            this.labelColAsc.Enabled = false;
            this.labelColAsc.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColAsc.Location = new System.Drawing.Point(6, 59);
            this.labelColAsc.Name = "labelColAsc";
            this.labelColAsc.Size = new System.Drawing.Size(145, 20);
            this.labelColAsc.TabIndex = 2;
            this.labelColAsc.Text = "Colón Ascendente";
            // 
            // labelIntDel
            // 
            this.labelIntDel.AutoSize = true;
            this.labelIntDel.Enabled = false;
            this.labelIntDel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIntDel.Location = new System.Drawing.Point(6, 39);
            this.labelIntDel.Name = "labelIntDel";
            this.labelIntDel.Size = new System.Drawing.Size(139, 20);
            this.labelIntDel.TabIndex = 1;
            this.labelIntDel.Text = "Intestino Delgado";
            // 
            // labelEst
            // 
            this.labelEst.AutoSize = true;
            this.labelEst.Enabled = false;
            this.labelEst.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEst.Location = new System.Drawing.Point(6, 18);
            this.labelEst.Name = "labelEst";
            this.labelEst.Size = new System.Drawing.Size(84, 20);
            this.labelEst.TabIndex = 0;
            this.labelEst.Text = "Estomago";
            // 
            // PuertosCOM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 233);
            this.ControlBox = false;
            this.Controls.Add(this.groupBoxPuertos);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.ReloasButton);
            this.Controls.Add(this.CerrarButton);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PuertosCOM";
            this.Text = "Puertos COM";
            this.groupBoxPuertos.ResumeLayout(false);
            this.groupBoxPuertos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Button ReloasButton;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.GroupBox groupBoxPuertos;
        private System.Windows.Forms.Label labelEst;
        private System.Windows.Forms.Label labelColDes;
        private System.Windows.Forms.Label labelColTra;
        private System.Windows.Forms.Label labelColAsc;
        private System.Windows.Forms.Label labelIntDel;
    }
}