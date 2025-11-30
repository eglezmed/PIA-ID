using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class TempCalibracion : Form {
        readonly Exportar exportar = new Exportar("Temp");
        readonly Importar importar = new Importar("Temp");

        public TempCalibracion() {
            InitializeComponent();
        }

        public void Recargar() {
            foreach (Reactor r in Program.reactors) {
                switch (r.nombre) {
                    case "Estomago":
                        EstomagoGroupBox.Enabled = true;
                        break;
                    case "Intestino Delgado":
                        IntestinoDelGroupBox.Enabled = true;
                        break;
                    case "Colon Transverso":
                        ColonTranGroupBox.Enabled = true;
                        break;
                    case "Colon Ascendente":
                        ColonAscGroupBox.Enabled = true;
                        break;
                    case "Colon Descendente":
                        ColonDescGroupBox.Enabled = true;
                        break;
                }
            }


        }

        private void Button_Click(object sender, EventArgs e) {
            Button b = (Button)sender;
            Control f = b.Parent;
            CalibTemp calibTemp = new CalibTemp(f.Text);
            if (calibTemp.ShowDialog() == DialogResult.OK)
                b.BackColor = Color.LightGreen;

        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            Hide();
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
