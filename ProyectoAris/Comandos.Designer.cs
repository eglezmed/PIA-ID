namespace ProyectoAris {
    partial class Comandos {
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
            this.ModuloComboBox = new System.Windows.Forms.ComboBox();
            this.ComandoComboBox = new System.Windows.Forms.ComboBox();
            this.CerrarButton = new System.Windows.Forms.Button();
            this.EnviarButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.maskedTextBox1 = new System.Windows.Forms.MaskedTextBox();
            this.RespuestaLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ModuloComboBox
            // 
            this.ModuloComboBox.FormattingEnabled = true;
            this.ModuloComboBox.Location = new System.Drawing.Point(9, 36);
            this.ModuloComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ModuloComboBox.Name = "ModuloComboBox";
            this.ModuloComboBox.Size = new System.Drawing.Size(202, 21);
            this.ModuloComboBox.TabIndex = 0;
            this.ModuloComboBox.SelectedIndexChanged += new System.EventHandler(this.ModuloComboBox_SelectedIndexChanged);
            // 
            // ComandoComboBox
            // 
            this.ComandoComboBox.FormattingEnabled = true;
            this.ComandoComboBox.Location = new System.Drawing.Point(9, 115);
            this.ComandoComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ComandoComboBox.Name = "ComandoComboBox";
            this.ComandoComboBox.Size = new System.Drawing.Size(202, 21);
            this.ComandoComboBox.TabIndex = 1;
            this.ComandoComboBox.SelectedIndexChanged += new System.EventHandler(this.ComandoComboBox_SelectedIndexChanged);
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(277, 159);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(56, 19);
            this.CerrarButton.TabIndex = 2;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.CerrarButton_Click);
            // 
            // EnviarButton
            // 
            this.EnviarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.EnviarButton.Location = new System.Drawing.Point(216, 159);
            this.EnviarButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.EnviarButton.Name = "EnviarButton";
            this.EnviarButton.Size = new System.Drawing.Size(56, 19);
            this.EnviarButton.TabIndex = 3;
            this.EnviarButton.Text = "Enviar";
            this.EnviarButton.UseVisualStyleBackColor = true;
            this.EnviarButton.Click += new System.EventHandler(this.EnviarButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 7);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Módulo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 80);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Comando";
            // 
            // maskedTextBox1
            // 
            this.maskedTextBox1.Enabled = false;
            this.maskedTextBox1.Location = new System.Drawing.Point(216, 116);
            this.maskedTextBox1.Name = "maskedTextBox1";
            this.maskedTextBox1.Size = new System.Drawing.Size(100, 20);
            this.maskedTextBox1.TabIndex = 6;
            // 
            // RespuestaLabel
            // 
            this.RespuestaLabel.AutoSize = true;
            this.RespuestaLabel.Location = new System.Drawing.Point(12, 152);
            this.RespuestaLabel.Name = "RespuestaLabel";
            this.RespuestaLabel.Size = new System.Drawing.Size(0, 13);
            this.RespuestaLabel.TabIndex = 7;
            // 
            // Comandos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(342, 187);
            this.ControlBox = false;
            this.Controls.Add(this.RespuestaLabel);
            this.Controls.Add(this.maskedTextBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.EnviarButton);
            this.Controls.Add(this.CerrarButton);
            this.Controls.Add(this.ComandoComboBox);
            this.Controls.Add(this.ModuloComboBox);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Comandos";
            this.Text = "Comandos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ModuloComboBox;
        private System.Windows.Forms.ComboBox ComandoComboBox;
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Button EnviarButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox maskedTextBox1;
        private System.Windows.Forms.Label RespuestaLabel;
    }
}