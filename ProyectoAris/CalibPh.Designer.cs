namespace ProyectoAris {
    partial class Calib {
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
            this.CalibButton = new System.Windows.Forms.Button();
            this.CerrarButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.pHtextBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // CalibButton
            // 
            this.CalibButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CalibButton.Location = new System.Drawing.Point(195, 162);
            this.CalibButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CalibButton.Name = "CalibButton";
            this.CalibButton.Size = new System.Drawing.Size(75, 23);
            this.CalibButton.TabIndex = 7;
            this.CalibButton.Text = "Calibrar";
            this.CalibButton.UseVisualStyleBackColor = true;
            this.CalibButton.Click += new System.EventHandler(this.Calib_Click);
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(276, 162);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(75, 23);
            this.CerrarButton.TabIndex = 8;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(294, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Marque calibrar cuando la medida se estabilice ";
            // 
            // infoLabel
            // 
            this.infoLabel.AutoSize = true;
            this.infoLabel.Location = new System.Drawing.Point(27, 26);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(56, 16);
            this.infoLabel.TabIndex = 4;
            this.infoLabel.Text = "Nombre";
            // 
            // pHtextBox
            // 
            this.pHtextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pHtextBox.Location = new System.Drawing.Point(29, 46);
            this.pHtextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pHtextBox.Multiline = true;
            this.pHtextBox.Name = "pHtextBox";
            this.pHtextBox.Size = new System.Drawing.Size(321, 111);
            this.pHtextBox.TabIndex = 6;
            this.pHtextBox.TabStop = false;
            // 
            // Calib
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(363, 198);
            this.ControlBox = false;
            this.Controls.Add(this.pHtextBox);
            this.Controls.Add(this.infoLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CerrarButton);
            this.Controls.Add(this.CalibButton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Calib";
            this.Text = "Calibración ph";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CalibButton;
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.TextBox pHtextBox;
    }
}