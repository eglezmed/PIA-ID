namespace ProyectoAris {
    partial class Ajustes {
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RefButton = new System.Windows.Forms.Button();
            this.ButtonMantenimiento = new System.Windows.Forms.Button();
            this.GuardarButton = new System.Windows.Forms.Button();
            this.TrasvaseButton = new System.Windows.Forms.Button();
            this.ProyectoButton = new System.Windows.Forms.Button();
            this.CalibracionButton = new System.Windows.Forms.Button();
            this.ResidenciasButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CerrarButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.RefButton);
            this.groupBox1.Controls.Add(this.ButtonMantenimiento);
            this.groupBox1.Controls.Add(this.GuardarButton);
            this.groupBox1.Controls.Add(this.TrasvaseButton);
            this.groupBox1.Controls.Add(this.ProyectoButton);
            this.groupBox1.Controls.Add(this.CalibracionButton);
            this.groupBox1.Controls.Add(this.ResidenciasButton);
            this.groupBox1.Location = new System.Drawing.Point(12, 30);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(573, 376);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Ajustes";
            // 
            // RefButton
            // 
            this.RefButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.RefButton.Location = new System.Drawing.Point(3, 317);
            this.RefButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.RefButton.Name = "RefButton";
            this.RefButton.Size = new System.Drawing.Size(567, 50);
            this.RefButton.TabIndex = 7;
            this.RefButton.Text = "Referencias Ph";
            this.RefButton.UseVisualStyleBackColor = true;
            this.RefButton.Click += new System.EventHandler(this.RefButton_Click);
            // 
            // ButtonMantenimiento
            // 
            this.ButtonMantenimiento.Dock = System.Windows.Forms.DockStyle.Top;
            this.ButtonMantenimiento.Location = new System.Drawing.Point(3, 267);
            this.ButtonMantenimiento.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ButtonMantenimiento.Name = "ButtonMantenimiento";
            this.ButtonMantenimiento.Size = new System.Drawing.Size(567, 50);
            this.ButtonMantenimiento.TabIndex = 6;
            this.ButtonMantenimiento.Text = "Mantenimiento";
            this.ButtonMantenimiento.UseVisualStyleBackColor = true;
            this.ButtonMantenimiento.Click += new System.EventHandler(this.LimpiezaButton_Click);
            // 
            // GuardarButton
            // 
            this.GuardarButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.GuardarButton.Location = new System.Drawing.Point(3, 217);
            this.GuardarButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GuardarButton.Name = "GuardarButton";
            this.GuardarButton.Size = new System.Drawing.Size(567, 50);
            this.GuardarButton.TabIndex = 5;
            this.GuardarButton.Text = "Exportar Excel";
            this.GuardarButton.UseVisualStyleBackColor = true;
            this.GuardarButton.Click += new System.EventHandler(this.GuardarButton_Click);
            // 
            // TrasvaseButton
            // 
            this.TrasvaseButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.TrasvaseButton.Location = new System.Drawing.Point(3, 167);
            this.TrasvaseButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TrasvaseButton.Name = "TrasvaseButton";
            this.TrasvaseButton.Size = new System.Drawing.Size(567, 50);
            this.TrasvaseButton.TabIndex = 4;
            this.TrasvaseButton.Text = "Trasvase";
            this.TrasvaseButton.UseVisualStyleBackColor = true;
            this.TrasvaseButton.Click += new System.EventHandler(this.TrasvaseButton_Click);
            // 
            // ProyectoButton
            // 
            this.ProyectoButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.ProyectoButton.Location = new System.Drawing.Point(3, 117);
            this.ProyectoButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ProyectoButton.Name = "ProyectoButton";
            this.ProyectoButton.Size = new System.Drawing.Size(567, 50);
            this.ProyectoButton.TabIndex = 3;
            this.ProyectoButton.Text = "Proyecto";
            this.ProyectoButton.UseVisualStyleBackColor = true;
            this.ProyectoButton.Click += new System.EventHandler(this.Proyecto_Click);
            // 
            // CalibracionButton
            // 
            this.CalibracionButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.CalibracionButton.Location = new System.Drawing.Point(3, 67);
            this.CalibracionButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CalibracionButton.Name = "CalibracionButton";
            this.CalibracionButton.Size = new System.Drawing.Size(567, 50);
            this.CalibracionButton.TabIndex = 2;
            this.CalibracionButton.Text = "Calibración";
            this.CalibracionButton.UseVisualStyleBackColor = true;
            this.CalibracionButton.Click += new System.EventHandler(this.Calibracion_Click);
            // 
            // ResidenciasButton
            // 
            this.ResidenciasButton.Dock = System.Windows.Forms.DockStyle.Top;
            this.ResidenciasButton.Location = new System.Drawing.Point(3, 17);
            this.ResidenciasButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ResidenciasButton.Name = "ResidenciasButton";
            this.ResidenciasButton.Size = new System.Drawing.Size(567, 50);
            this.ResidenciasButton.TabIndex = 0;
            this.ResidenciasButton.Text = "Residencias";
            this.ResidenciasButton.UseVisualStyleBackColor = true;
            this.ResidenciasButton.Click += new System.EventHandler(this.Residencias_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(464, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Seleccione algún tipo de ajuste  para mostrar las opciones correspondientes";
            // 
            // CerrarButton
            // 
            this.CerrarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarButton.Location = new System.Drawing.Point(509, 430);
            this.CerrarButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.CerrarButton.Name = "CerrarButton";
            this.CerrarButton.Size = new System.Drawing.Size(75, 25);
            this.CerrarButton.TabIndex = 1;
            this.CerrarButton.Text = "Cerrar";
            this.CerrarButton.UseVisualStyleBackColor = true;
            this.CerrarButton.Click += new System.EventHandler(this.Cerrar_Click);
            // 
            // Ajustes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 466);
            this.ControlBox = false;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CerrarButton);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Ajustes";
            this.ShowIcon = false;
            this.Text = "Ajustes";
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button ProyectoButton;
        private System.Windows.Forms.Button CalibracionButton;
        private System.Windows.Forms.Button ResidenciasButton;
        private System.Windows.Forms.Button CerrarButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button TrasvaseButton;
        private System.Windows.Forms.Button GuardarButton;
        private System.Windows.Forms.Button ButtonMantenimiento;
        private System.Windows.Forms.Button RefButton;
    }
}