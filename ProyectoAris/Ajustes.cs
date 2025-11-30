using System;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class Ajustes : Form {
        readonly PhCalibracion phCalibracion = new PhCalibracion();
        readonly Residencias residencias = new Residencias();
        readonly Trasvase trasvase = new Trasvase();
        readonly Guardar guardar = new Guardar();
        

        public Ajustes() {
            InitializeComponent();
        }

        private void Proyecto_Click(object sender, EventArgs e) {
            Proyecto proyecto = new Proyecto();
            proyecto.ShowDialog();
        }
        private void Calibracion_Click(object sender, EventArgs e) {
            phCalibracion.ReCargar();
            phCalibracion.Show();            
        }

        private void Cerrar_Click(object sender, EventArgs e) {
            Hide();
        }

        private void Residencias_Click(object sender, EventArgs e) {
            residencias.Recargar();
            residencias.Show();

        }

        private void TrasvaseButton_Click(object sender, EventArgs e) {
            trasvase.Recargar();
            trasvase.Show();
        }

        private void GuardarButton_Click(object sender, EventArgs e) {
            guardar.Show();
        }

        private void LimpiezaButton_Click(object sender, EventArgs e) {
            Mantenimiento mantenimiento = new Mantenimiento();
            mantenimiento.ShowDialog();
        }

        private void RefButton_Click(object sender, EventArgs e) {
            Referencias referencias = new Referencias();
            referencias.ShowDialog();

        }
    }
}