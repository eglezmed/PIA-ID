namespace ProyectoAris {
    partial class Trasvase {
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
            this.GuardarButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.trasvaseControlUser1 = new ProyectoAris.TrasvaseControlUser();
            this.trasvaseControlUser2 = new ProyectoAris.TrasvaseControlUser();
            this.trasvaseControlUser3 = new ProyectoAris.TrasvaseControlUser();
            this.trasvaseControlUser4 = new ProyectoAris.TrasvaseControlUser();
            this.trasvaseControlUser5 = new ProyectoAris.TrasvaseControlUser();
            this.SuspendLayout();
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(245, 578);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.CerrarButton.Size = new System.Drawing.Size(75, 23);
            this.CerrarButton.TabIndex = 7;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.CerrarButton_Click_1);
            // 
            // GuardarButton
            // 
            this.GuardarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.GuardarButton.Location = new System.Drawing.Point(165, 578);
            this.GuardarButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GuardarButton.Name = "GuardarButton";
            this.GuardarButton.Size = new System.Drawing.Size(75, 23);
            this.GuardarButton.TabIndex = 8;
            this.GuardarButton.Text = "Guardar";
            this.GuardarButton.UseVisualStyleBackColor = true;
            this.GuardarButton.Click += new System.EventHandler(this.GuardarButton_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(257, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Ajuste de Trasvase, tiempo de activación ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "y contracciones por hora";
            // 
            // trasvaseControlUser1
            // 
            this.trasvaseControlUser1.Location = new System.Drawing.Point(11, 55);
            this.trasvaseControlUser1.Name = "trasvaseControlUser1";
            this.trasvaseControlUser1.Size = new System.Drawing.Size(290, 96);
            this.trasvaseControlUser1.TabIndex = 11;
            // 
            // trasvaseControlUser2
            // 
            this.trasvaseControlUser2.Location = new System.Drawing.Point(12, 157);
            this.trasvaseControlUser2.Name = "trasvaseControlUser2";
            this.trasvaseControlUser2.Size = new System.Drawing.Size(290, 96);
            this.trasvaseControlUser2.TabIndex = 12;
            // 
            // trasvaseControlUser3
            // 
            this.trasvaseControlUser3.Location = new System.Drawing.Point(12, 259);
            this.trasvaseControlUser3.Name = "trasvaseControlUser3";
            this.trasvaseControlUser3.Size = new System.Drawing.Size(290, 96);
            this.trasvaseControlUser3.TabIndex = 13;
            // 
            // trasvaseControlUser4
            // 
            this.trasvaseControlUser4.Location = new System.Drawing.Point(12, 361);
            this.trasvaseControlUser4.Name = "trasvaseControlUser4";
            this.trasvaseControlUser4.Size = new System.Drawing.Size(290, 96);
            this.trasvaseControlUser4.TabIndex = 14;
            // 
            // trasvaseControlUser5
            // 
            this.trasvaseControlUser5.Location = new System.Drawing.Point(11, 463);
            this.trasvaseControlUser5.Name = "trasvaseControlUser5";
            this.trasvaseControlUser5.Size = new System.Drawing.Size(290, 96);
            this.trasvaseControlUser5.TabIndex = 15;
            // 
            // Trasvase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 615);
            this.ControlBox = false;
            this.Controls.Add(this.trasvaseControlUser5);
            this.Controls.Add(this.trasvaseControlUser4);
            this.Controls.Add(this.trasvaseControlUser3);
            this.Controls.Add(this.trasvaseControlUser2);
            this.Controls.Add(this.trasvaseControlUser1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.GuardarButton);
            this.Controls.Add(this.CerrarButton);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Trasvase";
            this.Text = "Trasvase";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Button GuardarButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private TrasvaseControlUser trasvaseControlUser1;
        private TrasvaseControlUser trasvaseControlUser2;
        private TrasvaseControlUser trasvaseControlUser3;
        private TrasvaseControlUser trasvaseControlUser4;
        private TrasvaseControlUser trasvaseControlUser5;
    }
}