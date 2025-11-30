using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoAris {
    public partial class CalibTemp : Form {
        public readonly string nombre;
        delegate void actualizarLabels(string s);
        delegate void close();
        readonly Mensajes TempSubscribcion;
        readonly Reactor reactor;
        readonly Timer timer = new Timer();

        public CalibTemp(string nombre) {
            InitializeComponent();
            this.nombre = Program.SinAcentos(nombre);
            infoLabel.Text = nombre;

            TempSubscribcion = new Mensajes(ActulizarTemp);

            foreach (Reactor r in Program.reactors)
                if (r.nombre == this.nombre) {
                    reactor = r;
                    r.Temp += TempSubscribcion;
                }
            timer.Interval = 1500;            
            timer.Tick += new EventHandler(Tick);
            timer.Start();

        }

        private void Cerrar_Click(object sender, EventArgs e) {
            timer.Stop();
            reactor.Temp -= TempSubscribcion;
            DialogResult = DialogResult.Cancel;
        }

        private void Tick(Object myObject, EventArgs myEventArgs) {
            if (!reactor.timerPrincipal.Enabled)
                reactor.Escribir("RTDRead");       
        }

        private void ActulizarTemp(string s) {
            TemptextBox?.Invoke(new actualizarLabels(ActualizarTexto), s);

        }

        private void ActualizarTexto(string s) {
            TemptextBox.AppendText(s + Environment.NewLine);
        }

        private void Calib_Click(object sender, EventArgs e) {
            if (!float.TryParse(textBoxReferencia.Text, out _)) {
                MessageBox.Show("Formato de Temperatura incorrecto", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string s = textBoxReferencia.Text;
            reactor.Escribir($"Cal,{s}");
            SetOK();
        }

        private void SetOK() {
            timer.Stop();
            reactor.Temp -= TempSubscribcion;
            DialogResult = DialogResult.OK;
        }

    }
}
