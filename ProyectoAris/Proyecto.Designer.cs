namespace ProyectoAris {
    partial class Proyecto {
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
            this.InstitutoTextBox = new System.Windows.Forms.TextBox();
            this.AnotacionesTextBox = new System.Windows.Forms.TextBox();
            this.UsuarioTextBox = new System.Windows.Forms.TextBox();
            this.FechaInicoMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.FechaFinalMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.Guardar_button = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CerrarButton = new System.Windows.Forms.Button();
            this.ClaveTextBox = new System.Windows.Forms.TextBox();
            this.PoblacionTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // InstitutoTextBox
            // 
            this.InstitutoTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.InstitutoTextBox.Location = new System.Drawing.Point(148, 43);
            this.InstitutoTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.InstitutoTextBox.Name = "InstitutoTextBox";
            this.InstitutoTextBox.Size = new System.Drawing.Size(333, 22);
            this.InstitutoTextBox.TabIndex = 0;
            // 
            // AnotacionesTextBox
            // 
            this.AnotacionesTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AnotacionesTextBox.Location = new System.Drawing.Point(148, 235);
            this.AnotacionesTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.AnotacionesTextBox.Multiline = true;
            this.AnotacionesTextBox.Name = "AnotacionesTextBox";
            this.AnotacionesTextBox.Size = new System.Drawing.Size(333, 64);
            this.AnotacionesTextBox.TabIndex = 10;
            // 
            // UsuarioTextBox
            // 
            this.UsuarioTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.UsuarioTextBox.Location = new System.Drawing.Point(148, 75);
            this.UsuarioTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.UsuarioTextBox.Name = "UsuarioTextBox";
            this.UsuarioTextBox.Size = new System.Drawing.Size(333, 22);
            this.UsuarioTextBox.TabIndex = 4;
            // 
            // FechaInicoMaskedTextBox
            // 
            this.FechaInicoMaskedTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FechaInicoMaskedTextBox.Location = new System.Drawing.Point(148, 107);
            this.FechaInicoMaskedTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.FechaInicoMaskedTextBox.Mask = "00/00/0000";
            this.FechaInicoMaskedTextBox.Name = "FechaInicoMaskedTextBox";
            this.FechaInicoMaskedTextBox.Size = new System.Drawing.Size(333, 22);
            this.FechaInicoMaskedTextBox.SkipLiterals = false;
            this.FechaInicoMaskedTextBox.TabIndex = 5;
            this.FechaInicoMaskedTextBox.ValidatingType = typeof(System.DateTime);
            // 
            // FechaFinalMaskedTextBox
            // 
            this.FechaFinalMaskedTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FechaFinalMaskedTextBox.Location = new System.Drawing.Point(148, 139);
            this.FechaFinalMaskedTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.FechaFinalMaskedTextBox.Mask = "00/00/0000";
            this.FechaFinalMaskedTextBox.Name = "FechaFinalMaskedTextBox";
            this.FechaFinalMaskedTextBox.Size = new System.Drawing.Size(333, 22);
            this.FechaFinalMaskedTextBox.TabIndex = 6;
            this.FechaFinalMaskedTextBox.ValidatingType = typeof(System.DateTime);
            // 
            // Guardar_button
            // 
            this.Guardar_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Guardar_button.Location = new System.Drawing.Point(280, 325);
            this.Guardar_button.Margin = new System.Windows.Forms.Padding(4);
            this.Guardar_button.Name = "Guardar_button";
            this.Guardar_button.Size = new System.Drawing.Size(100, 28);
            this.Guardar_button.TabIndex = 11;
            this.Guardar_button.Text = "Guardar";
            this.Guardar_button.UseVisualStyleBackColor = true;
            this.Guardar_button.Click += new System.EventHandler(this.Guardar_button_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(190, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Rellene los datos del proyecto";
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(388, 325);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(4);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(100, 28);
            this.CerrarButton.TabIndex = 12;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.CerrarButton_Click);
            // 
            // ClaveTextBox
            // 
            this.ClaveTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ClaveTextBox.Location = new System.Drawing.Point(148, 171);
            this.ClaveTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.ClaveTextBox.Name = "ClaveTextBox";
            this.ClaveTextBox.Size = new System.Drawing.Size(333, 22);
            this.ClaveTextBox.TabIndex = 8;
            // 
            // PoblacionTextBox
            // 
            this.PoblacionTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PoblacionTextBox.Location = new System.Drawing.Point(148, 203);
            this.PoblacionTextBox.Margin = new System.Windows.Forms.Padding(4);
            this.PoblacionTextBox.Name = "PoblacionTextBox";
            this.PoblacionTextBox.Size = new System.Drawing.Size(333, 22);
            this.PoblacionTextBox.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 47);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Instituto/Empresa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 79);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Usuario";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 116);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Fecha de inicio";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 143);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 16);
            this.label5.TabIndex = 14;
            this.label5.Text = "Fecha final";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 175);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Clave";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 207);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 16);
            this.label7.TabIndex = 16;
            this.label7.Text = "Población";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(15, 239);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 16);
            this.label8.TabIndex = 17;
            this.label8.Text = "Anotaciones";
            // 
            // Proyecto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 366);
            this.ControlBox = false;
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.PoblacionTextBox);
            this.Controls.Add(this.ClaveTextBox);
            this.Controls.Add(this.CerrarButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Guardar_button);
            this.Controls.Add(this.FechaFinalMaskedTextBox);
            this.Controls.Add(this.FechaInicoMaskedTextBox);
            this.Controls.Add(this.UsuarioTextBox);
            this.Controls.Add(this.AnotacionesTextBox);
            this.Controls.Add(this.InstitutoTextBox);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Proyecto";
            this.Text = "Proyecto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox InstitutoTextBox;
        private System.Windows.Forms.TextBox AnotacionesTextBox;
        private System.Windows.Forms.TextBox UsuarioTextBox;
        private System.Windows.Forms.MaskedTextBox FechaInicoMaskedTextBox;
        private System.Windows.Forms.MaskedTextBox FechaFinalMaskedTextBox;
        private System.Windows.Forms.Button Guardar_button;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.TextBox ClaveTextBox;
        private System.Windows.Forms.TextBox PoblacionTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}