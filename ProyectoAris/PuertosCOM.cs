using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class PuertosCOM : Form {
        readonly Ring nombreReactor;
        
        public PuertosCOM() {
            InitializeComponent();
            nombreReactor=new Ring(Ring);
            
        }

        private void Ring() {
            groupBoxPuertos?.Invoke(new Ring(ActulizaListBox));
        }

        private void ActulizaListBox() {            
            infoLabel.Text="Puertos Encontrados";
            foreach(Reactor r in Program.reactors) {
                if (r.nombre != null)
                    foreach (Control control in groupBoxPuertos.Controls) {
                        if (Program.SinAcentos(control.Text) == r.nombre)
                            control.Enabled = true;
                    }
            }
            
        }

        private void Buscar() {

            string[] puertos = SerialPort.GetPortNames();
            
            if (puertos.Length==0)
                infoLabel.Text="No hay dispositivos conectados";
            else {               

                foreach (Reactor r in Program.reactors) { 
                    if (r.nombre != null)
                        foreach(Control control in groupBoxPuertos.Controls) {
                            if (Program.SinAcentos(control.Text) == r.nombre)
                                control.Enabled = true;
                        }
                    else
                        r.Escribir("nombre");

                }
                foreach (string puerto in puertos) {

                    if (!ReactorExiste(puerto)) {
                        Reactor reactor = new Reactor(puerto);
                        Program.reactors.Add(reactor);
                        reactor.NombreReactor+=nombreReactor;
                        reactor.Escribir("nombre");
                    }
                    
                                                          
                }
                



            }
        }

        private void ReloadButton_Click(object sender, EventArgs e) {
            Buscar();
        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            
            foreach (Reactor r in Program.reactors) {
               r.NombreReactor-=nombreReactor;
            }

            if(Program.reactors.Count()>0)
                DialogResult = DialogResult.OK;
            else
                DialogResult = DialogResult.Cancel;
        }

        private bool ReactorExiste(string COM) {
            foreach (Reactor r in Program.reactors) { 
                if(r.COM==COM)
                    return true;
            }
            return false;
        }


    }
}
