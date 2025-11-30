namespace ProyectoAris {
    partial class Importar {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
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
            this.buttonCerrar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkBoxColonDescendente = new System.Windows.Forms.CheckBox();
            this.checkBoxColonTransverso = new System.Windows.Forms.CheckBox();
            this.checkBoxColonAscendente = new System.Windows.Forms.CheckBox();
            this.checkBoxIntestinoDelgado = new System.Windows.Forms.CheckBox();
            this.checkBoxEstomago = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonImportar = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonCerrar
            // 
            this.buttonCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCerrar.Location = new System.Drawing.Point(219, 245);
            this.buttonCerrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonCerrar.Name = "buttonCerrar";
            this.buttonCerrar.Size = new System.Drawing.Size(75, 23);
            this.buttonCerrar.TabIndex = 9;
            this.buttonCerrar.Text = "Cerrar";
            this.buttonCerrar.UseVisualStyleBackColor = true;
            this.buttonCerrar.Click += new System.EventHandler(this.ButtonCerrar_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.checkBoxColonDescendente);
            this.panel1.Controls.Add(this.checkBoxColonTransverso);
            this.panel1.Controls.Add(this.checkBoxColonAscendente);
            this.panel1.Controls.Add(this.checkBoxIntestinoDelgado);
            this.panel1.Controls.Add(this.checkBoxEstomago);
            this.panel1.Location = new System.Drawing.Point(12, 46);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(197, 170);
            this.panel1.TabIndex = 1;
            // 
            // checkBoxColonDescendente
            // 
            this.checkBoxColonDescendente.AutoSize = true;
            this.checkBoxColonDescendente.Enabled = false;
            this.checkBoxColonDescendente.Location = new System.Drawing.Point(3, 107);
            this.checkBoxColonDescendente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxColonDescendente.Name = "checkBoxColonDescendente";
            this.checkBoxColonDescendente.Size = new System.Drawing.Size(148, 20);
            this.checkBoxColonDescendente.TabIndex = 6;
            this.checkBoxColonDescendente.Text = "Colón Descendente";
            this.checkBoxColonDescendente.UseVisualStyleBackColor = true;
            // 
            // checkBoxColonTransverso
            // 
            this.checkBoxColonTransverso.AutoSize = true;
            this.checkBoxColonTransverso.Enabled = false;
            this.checkBoxColonTransverso.Location = new System.Drawing.Point(3, 81);
            this.checkBoxColonTransverso.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxColonTransverso.Name = "checkBoxColonTransverso";
            this.checkBoxColonTransverso.Size = new System.Drawing.Size(129, 20);
            this.checkBoxColonTransverso.TabIndex = 5;
            this.checkBoxColonTransverso.Text = "Colón Trasverso";
            this.checkBoxColonTransverso.UseVisualStyleBackColor = true;
            // 
            // checkBoxColonAscendente
            // 
            this.checkBoxColonAscendente.AutoSize = true;
            this.checkBoxColonAscendente.Enabled = false;
            this.checkBoxColonAscendente.Location = new System.Drawing.Point(3, 55);
            this.checkBoxColonAscendente.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxColonAscendente.Name = "checkBoxColonAscendente";
            this.checkBoxColonAscendente.Size = new System.Drawing.Size(139, 20);
            this.checkBoxColonAscendente.TabIndex = 4;
            this.checkBoxColonAscendente.Text = "Colón Ascendente";
            this.checkBoxColonAscendente.UseVisualStyleBackColor = true;
            // 
            // checkBoxIntestinoDelgado
            // 
            this.checkBoxIntestinoDelgado.AutoSize = true;
            this.checkBoxIntestinoDelgado.Enabled = false;
            this.checkBoxIntestinoDelgado.Location = new System.Drawing.Point(3, 30);
            this.checkBoxIntestinoDelgado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxIntestinoDelgado.Name = "checkBoxIntestinoDelgado";
            this.checkBoxIntestinoDelgado.Size = new System.Drawing.Size(134, 20);
            this.checkBoxIntestinoDelgado.TabIndex = 3;
            this.checkBoxIntestinoDelgado.Text = "Intestino Delgado";
            this.checkBoxIntestinoDelgado.UseVisualStyleBackColor = true;
            // 
            // checkBoxEstomago
            // 
            this.checkBoxEstomago.AutoSize = true;
            this.checkBoxEstomago.Enabled = false;
            this.checkBoxEstomago.Location = new System.Drawing.Point(3, 2);
            this.checkBoxEstomago.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.checkBoxEstomago.Name = "checkBoxEstomago";
            this.checkBoxEstomago.Size = new System.Drawing.Size(91, 20);
            this.checkBoxEstomago.TabIndex = 2;
            this.checkBoxEstomago.Text = "Estomago";
            this.checkBoxEstomago.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Seleccione módulos para importar calibración";
            // 
            // buttonImportar
            // 
            this.buttonImportar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImportar.Location = new System.Drawing.Point(139, 245);
            this.buttonImportar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonImportar.Name = "buttonImportar";
            this.buttonImportar.Size = new System.Drawing.Size(75, 23);
            this.buttonImportar.TabIndex = 8;
            this.buttonImportar.Text = "Importar";
            this.buttonImportar.UseVisualStyleBackColor = true;
            this.buttonImportar.Click += new System.EventHandler(this.ButtonImportar_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Importar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(307, 281);
            this.ControlBox = false;
            this.Controls.Add(this.buttonImportar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonCerrar);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Importar";
            this.Text = "Importar";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonCerrar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox checkBoxColonDescendente;
        private System.Windows.Forms.CheckBox checkBoxColonTransverso;
        private System.Windows.Forms.CheckBox checkBoxColonAscendente;
        private System.Windows.Forms.CheckBox checkBoxIntestinoDelgado;
        private System.Windows.Forms.CheckBox checkBoxEstomago;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonImportar;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}