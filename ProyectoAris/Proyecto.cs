using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace ProyectoAris {
    public partial class Proyecto : Form {

        ProyectosSQLite SQLite = new ProyectosSQLite();

        public Proyecto() {
            InitializeComponent();
           
            
        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void Guardar_button_Click(object sender, EventArgs e) {
            SQLite = SQLiteConexion.UltimoProyecto();
            if (SQLite.isAbierto == "Cerrado") {
                ProyectosSQLite proyectosSQLite = new ProyectosSQLite {
                    Instituto = InstitutoTextBox.Text,
                    Anotaciones = AnotacionesTextBox.Text,
                    FechaInicio = FechaInicoMaskedTextBox.Text,
                    FechaFinal = FechaFinalMaskedTextBox.Text,
                    Usuario = UsuarioTextBox.Text,
                    Clave = ClaveTextBox.Text,
                    Poblacion = PoblacionTextBox.Text
                };

                if (SQLiteConexion.SaveProyectos(proyectosSQLite)) {

                    ProyectosSQLite sQLite = SQLiteConexion.UltimoProyecto();
                    string nombreTabla = sQLite.Clave;
                    Program.tablaActual = nombreTabla;
                    SQLiteConexion.CrearTabla(nombreTabla);

                    MessageBox.Show("Guardado");
                }


            } else
                MessageBox.Show("Proyecto Abierto","Advertencia",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                

        }

        private void TerminarButton_Click(object sender, EventArgs e) {
            SQLiteConexion.CerrarProyecto();
            InstitutoTextBox.Text="Nombre";
            AnotacionesTextBox.Text="Anotaciones";
            FechaInicoMaskedTextBox.Text=null;
            FechaFinalMaskedTextBox.Text=null;
            UsuarioTextBox.Text="Usuario";
            ClaveTextBox.Text="Clave";
            PoblacionTextBox.Text="Población";            
            foreach(Reactor r in Program.reactors)
                if(!r.isReciculador)
                    r.Stop();
        }

        
    }
}
