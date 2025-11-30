using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class PhCalibracion : Form {
        readonly Exportar exportar = new Exportar("Ph");
        readonly Importar importar= new Importar("Ph");

        public PhCalibracion() {
            InitializeComponent();
        }

        private void Cerrar_Click(object sender, EventArgs e) {
            this.Hide();
        }

        private void PhButton_Click(object sender, EventArgs e) {
            Button b = (Button)sender;
            Control f = b.Parent;
            Calib c = new Calib(f.Text, b.Text);
            if (c.ShowDialog() == DialogResult.OK)
                b.BackColor = Color.LightGreen;

        }

        public void ReCargar() { 
            foreach(Reactor r in Program.reactors) {
                switch (r.nombre) {
                    case "Estomago":
                        EstomagoGroupBox.Enabled=true;
                        break;
                    case "Intestino Delgado":
                        IntestinoDelGroupBox.Enabled=true;
                        break;
                    case "Colon Transverso":                    
                        ColonTranGroupBox.Enabled=true;
                        break;
                    case "Colon Ascendente":
                         ColonAscGroupBox.Enabled=true;
                        break;
                    case "Colon Descendente":
                         ColonDescGroupBox.Enabled=true;
                        break;
                }
            }
        }

        private void ButtonExportar_Click(object sender, EventArgs e) {
            exportar.Recargar();
            exportar.ShowDialog();
        }

        private void ButtonImportar_Click(object sender, EventArgs e) {
            importar.Recargar();
            importar.ShowDialog();
        }
    }
}
