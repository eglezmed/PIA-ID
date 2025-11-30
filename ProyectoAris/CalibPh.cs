using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace ProyectoAris {
    public partial class Calib : Form {
        public string punto;
        public readonly string nombre;
        delegate void actualizarLabels(string s);
        delegate void close();
        readonly Mensajes phSubscribcion;
        readonly Reactor reactor;
        readonly Timer timer = new Timer();
        
        public Calib(string nombre, string punto) {
            InitializeComponent();
            this.nombre = Program.SinAcentos(nombre);
            this.punto=punto;
            infoLabel.Text=nombre+" "+punto;
                   
            phSubscribcion=new Mensajes(ActulizarPh);
            
            foreach(Reactor r in Program.reactors) 
                if (r.nombre==this.nombre) {
                    reactor=r;
                    r.Ph+=phSubscribcion;
                }
            timer.Interval=1500;
            timer.Start();
            timer.Tick+=new EventHandler(Tick);
            
        }

        private void Cerrar_Click(object sender, EventArgs e) {
            timer.Stop();
            reactor.Ph-=phSubscribcion;
            DialogResult=DialogResult.Cancel;
        }

        private void Tick(Object myObject,EventArgs myEventArgs) {
            if (!reactor.timerPrincipal.Enabled)
                reactor.Escribir("PhRead");
        }

        private void ActulizarPh(string s) {
            
             pHtextBox?.Invoke(new actualizarLabels(ActualizarTexto), s); 
                
        }

        private void ActualizarTexto(string s) {
            pHtextBox.AppendText(s+Environment.NewLine);
        }

        private void Calib_Click(object sender, EventArgs e) {
            if (punto=="pH 7.0")               
                reactor.Escribir("Cal,mid,7.00");
            else if (punto=="pH 4.0")
                reactor.Escribir("Cal,low,4.00");          
            else if (punto=="pH 10.0")   
                reactor.Escribir("Cal,high,10.00");

            SetOK();
        }

        private void SetOK() {
            timer.Stop();
            reactor.Ph-=phSubscribcion;
            DialogResult=DialogResult.OK;
        }

        
    }
}

