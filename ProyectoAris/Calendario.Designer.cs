namespace ProyectoAris {
    partial class Calendario {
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
            this.dataGridViewCalendario = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Módulo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoraInicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tiempo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Trasvase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PhMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estabilizar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkBoxEstablizar = new System.Windows.Forms.CheckBox();
            this.textBoxPhMax = new System.Windows.Forms.TextBox();
            this.textBoxPhMin = new System.Windows.Forms.TextBox();
            this.textBoxTrasvase = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonGuardar = new System.Windows.Forms.Button();
            this.maskedTextBoxDuracion = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePickerHora = new System.Windows.Forms.DateTimePicker();
            this.comboBoxModulo = new System.Windows.Forms.ComboBox();
            this.Modulo = new System.Windows.Forms.Label();
            this.buttonBorrar = new System.Windows.Forms.Button();
            this.buttonCerrar = new System.Windows.Forms.Button();
            this.Micalendario = new CalendarioPersonal();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCalendario)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewCalendario
            // 
            this.dataGridViewCalendario.AllowUserToAddRows = false;
            this.dataGridViewCalendario.AllowUserToDeleteRows = false;
            this.dataGridViewCalendario.CausesValidation = false;
            this.dataGridViewCalendario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCalendario.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.Módulo,
            this.HoraInicio,
            this.Tiempo,
            this.Trasvase,
            this.PhMin,
            this.PhMax,
            this.Estabilizar});
            this.dataGridViewCalendario.Location = new System.Drawing.Point(12, 305);
            this.dataGridViewCalendario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridViewCalendario.MultiSelect = false;
            this.dataGridViewCalendario.Name = "dataGridViewCalendario";
            this.dataGridViewCalendario.ReadOnly = true;
            this.dataGridViewCalendario.RowHeadersWidth = 51;
            this.dataGridViewCalendario.RowTemplate.Height = 24;
            this.dataGridViewCalendario.Size = new System.Drawing.Size(752, 210);
            this.dataGridViewCalendario.TabIndex = 2;
            this.dataGridViewCalendario.TabStop = false;
            // 
            // id
            // 
            this.id.HeaderText = "id";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.Visible = false;
            this.id.Width = 60;
            // 
            // Módulo
            // 
            this.Módulo.HeaderText = "Módulo";
            this.Módulo.MinimumWidth = 6;
            this.Módulo.Name = "Módulo";
            this.Módulo.ReadOnly = true;
            this.Módulo.Width = 120;
            // 
            // HoraInicio
            // 
            this.HoraInicio.HeaderText = "Hora Inicio";
            this.HoraInicio.MinimumWidth = 6;
            this.HoraInicio.Name = "HoraInicio";
            this.HoraInicio.ReadOnly = true;
            this.HoraInicio.Width = 60;
            // 
            // Tiempo
            // 
            this.Tiempo.HeaderText = "Tiempo Duración";
            this.Tiempo.MinimumWidth = 6;
            this.Tiempo.Name = "Tiempo";
            this.Tiempo.ReadOnly = true;
            this.Tiempo.Width = 60;
            // 
            // Trasvase
            // 
            this.Trasvase.HeaderText = "Tiempo Trasvase";
            this.Trasvase.MinimumWidth = 6;
            this.Trasvase.Name = "Trasvase";
            this.Trasvase.ReadOnly = true;
            this.Trasvase.Width = 60;
            // 
            // PhMin
            // 
            this.PhMin.HeaderText = "PhMin";
            this.PhMin.MinimumWidth = 6;
            this.PhMin.Name = "PhMin";
            this.PhMin.ReadOnly = true;
            this.PhMin.Width = 60;
            // 
            // PhMax
            // 
            this.PhMax.HeaderText = "PhMax";
            this.PhMax.MinimumWidth = 6;
            this.PhMax.Name = "PhMax";
            this.PhMax.ReadOnly = true;
            this.PhMax.Width = 60;
            // 
            // Estabilizar
            // 
            this.Estabilizar.HeaderText = "Estabilizar";
            this.Estabilizar.MinimumWidth = 6;
            this.Estabilizar.Name = "Estabilizar";
            this.Estabilizar.ReadOnly = true;
            this.Estabilizar.Width = 90;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.checkBoxEstablizar);
            this.panel1.Controls.Add(this.textBoxPhMax);
            this.panel1.Controls.Add(this.textBoxPhMin);
            this.panel1.Controls.Add(this.textBoxTrasvase);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.buttonGuardar);
            this.panel1.Controls.Add(this.maskedTextBoxDuracion);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dateTimePickerHora);
            this.panel1.Controls.Add(this.comboBoxModulo);
            this.panel1.Controls.Add(this.Modulo);
            this.panel1.Location = new System.Drawing.Point(483, 18);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(281, 268);
            this.panel1.TabIndex = 1;
            // 
            // checkBoxEstablizar
            // 
            this.checkBoxEstablizar.AutoSize = true;
            this.checkBoxEstablizar.Location = new System.Drawing.Point(6, 183);
            this.checkBoxEstablizar.Name = "checkBoxEstablizar";
            this.checkBoxEstablizar.Size = new System.Drawing.Size(169, 20);
            this.checkBoxEstablizar.TabIndex = 17;
            this.checkBoxEstablizar.Text = "Continuar Estabilizando";
            this.checkBoxEstablizar.UseVisualStyleBackColor = true;
            // 
            // textBoxPhMax
            // 
            this.textBoxPhMax.Location = new System.Drawing.Point(191, 146);
            this.textBoxPhMax.Name = "textBoxPhMax";
            this.textBoxPhMax.Size = new System.Drawing.Size(64, 22);
            this.textBoxPhMax.TabIndex = 8;
            // 
            // textBoxPhMin
            // 
            this.textBoxPhMin.Location = new System.Drawing.Point(56, 146);
            this.textBoxPhMin.Name = "textBoxPhMin";
            this.textBoxPhMin.Size = new System.Drawing.Size(64, 22);
            this.textBoxPhMin.TabIndex = 7;
            // 
            // textBoxTrasvase
            // 
            this.textBoxTrasvase.Location = new System.Drawing.Point(95, 105);
            this.textBoxTrasvase.Name = "textBoxTrasvase";
            this.textBoxTrasvase.Size = new System.Drawing.Size(160, 22);
            this.textBoxTrasvase.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(135, 149);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 16);
            this.label5.TabIndex = 16;
            this.label5.Text = "Ph Max";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 149);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Ph Min";
            // 
            // buttonGuardar
            // 
            this.buttonGuardar.Location = new System.Drawing.Point(177, 236);
            this.buttonGuardar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonGuardar.Name = "buttonGuardar";
            this.buttonGuardar.Size = new System.Drawing.Size(100, 28);
            this.buttonGuardar.TabIndex = 9;
            this.buttonGuardar.Text = "Guardar";
            this.buttonGuardar.UseVisualStyleBackColor = true;
            this.buttonGuardar.Click += new System.EventHandler(this.ButtonGuardar_Click);
            // 
            // maskedTextBoxDuracion
            // 
            this.maskedTextBoxDuracion.Location = new System.Drawing.Point(95, 75);
            this.maskedTextBoxDuracion.Margin = new System.Windows.Forms.Padding(4);
            this.maskedTextBoxDuracion.Mask = "00:00:00";
            this.maskedTextBoxDuracion.Name = "maskedTextBoxDuracion";
            this.maskedTextBoxDuracion.Size = new System.Drawing.Size(160, 22);
            this.maskedTextBoxDuracion.TabIndex = 5;
            this.maskedTextBoxDuracion.Text = "010000";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Trasvase (ml)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Duración";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Inicio";
            // 
            // dateTimePickerHora
            // 
            this.dateTimePickerHora.CustomFormat = "HH:mm:ss";
            this.dateTimePickerHora.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerHora.Location = new System.Drawing.Point(95, 45);
            this.dateTimePickerHora.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateTimePickerHora.Name = "dateTimePickerHora";
            this.dateTimePickerHora.ShowUpDown = true;
            this.dateTimePickerHora.Size = new System.Drawing.Size(160, 22);
            this.dateTimePickerHora.TabIndex = 3;
            // 
            // comboBoxModulo
            // 
            this.comboBoxModulo.FormattingEnabled = true;
            this.comboBoxModulo.Items.AddRange(new object[] {
            "Estomago",
            "Intestino Delgado",
            "Colón Ascendente",
            "Colón Transverso",
            "Colón Descendente"});
            this.comboBoxModulo.Location = new System.Drawing.Point(95, 10);
            this.comboBoxModulo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboBoxModulo.Name = "comboBoxModulo";
            this.comboBoxModulo.Size = new System.Drawing.Size(160, 24);
            this.comboBoxModulo.TabIndex = 1;
            this.comboBoxModulo.SelectedIndexChanged += new System.EventHandler(this.ComboBoxModulo_SelectedIndexChanged);
            // 
            // Modulo
            // 
            this.Modulo.AutoSize = true;
            this.Modulo.Location = new System.Drawing.Point(3, 13);
            this.Modulo.Name = "Modulo";
            this.Modulo.Size = new System.Drawing.Size(52, 16);
            this.Modulo.TabIndex = 0;
            this.Modulo.Text = "Modulo";
            // 
            // buttonBorrar
            // 
            this.buttonBorrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonBorrar.Location = new System.Drawing.Point(771, 448);
            this.buttonBorrar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonBorrar.Name = "buttonBorrar";
            this.buttonBorrar.Size = new System.Drawing.Size(100, 28);
            this.buttonBorrar.TabIndex = 12;
            this.buttonBorrar.Text = "Borrar";
            this.buttonBorrar.UseVisualStyleBackColor = true;
            this.buttonBorrar.Click += new System.EventHandler(this.ButtonBorrar_Click);
            // 
            // buttonCerrar
            // 
            this.buttonCerrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCerrar.Location = new System.Drawing.Point(771, 483);
            this.buttonCerrar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCerrar.Name = "buttonCerrar";
            this.buttonCerrar.Size = new System.Drawing.Size(100, 28);
            this.buttonCerrar.TabIndex = 13;
            this.buttonCerrar.Text = "Cerrar";
            this.buttonCerrar.UseVisualStyleBackColor = true;
            this.buttonCerrar.Click += new System.EventHandler(this.ButtonCerrar_Click);
            // 
            // Micalendario
            // 
            this.Micalendario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Micalendario.Location = new System.Drawing.Point(15, 18);
            this.Micalendario.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
            this.Micalendario.MaxSelectionCount = 1;
            this.Micalendario.MinDate = new System.DateTime(2000, 1, 1, 0, 0, 0, 0);
            this.Micalendario.Name = "Micalendario";
            this.Micalendario.ShowToday = false;
            this.Micalendario.TabIndex = 0;
            this.Micalendario.TabStop = false;
            this.Micalendario.TitleBackColor = System.Drawing.Color.DarkSlateGray;
            this.Micalendario.TitleForeColor = System.Drawing.SystemColors.Control;
            this.Micalendario.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.MonthCalendar_DateChanged);
            // 
            // Calendario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(887, 526);
            this.ControlBox = false;
            this.Controls.Add(this.buttonCerrar);
            this.Controls.Add(this.buttonBorrar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dataGridViewCalendario);
            this.Controls.Add(this.Micalendario);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Calendario";
            this.Text = "Calendario";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCalendario)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CalendarioPersonal Micalendario;
        private System.Windows.Forms.DataGridView dataGridViewCalendario;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxModulo;
        private System.Windows.Forms.Label Modulo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePickerHora;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonGuardar;
        private System.Windows.Forms.MaskedTextBox maskedTextBoxDuracion;
        private System.Windows.Forms.Button buttonBorrar;
        private System.Windows.Forms.Button buttonCerrar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxPhMax;
        private System.Windows.Forms.TextBox textBoxPhMin;
        private System.Windows.Forms.TextBox textBoxTrasvase;
        private System.Windows.Forms.CheckBox checkBoxEstablizar;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Módulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoraInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tiempo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Trasvase;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn PhMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estabilizar;
    }
}