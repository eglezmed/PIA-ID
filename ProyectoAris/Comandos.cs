using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace ProyectoAris {
    public partial class Comandos : Form {
        readonly Mensajes mensajes;
        private delegate void actualizarLabel(string s);
        

        string comando;

        string[] comandosReactor = new string[] { "nombre", "PhRead", "RTDRead", "Acido", "Base", "LecturaOn", "LecturaOff",
        "AgitadorOn", "AgitadorOff","AgitadorUp","AgitadorDown","TrasvaseOn","TrasvaseOff","TrasvaseUp","TrasvaseDown",
        "Cal,mid,7.00","Cal,low,4.00","Cal,high,10.00"};

        string[] comandoReciculador = new string[] {"Establecer Eco","Establecer Sin Eco", "Establecer valor de referencia","Establecer Encendido","Establecer Apagado",
        "Establecer alarma alta","Establecer alarma baja","Establecer Velocidad de bomba Alta","Establecer Velocidad de bomba Baja",
        "Leer Temperarura de Referencia","Leer unidades de operación","Leer temperatura interna","Leer estado operativo","Leer ajuste de alarma alta",
        "Leer ajuste de alarma baja","Leer velocidad de la bomba","Leer estado de la alarma","Leer valor de referencia de enfriamiento automático",
            "Leer versión del firmware"};    

        public Comandos() {
            InitializeComponent();
            mensajes=new Mensajes(Recibido);

            foreach (Reactor r in Program.reactors) {
                if (r.nombre!=null) {
                    ModuloComboBox.Items.Add(r.nombre);
                    if (r.isReciculador)
                        r.MensajeReciculador+=mensajes;


                }
                
                
            }
        }

        private void Recibido(string s) {
            RespuestaLabel?.Invoke(new actualizarLabel(CambiarTexto),s);
        }

        private void CambiarTexto(string s) {
            if (s=="!")
                RespuestaLabel.Text="Recibido";
            else if (s=="?")
                RespuestaLabel.Text="ERROR";
            else
                RespuestaLabel.Text=s;
        }

        private void EnviarButton_Click(object sender, EventArgs e) {
            if(ModuloComboBox.SelectedItem!=null&&ComandoComboBox.SelectedItem!=null)
            foreach (Reactor r in Program.reactors)
                if (r.nombre==ModuloComboBox.SelectedItem.ToString())
                    r.Escribir(comando);         
                    
        }

        private void CerrarButton_Click(object sender, EventArgs e) {
            foreach (Reactor r in Program.reactors)
                if (r.isReciculador)
                    r.MensajeReciculador-=mensajes;
            Close();
        }

        private void ModuloComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            ComandoComboBox.Items.Clear();
            ComandoComboBox.SelectedItem = null;
            ComandoComboBox.Text=null;
            if (ModuloComboBox.SelectedItem.ToString()=="Recirculador") {

                ComandoComboBox.Items.AddRange(comandoReciculador);
            }
            else  {
                ComandoComboBox.Items.AddRange(comandosReactor);

            }
        }

        private void ComandoComboBox_SelectedIndexChanged(object sender, EventArgs e) {
            maskedTextBox1.Enabled=false;
            maskedTextBox1.Mask=null;
            maskedTextBox1.Text=null;
           
            switch (ComandoComboBox.SelectedItem.ToString()) {
                case "Establecer Eco":          
                comando="SE1";
                break;
                case "Establecer Sin Eco":
                comando="SE0";
                break;
                case "Establecer valor de referencia":
                comando="SS";
                maskedTextBox1.Mask="000.0";
                maskedTextBox1.Enabled = true;
                break;
                case "Establecer Encendido":
                comando="SO1";
                break;
                case "Establecer Apagado":
                comando="SO0";
                break;
                case "Establecer alarma alta":
                comando="SH";
                maskedTextBox1.Mask="000";
                maskedTextBox1.Enabled=true;
                break;
                case "Establecer alarma baja":
                comando="SL";
                maskedTextBox1.Mask="000";
                maskedTextBox1.Enabled=true;
                break;
                case "Establecer Velocidad de bomba Alta":
                comando="SM2";
                break;
                case "Establecer Velocidad de bomba Baja":
                comando="SM1";
                break;
                case "Leer Temperarura de Referencia":
                comando="RS";
                break;
                case "Leer unidades de operación":
                comando="RU";
                break;
                case "Leer temperatura interna":
                comando="RT";
                break;
                case "Leer estado operativo":
                comando="RO";
                break;
                case "Leer ajuste de alarma alta":
                comando="RH";
                break;
                case "Leer ajuste de alarma baja":
                comando="RL";
                break;
                case "Leer velocidad de la bomba":
                comando="RM";
                break;
                case "Leer estado de la alarma":
                comando="RF";
                break;
                case "Leer valor de referencia de enfriamiento automático":
                comando="RA";
                break;
                case "Leer versión del firmware":
                comando="RB";
                break;
                default:
                comando=ComandoComboBox.SelectedItem.ToString();
                break;
                
            }
        }
    }
}
