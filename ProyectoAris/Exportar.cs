using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class Exportar : Form {
        readonly Mensajes expSubs;
        readonly List<string> datos = new List<string>();
        Reactor reactor= null;
        private readonly string tipo;

        public Exportar(string s) {
            InitializeComponent();
            expSubs = new Mensajes(Resibido);
            tipo = s.ToLower();
            this.Text = $"Exportar {tipo}";
        }

        private void Resibido(string s) {
            if (s=="*DONE") {
                reactor.Exportar -= expSubs;
                StreamWriter sw = new StreamWriter(saveFileDialog1.FileName);
                foreach(string str in datos)
                    sw.WriteLine(str);
                sw.WriteLine("*DONE");
                sw.Close();
                MessageBox.Show("Guardado");
            }
            else {
                datos.Add(s);
            }
        }

        private void ButtonCerrar_Click(object sender, EventArgs e) {
            DialogResult= DialogResult.OK;
            reactor.Exportar -= expSubs;
        }

        public void Recargar() {
            comboBoxModulos.Items.Clear();
            foreach(Reactor r in Program.reactors) {
                if(r.nombre!=null) {
                    comboBoxModulos.Items.Add(r.nombre);
                }
            }
        }

        private void ButtonExportar_Click(object sender, EventArgs e) {
            if(saveFileDialog1.ShowDialog()==DialogResult.OK) {
                foreach(Reactor r in Program.reactors) {
                    if (comboBoxModulos.Text == r.nombre) {
                        datos.Clear();
                        reactor = r;                        
                        reactor.Exportar += expSubs;
                        reactor.Escribir($"Exportar{tipo}");
                    }    
                }
            }

        }

        
    }
}
