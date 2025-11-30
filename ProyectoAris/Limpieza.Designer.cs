namespace ProyectoAris {
    partial class Limpieza {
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
            this.label1 = new System.Windows.Forms.Label();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.CerrarButton = new System.Windows.Forms.Button();
            this.EncenderButton = new System.Windows.Forms.Button();
            this.ApagarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Seleccione las etapas";
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(12, 41);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(233, 154);
            this.checkedListBox1.TabIndex = 1;
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(253, 225);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(75, 23);
            this.CerrarButton.TabIndex = 2;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.CerrarButton_Click);
            // 
            // EncenderButton
            // 
            this.EncenderButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.EncenderButton.Location = new System.Drawing.Point(172, 225);
            this.EncenderButton.Name = "EncenderButton";
            this.EncenderButton.Size = new System.Drawing.Size(75, 23);
            this.EncenderButton.TabIndex = 3;
            this.EncenderButton.Text = "Encender";
            this.EncenderButton.UseVisualStyleBackColor = true;
            this.EncenderButton.Click += new System.EventHandler(this.EncenderButton_Click);
            // 
            // ApagarButton
            // 
            this.ApagarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ApagarButton.Location = new System.Drawing.Point(91, 225);
            this.ApagarButton.Name = "ApagarButton";
            this.ApagarButton.Size = new System.Drawing.Size(75, 23);
            this.ApagarButton.TabIndex = 4;
            this.ApagarButton.Text = "Apagar";
            this.ApagarButton.UseVisualStyleBackColor = true;
            this.ApagarButton.Click += new System.EventHandler(this.ApagarButton_Click);
            // 
            // Limpieza
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 260);
            this.ControlBox = false;
            this.Controls.Add(this.ApagarButton);
            this.Controls.Add(this.EncenderButton);
            this.Controls.Add(this.CerrarButton);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.label1);
            this.Name = "Limpieza";
            this.Text = "Limpieza";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Button EncenderButton;
        private System.Windows.Forms.Button ApagarButton;
    }
}