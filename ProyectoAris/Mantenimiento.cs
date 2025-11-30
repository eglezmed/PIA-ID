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
    public partial class Mantenimiento : Form {
        public Mantenimiento() {
            InitializeComponent();
            foreach (Reactor r in Program.reactors)
                if (r.nombre != null)
                    Activar(r.nombre);
        }

        private void Activar(string nombre) {

            foreach (Control control in this.Controls)
                if (Program.SinAcentos(control.Text) == nombre)
                    control.Enabled = true;

            //switch (nombre) {
            //    case "Estomago":
            //        groupBoxEstomago.Enabled = true;
            //        break;
            //    case "Intestino Delgado":
            //        groupBoxIntDel.Enabled = true;
            //        break;
            //    case "Colon Transverso":
            //        groupBoxColTra.Enabled = true;
            //        break;
            //    case "Colon Ascendente":
            //        groupBoxColAsc.Enabled = true;
            //        break;
            //    case "Colon Descendente":
            //        groupBoxColDes.Enabled = true;
            //        break;
            //}
        }

        private void Button_PhTest_Click(object sender, EventArgs e) {
            Button button = (Button) sender;
            Test(button.Parent.Text, "PhBlink");             


        }

        private void Button_Temp_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "TempBlink");
            
        }

        private void PhStop_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "PhStop");
                
        }

        private void ButtonCerrar_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.OK;
        }

        private void TempStop_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "TempStop");
                
        }

        private void ButtonAcidoDelante_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "AcidoDel");
                
        }

        private void ButtonAcidoAtras_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "AcidoAtr");
                
        }

        private void ButtonBaseDelante_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "BaseDel");
                
        }

        private void ButtonBaseAtras_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "BaseAtr");
                
        }

        private void ButtonAgitadorOn_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "AgitadorOn");

        }

        private void ButtonAgitadorOff_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "AgitadorOff");

        }

        private void ButtonTrasvaseOn_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "TrasvaseOn");
                
        }

        private void ButtonTrasvaseOff_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            Test(button.Parent.Text, "TrasvaseOff");
                
        }

        private void Test(string modulo, string dato) {
            string cleanText = Program.SinAcentos(modulo);
            foreach (Reactor r in Program.reactors)
                if (r.nombre == cleanText) {
                    r.Escribir(dato);
                }

        }

       
    }
}
