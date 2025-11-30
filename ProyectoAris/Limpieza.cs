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
    public partial class Limpieza : Form {
        public Limpieza() {
            InitializeComponent();
            foreach (Reactor r in Program.reactors)
                if(!r.isReciculador&&r.nombre!=null)
                    checkedListBox1.Items.Add(r.nombre);
            

        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.OK;
        }

        private void ApagarButton_Click(object sender, EventArgs e) {
            if (checkedListBox1.SelectedItems.Count>0)
                foreach (Reactor r in Program.reactors)
                    if (checkedListBox1.CheckedItems.Contains(r.nombre))
                        r.Escribir("TrasvaseOff");

        }

        private void EncenderButton_Click(object sender, EventArgs e) {
            if (checkedListBox1.SelectedItems.Count>0)
                foreach (Reactor r in Program.reactors)
                    if (checkedListBox1.CheckedItems.Contains(r.nombre))
                        r.Escribir("TrasvaseOn");
        }
    }
}
