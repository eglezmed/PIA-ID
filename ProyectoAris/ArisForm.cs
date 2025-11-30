using System;
using System.Configuration;
using System.Diagnostics;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Collections.Generic;
using System.Drawing;


namespace ProyectoAris {
    public delegate void Mensajes(string s);
    public delegate void Mensajes2(string n, string m, string d);
    public delegate void Ring();
    public delegate void Tiempos(List<Temporizador> t);
    public delegate void Tiempo(int t);
    public delegate void OnOff(string[] strings);
    public delegate void PhLimits(string s1, string s2);
    public delegate void CambiarColor(Color c);
    public delegate void LimpiarPantalla();
    

    public partial class ArisForm : Form {

        readonly PhCalibracion phCalibracion = new PhCalibracion();
        readonly TempCalibracion tempCalibracion = new TempCalibracion();
        readonly Residencias residencias = new Residencias();
        readonly Trasvase trasvase = new Trasvase();
        readonly Guardar guardar = new Guardar();

        

        public ArisForm() {
            InitializeComponent();
            ActualizarNombresModulos();
            CrearListaControlReactores();
            BuscarProyectoAbierto();
            ColocarToolTip();
        }

        private void ColocarToolTip() {
            toolTipP.InitialDelay = 400;
            toolTipP.ReshowDelay = 400;
            toolTipP.SetToolTip(buttonExpand,"Expandir/Contraer Proyecto");
            toolTipP.SetToolTip(buttonStopAll, "Apagar todos");            
        }

        private void CrearListaControlReactores() {
            
            Program.controlReactors.Add(controlReactores1);
            Program.controlReactors.Add(controlReactores2);
            Program.controlReactors.Add(controlReactores3);
            Program.controlReactors.Add(controlReactores4);
            Program.controlReactors.Add(controlReactores5);
        }

        private void BuscarProyectoAbierto() {
            ProyectosSQLite proyectosSQLite = SQLiteConexion.UltimoProyecto();
            if (proyectosSQLite.isAbierto=="Abierto")
                Program.tablaActual=proyectosSQLite.Clave;


        }
       
        private void PuertoButton_Click(object sender, EventArgs e) {
            PuertosCOM mensajesCOM = new PuertosCOM();
            if (mensajesCOM.ShowDialog()==DialogResult.OK) {
                foreach (Reactor r in Program.reactors) {
                    foreach (ControlReactores control in Program.controlReactors)
                        if(r.nombre==Program.SinAcentos( control.ModuloGroupBox.Text)) {
                            control.Enabled= true;
                            r.control=control;  
                            control.reactor = r;
                            r.EventPrincipal += control.EventPrincipal;
                            r.EventTrasvase += control.EventTrasvase;
                            r.EventOnOff += control.onOff;
                            r.PhLimits += control.phLimits;
                            r.cambiarColor += control.cambiarColor;
                            r.limpiar += control.limpiar;
                        }                                    
                }
            }
        }

        private void ArisForm_FormClosing(object sender, FormClosingEventArgs e) {
            foreach (Reactor r in Program.reactors)
                if (!r.isReciculador && r.nombre != null) {
                    r.Stop();
                }
        }
            
        private void ExpandButton_Click(object sender, EventArgs e) {
            splitContainerPrincipal.Panel1Collapsed = !splitContainerPrincipal.Panel1Collapsed;
            if (!splitContainerPrincipal.Panel1Collapsed) {
                
                ProyectosSQLite proyecto = SQLiteConexion.UltimoProyecto();
                if (proyecto.isAbierto=="Abierto") {
                    string text = "Instituto/Empresa: "+proyecto.Instituto+Environment.NewLine
                        +"Usuario: "+proyecto.Usuario+Environment.NewLine
                        +"Fecha Inicio: "+proyecto.FechaInicio+Environment.NewLine
                        +"Fecha Final: "+proyecto.FechaFinal+Environment.NewLine
                        +"Clave: "+proyecto.Clave+Environment.NewLine
                        +"Población: "+proyecto.Poblacion+Environment.NewLine               
                        +"Anotaciones: "+proyecto.Anotaciones+Environment.NewLine;
                    ProyectoLabel.Text = text;



                }
                else {
                    ProyectoLabel.Text = "No hay proyecto Activo";

                }
            }
            

        }

        private void ButtonCalendar_Click(object sender, EventArgs e) {
            Calendario calendario = new Calendario();
            calendario.ShowDialog();
        }

        private void TimerCalendario_Tick(object sender, EventArgs e) {
            DateTime now=DateTime.Now;
            string date = $"'{now.ToShortDateString()}'";
            using (SQLiteConnection connection = new SQLiteConnection(ConfigurationManager.ConnectionStrings["Default"].ConnectionString)) {
                connection.Open();
                SQLiteCommand sQLiteCommand = new SQLiteCommand($"select * from Calendario Where Fecha={date}", connection);
                SQLiteDataReader dataReader = sQLiteCommand.ExecuteReader();
                while (dataReader.Read()) {

                    string dateStr = dataReader["Hora"].ToString();
                    
                    if (dateStr == now.ToString("HH\\:mm\\:ss"))
                        foreach (Reactor r in Program.reactors) {
                            if (r.nombre == Program.SinAcentos(dataReader["Modulo"].ToString())) {         
                                r.Start(true, dataReader["Duracion"].ToString(), dataReader["Trasvase"].ToString(), dataReader["PhMin"].ToString(), dataReader["PhMax"].ToString(), bool.Parse(dataReader["Estabilizar"].ToString()));
                            }
                        }

                }
                connection.Close();

            }
        }

        private void ActualizarNombresModulos() {
            controlReactores1.ModuloGroupBox.Text="Estomago";
            controlReactores2.ModuloGroupBox.Text="Intestino Delgado";
            controlReactores3.ModuloGroupBox.Text = "Colón Ascendente";
            controlReactores4.ModuloGroupBox.Text = "Colón Transverso";
            controlReactores5.ModuloGroupBox.Text = "Colón Descendente";
        }

        private void CalibracionToolStripMenuItem_Click(object sender, EventArgs e) {
            phCalibracion.ReCargar();
            phCalibracion.Show();
        }

        private void PoyectoToolStripMenuItem_Click(object sender, EventArgs e) {
            Proyecto proyecto = new Proyecto();
            proyecto.ShowDialog();
        }

        private void ResidenciasToolStripMenuItem_Click(object sender, EventArgs e) {
            residencias.Recargar();
            residencias.Show();
        }

        private void TrasvaseToolStripMenuItem_Click(object sender, EventArgs e) {
            trasvase.Recargar();
            trasvase.Show();
        }

        private void ExportarExcelToolStripMenuItem_Click(object sender, EventArgs e) {
            guardar.ActualizarTabla();
            guardar.textBoxFiltro.Text = "";
            guardar.Show();
        }

        private void MantenimientoToolStripMenuItem_Click(object sender, EventArgs e) {
            Mantenimiento mantenimiento = new Mantenimiento();
            mantenimiento.ShowDialog();
        }

        private void ReferenciasPhToolStripMenuItem_Click(object sender, EventArgs e) {
            Referencias referencias = new Referencias();
            referencias.ShowDialog();

        }

        private void CalibarTemperaturaToolStripMenuItem_Click(object sender, EventArgs e) {
            tempCalibracion.Recargar();
            tempCalibracion.ShowDialog();
        }

        private void TerminarButton_Click(object sender, EventArgs e) {
            SQLiteConexion.CerrarProyecto();
            ExpandButton_Click(null, null);
        }

        private void StopAllButton_Click(object sender, EventArgs e) {
            foreach (Reactor r in Program.reactors)
                if (!r.isReciculador && r.nombre != null)
                    r.Stop();
        }

        private void StartAllButton_Click(object sender, EventArgs e) {
            foreach (Reactor r in Program.reactors)
                if (!r.isReciculador && r.nombre != null)
                    r.Start();
        }

        private void TrasvaseToolStripMenuItem_Click_1(object sender, EventArgs e) {
            trasvase.Recargar();
            trasvase.Show();
        }

       
    }
}
