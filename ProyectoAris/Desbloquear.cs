using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace ProyectoAris {
    public partial class Desbloquear : Form {
        public Desbloquear() {
            InitializeComponent();
        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            Hide();
        }

        private void DesbloquearButton_Click(object sender, EventArgs e) {
            if (SQLiteConexion.UsuarioValido(UsuarioTextBox.Text.Trim(), PasswordTextBox.Text.Trim())) {
                
                DialogResult=DialogResult.OK;
            }
               
            else
                DialogResult=DialogResult.Cancel;
        }

    }
}
