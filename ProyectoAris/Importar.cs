using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class Importar : Form {
        private readonly List<string> datos = new List<string>();
        readonly private string tipo;

        public Importar(string s) {
            InitializeComponent();
            tipo = s.ToLower();
            this.Text= $"Importar {tipo}";
        }

        private void ButtonCerrar_Click(object sender, EventArgs e) {
            DialogResult= DialogResult.OK;
        }

        private void ButtonImportar_Click(object sender, EventArgs e) {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) {
                datos.Clear();
                StreamReader sr = new StreamReader(openFileDialog1.FileName);
                string line;
                do  {
                    line = sr.ReadLine();
                    datos.Add(line);
                    
                }while(line != null);
                sr.Close();

                foreach (Control cb in panel1.Controls)
                   foreach (Reactor r in Program.reactors) {
                        if (((CheckBox)cb).Checked &&Program.SinAcentos( ((CheckBox)cb).Text) == r.nombre) {
                            foreach (string s in datos)
                                if(s != null)
                                    if (!s.Contains('?')&&!s.Contains('*')) {                                     
                                        r.Escribir($"i{tipo},Import,{s}");
                                        Thread.Sleep(300);
                                    }                         
                        }
                   }
                MessageBox.Show("Terminado");
            }
        }

        public void Recargar() {
            foreach(Reactor r in Program.reactors) { 
                switch(r.nombre) {
                    case "Estomago":
                        checkBoxEstomago.Enabled = true;
                        break;
                    case "Intestino Delgado":
                        checkBoxIntestinoDelgado.Enabled = true;
                        break;
                    case "Colon Ascendente":
                        checkBoxColonAscendente.Enabled = true;
                        break;
                    case "Colon Descendente":
                        checkBoxColonDescendente.Enabled = true;
                        break;
                    case "Colon Transverso":
                        checkBoxColonTransverso.Enabled = true;
                        break;

                }
            }
        }
    }
}
