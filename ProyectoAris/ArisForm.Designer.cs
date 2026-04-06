namespace ProyectoAris {
    partial class ArisForm {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing) {
            if (disposing&&(components!=null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArisForm));
            this.timerCalendario = new System.Windows.Forms.Timer(this.components);
            this.menuStripP = new System.Windows.Forms.MenuStrip();
            this.puertosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calendarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configuracionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.poyectoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.residenciasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportarExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mantenimientoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calibarTemperaturaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calibracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.referenciasPhToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.trasvaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainerPrincipal = new System.Windows.Forms.SplitContainer();
            this.ProyectoLabel = new System.Windows.Forms.Label();
            this.buttonTerminar = new System.Windows.Forms.Button();
            this.buttonStopAll = new System.Windows.Forms.Button();
            this.buttonExpand = new System.Windows.Forms.Button();
            this.controlReactores5 = new ProyectoAris.ControlReactores();
            this.controlReactores4 = new ProyectoAris.ControlReactores();
            this.controlReactores3 = new ProyectoAris.ControlReactores();
            this.controlReactores2 = new ProyectoAris.ControlReactores();
            this.controlReactores1 = new ProyectoAris.ControlReactores();
            this.toolTipP = new System.Windows.Forms.ToolTip(this.components);
            this.menuStripP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPrincipal)).BeginInit();
            this.splitContainerPrincipal.Panel1.SuspendLayout();
            this.splitContainerPrincipal.Panel2.SuspendLayout();
            this.splitContainerPrincipal.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerCalendario
            // 
            this.timerCalendario.Enabled = true;
            this.timerCalendario.Interval = 1000;
            this.timerCalendario.Tick += new System.EventHandler(this.TimerCalendario_Tick);
            // 
            // menuStripP
            // 
            this.menuStripP.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripP.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.puertosToolStripMenuItem,
            this.calendarioToolStripMenuItem,
            this.configuracionesToolStripMenuItem});
            this.menuStripP.Location = new System.Drawing.Point(0, 0);
            this.menuStripP.Name = "menuStripP";
            this.menuStripP.Size = new System.Drawing.Size(1262, 33);
            this.menuStripP.TabIndex = 0;
            this.menuStripP.Text = "menuStrip1";
            // 
            // puertosToolStripMenuItem
            // 
            this.puertosToolStripMenuItem.Image = global::ProyectoAris.Properties.Resources.cable_vga;
            this.puertosToolStripMenuItem.Name = "puertosToolStripMenuItem";
            this.puertosToolStripMenuItem.Size = new System.Drawing.Size(108, 29);
            this.puertosToolStripMenuItem.Text = "Puertos";
            this.puertosToolStripMenuItem.Click += new System.EventHandler(this.PuertoButton_Click);
            // 
            // calendarioToolStripMenuItem
            // 
            this.calendarioToolStripMenuItem.Image = global::ProyectoAris.Properties.Resources.calendar;
            this.calendarioToolStripMenuItem.Name = "calendarioToolStripMenuItem";
            this.calendarioToolStripMenuItem.Size = new System.Drawing.Size(132, 29);
            this.calendarioToolStripMenuItem.Text = "Calendario";
            this.calendarioToolStripMenuItem.Click += new System.EventHandler(this.ButtonCalendar_Click);
            // 
            // configuracionesToolStripMenuItem
            // 
            this.configuracionesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.poyectoToolStripMenuItem,
            this.residenciasToolStripMenuItem,
            this.exportarExcelToolStripMenuItem,
            this.mantenimientoToolStripMenuItem,
            this.calibarTemperaturaToolStripMenuItem,
            this.calibracionToolStripMenuItem,
            this.referenciasPhToolStripMenuItem,
            this.trasvaseToolStripMenuItem});
            this.configuracionesToolStripMenuItem.Image = global::ProyectoAris.Properties.Resources.configuraciones;
            this.configuracionesToolStripMenuItem.Name = "configuracionesToolStripMenuItem";
            this.configuracionesToolStripMenuItem.Size = new System.Drawing.Size(176, 29);
            this.configuracionesToolStripMenuItem.Text = "Configuraciones";
            // 
            // poyectoToolStripMenuItem
            // 
            this.poyectoToolStripMenuItem.Name = "poyectoToolStripMenuItem";
            this.poyectoToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.poyectoToolStripMenuItem.Text = "Proyecto";
            this.poyectoToolStripMenuItem.Click += new System.EventHandler(this.PoyectoToolStripMenuItem_Click);
            // 
            // residenciasToolStripMenuItem
            // 
            this.residenciasToolStripMenuItem.Name = "residenciasToolStripMenuItem";
            this.residenciasToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.residenciasToolStripMenuItem.Text = "Residencias";
            this.residenciasToolStripMenuItem.Click += new System.EventHandler(this.ResidenciasToolStripMenuItem_Click);
            // 
            // exportarExcelToolStripMenuItem
            // 
            this.exportarExcelToolStripMenuItem.Name = "exportarExcelToolStripMenuItem";
            this.exportarExcelToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.exportarExcelToolStripMenuItem.Text = "Exportar Excel";
            this.exportarExcelToolStripMenuItem.Click += new System.EventHandler(this.ExportarExcelToolStripMenuItem_Click);
            // 
            // mantenimientoToolStripMenuItem
            // 
            this.mantenimientoToolStripMenuItem.Name = "mantenimientoToolStripMenuItem";
            this.mantenimientoToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.mantenimientoToolStripMenuItem.Text = "Mantenimiento";
            this.mantenimientoToolStripMenuItem.Click += new System.EventHandler(this.MantenimientoToolStripMenuItem_Click);
            // 
            // calibarTemperaturaToolStripMenuItem
            // 
            this.calibarTemperaturaToolStripMenuItem.Name = "calibarTemperaturaToolStripMenuItem";
            this.calibarTemperaturaToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.calibarTemperaturaToolStripMenuItem.Text = "Calibrar Temperatura";
            this.calibarTemperaturaToolStripMenuItem.Click += new System.EventHandler(this.CalibarTemperaturaToolStripMenuItem_Click);
            // 
            // calibracionToolStripMenuItem
            // 
            this.calibracionToolStripMenuItem.Name = "calibracionToolStripMenuItem";
            this.calibracionToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.calibracionToolStripMenuItem.Text = "Calibrar Ph";
            this.calibracionToolStripMenuItem.Click += new System.EventHandler(this.CalibracionToolStripMenuItem_Click);
            // 
            // referenciasPhToolStripMenuItem
            // 
            this.referenciasPhToolStripMenuItem.Name = "referenciasPhToolStripMenuItem";
            this.referenciasPhToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.referenciasPhToolStripMenuItem.Text = "Referencias Ph";
            this.referenciasPhToolStripMenuItem.Click += new System.EventHandler(this.ReferenciasPhToolStripMenuItem_Click);
            // 
            // trasvaseToolStripMenuItem
            // 
            this.trasvaseToolStripMenuItem.Name = "trasvaseToolStripMenuItem";
            this.trasvaseToolStripMenuItem.Size = new System.Drawing.Size(277, 34);
            this.trasvaseToolStripMenuItem.Text = "Trasvase";
            this.trasvaseToolStripMenuItem.Click += new System.EventHandler(this.TrasvaseToolStripMenuItem_Click_1);
            // 
            // splitContainerPrincipal
            // 
            this.splitContainerPrincipal.Location = new System.Drawing.Point(0, 28);
            this.splitContainerPrincipal.Name = "splitContainerPrincipal";
            // 
            // splitContainerPrincipal.Panel1
            // 
            this.splitContainerPrincipal.Panel1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.splitContainerPrincipal.Panel1.Controls.Add(this.ProyectoLabel);
            this.splitContainerPrincipal.Panel1.Controls.Add(this.buttonTerminar);
            this.splitContainerPrincipal.Panel1Collapsed = true;
            // 
            // splitContainerPrincipal.Panel2
            // 
            this.splitContainerPrincipal.Panel2.Controls.Add(this.buttonStopAll);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.buttonExpand);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.controlReactores5);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.controlReactores4);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.controlReactores3);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.controlReactores2);
            this.splitContainerPrincipal.Panel2.Controls.Add(this.controlReactores1);
            this.splitContainerPrincipal.Size = new System.Drawing.Size(1260, 920);
            this.splitContainerPrincipal.SplitterDistance = 250;
            this.splitContainerPrincipal.TabIndex = 1;
            // 
            // ProyectoLabel
            // 
            this.ProyectoLabel.AutoSize = true;
            this.ProyectoLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProyectoLabel.ForeColor = System.Drawing.SystemColors.Control;
            this.ProyectoLabel.Location = new System.Drawing.Point(12, 30);
            this.ProyectoLabel.Name = "ProyectoLabel";
            this.ProyectoLabel.Size = new System.Drawing.Size(0, 29);
            this.ProyectoLabel.TabIndex = 12;
            // 
            // buttonTerminar
            // 
            this.buttonTerminar.BackColor = System.Drawing.Color.DarkSlateGray;
            this.buttonTerminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonTerminar.ForeColor = System.Drawing.SystemColors.Control;
            this.buttonTerminar.Location = new System.Drawing.Point(39, 815);
            this.buttonTerminar.Name = "buttonTerminar";
            this.buttonTerminar.Size = new System.Drawing.Size(164, 35);
            this.buttonTerminar.TabIndex = 0;
            this.buttonTerminar.Text = "Terminar Proyecto";
            this.buttonTerminar.UseVisualStyleBackColor = false;
            this.buttonTerminar.Click += new System.EventHandler(this.TerminarButton_Click);
            // 
            // buttonStopAll
            // 
            this.buttonStopAll.BackgroundImage = global::ProyectoAris.Properties.Resources.detener_1_;
            this.buttonStopAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonStopAll.Location = new System.Drawing.Point(49, 4);
            this.buttonStopAll.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.buttonStopAll.Name = "buttonStopAll";
            this.buttonStopAll.Size = new System.Drawing.Size(35, 35);
            this.buttonStopAll.TabIndex = 2;
            this.buttonStopAll.UseVisualStyleBackColor = true;
            this.buttonStopAll.Click += new System.EventHandler(this.StopAllButton_Click);
            // 
            // buttonExpand
            // 
            this.buttonExpand.BackgroundImage = global::ProyectoAris.Properties.Resources.Menu_icon_icon_icons_com_71858;
            this.buttonExpand.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.buttonExpand.Location = new System.Drawing.Point(8, 3);
            this.buttonExpand.Name = "buttonExpand";
            this.buttonExpand.Size = new System.Drawing.Size(35, 35);
            this.buttonExpand.TabIndex = 1;
            this.buttonExpand.UseVisualStyleBackColor = true;
            this.buttonExpand.Click += new System.EventHandler(this.ExpandButton_Click);
            // 
            // controlReactores5
            // 
            this.controlReactores5.BackColor = System.Drawing.Color.DarkSlateGray;
            this.controlReactores5.Enabled = false;
            this.controlReactores5.ImagenReactor = ((System.Drawing.Image)(resources.GetObject("controlReactores5.ImagenReactor")));
            this.controlReactores5.Location = new System.Drawing.Point(13, 705);
            this.controlReactores5.Margin = new System.Windows.Forms.Padding(2);
            this.controlReactores5.Name = "controlReactores5";
            this.controlReactores5.Size = new System.Drawing.Size(1210, 145);
            this.controlReactores5.TabIndex = 10;
            // 
            // controlReactores4
            // 
            this.controlReactores4.BackColor = System.Drawing.Color.DarkSlateGray;
            this.controlReactores4.Enabled = false;
            this.controlReactores4.ImagenReactor = ((System.Drawing.Image)(resources.GetObject("controlReactores4.ImagenReactor")));
            this.controlReactores4.Location = new System.Drawing.Point(13, 545);
            this.controlReactores4.Margin = new System.Windows.Forms.Padding(2);
            this.controlReactores4.Name = "controlReactores4";
            this.controlReactores4.Size = new System.Drawing.Size(1210, 145);
            this.controlReactores4.TabIndex = 9;
            // 
            // controlReactores3
            // 
            this.controlReactores3.BackColor = System.Drawing.Color.DarkSlateGray;
            this.controlReactores3.Enabled = false;
            this.controlReactores3.ImagenReactor = ((System.Drawing.Image)(resources.GetObject("controlReactores3.ImagenReactor")));
            this.controlReactores3.Location = new System.Drawing.Point(13, 380);
            this.controlReactores3.Margin = new System.Windows.Forms.Padding(2);
            this.controlReactores3.Name = "controlReactores3";
            this.controlReactores3.Size = new System.Drawing.Size(1210, 145);
            this.controlReactores3.TabIndex = 8;
            // 
            // controlReactores2
            // 
            this.controlReactores2.BackColor = System.Drawing.Color.DarkSlateGray;
            this.controlReactores2.Enabled = false;
            this.controlReactores2.ImagenReactor = ((System.Drawing.Image)(resources.GetObject("controlReactores2.ImagenReactor")));
            this.controlReactores2.Location = new System.Drawing.Point(13, 215);
            this.controlReactores2.Margin = new System.Windows.Forms.Padding(2);
            this.controlReactores2.Name = "controlReactores2";
            this.controlReactores2.Size = new System.Drawing.Size(1210, 145);
            this.controlReactores2.TabIndex = 7;
            // 
            // controlReactores1
            // 
            this.controlReactores1.BackColor = System.Drawing.Color.DarkSlateGray;
            this.controlReactores1.Enabled = false;
            this.controlReactores1.ImagenReactor = ((System.Drawing.Image)(resources.GetObject("controlReactores1.ImagenReactor")));
            this.controlReactores1.Location = new System.Drawing.Point(13, 50);
            this.controlReactores1.Margin = new System.Windows.Forms.Padding(2);
            this.controlReactores1.Name = "controlReactores1";
            this.controlReactores1.Size = new System.Drawing.Size(1210, 145);
            this.controlReactores1.TabIndex = 6;
            // 
            // ArisForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.ClientSize = new System.Drawing.Size(1262, 967);
            this.Controls.Add(this.menuStripP);
            this.Controls.Add(this.splitContainerPrincipal);
            this.MainMenuStrip = this.menuStripP;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ArisForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Control UKUX v1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ArisForm_FormClosing);
            this.menuStripP.ResumeLayout(false);
            this.menuStripP.PerformLayout();
            this.splitContainerPrincipal.Panel1.ResumeLayout(false);
            this.splitContainerPrincipal.Panel1.PerformLayout();
            this.splitContainerPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerPrincipal)).EndInit();
            this.splitContainerPrincipal.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerCalendario;
        private System.Windows.Forms.MenuStrip menuStripP;
        private System.Windows.Forms.ToolStripMenuItem puertosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configuracionesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calendarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calibracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem poyectoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem residenciasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportarExcelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mantenimientoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem referenciasPhToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem calibarTemperaturaToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainerPrincipal;
        private ControlReactores controlReactores5;
        private ControlReactores controlReactores4;
        private ControlReactores controlReactores3;
        private ControlReactores controlReactores2;
        private ControlReactores controlReactores1;
        private System.Windows.Forms.Button buttonTerminar;
        private System.Windows.Forms.Button buttonExpand;
        private System.Windows.Forms.Label ProyectoLabel;
        private System.Windows.Forms.ToolTip toolTipP;
        private System.Windows.Forms.Button buttonStopAll;
        private System.Windows.Forms.ToolStripMenuItem trasvaseToolStripMenuItem;
    }
}

