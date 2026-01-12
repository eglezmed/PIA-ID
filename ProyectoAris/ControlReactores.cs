using DocumentFormat.OpenXml.Presentation;
using ProyectoAris.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;

namespace ProyectoAris {
    public partial class ControlReactores : UserControl {

        delegate void actualizarLabels(Label label, string s);
        delegate void actualizarVisible(Label label, bool visible);
        private readonly List<Label> labelsResidencias= new List<Label>();
        
        public Reactor reactor;        
        public Tiempos EventPrincipal;
        public Tiempo EventTrasvase;
        public OnOff onOff;
        public PhLimits phLimits;
        public CambiarColor cambiarColor;
        public LimpiarPantalla limpiar;

        readonly ToolTip toolTip = new ToolTip();

        bool isAgitador= false;

        [System.ComponentModel.Category("Apariencia")]
        [System.ComponentModel.Description("Cambia la imagen interna del reactor")]
        public Image ImagenReactor
        {
            // Si marca error rojo, verificar el nombre en Propiedades.
            get { return picturBoxModulo.Image; }
            set { picturBoxModulo.Image = value; }
        }

        public ControlReactores() {
            InitializeComponent();
            ColocarToolTip();
            EventPrincipal = new Tiempos(TiempoActulizar);
            EventTrasvase = new Tiempo(TiempoTrasvase);
            cambiarColor = new CambiarColor(CambiarColor);
            limpiar = new LimpiarPantalla(LimpiarPant);
            onOff =new OnOff(ActualizarOnOff);
            phLimits = new PhLimits(ActulizarPhLimits);
            labelsResidencias.AddRange(new Label[] {ResidenciaLabel1,ResidenciaLabel2,ResidenciaLabel3});
            
        }

        private void LimpiarPant() {
            LabelActualizar("PH:00.0");
            LabelActualizar("TEMP:00.0");
            LabelActualizar("Speed:000");
        }

        private void TiempoTrasvase(int milisegundos) {
                 TimeSpan span= TimeSpan.FromMilliseconds(milisegundos);
                 string tiempo = $"{span.ToString("mm\\:ss\\.f")}";

            TrasvaseLabel?.Invoke(new actualizarLabels(ActualizarTexto), TrasvaseLabel, tiempo);
                if (milisegundos <= 0)
                    TrasvaseLabel?.Invoke(new actualizarVisible(VisibleLabel), TrasvaseLabel, false);
                else
                    TrasvaseLabel?.Invoke(new actualizarVisible(VisibleLabel), TrasvaseLabel, true);
        }

        private void TiempoActulizar(List<Temporizador> tList) {
            Label label = ResidenciaLabel1;
            for (int i = tList.Count; i < 3; i++) {
                Label l = labelsResidencias[i];
                label?.Invoke(new actualizarVisible(VisibleLabel), l, false);

            }
            foreach (Temporizador t in tList) {
                switch (tList.IndexOf(t)) {
                    case 0:
                        label = ResidenciaLabel1;
                        break;
                    case 1:
                        label = ResidenciaLabel2;
                        break;
                    case 2:
                        label = ResidenciaLabel3;
                        break;
                }
                TimeSpan span = TimeSpan.FromSeconds(t.segundos);
                string tiempo = $"{Math.Truncate(span.TotalHours)}:{span.ToString("mm\\:ss")}";
                ResidenciaLabel1?.Invoke(new actualizarLabels(ActualizarTexto), label, tiempo);
                if (t.segundos <= 0)
                    label?.Invoke(new actualizarVisible(VisibleLabel), label, false);
                else
                    label?.Invoke(new actualizarVisible(VisibleLabel), label, true);
            }

        }

        public void LabelActualizar(string s) {
            string[] datos = s.Split(':');
            switch (datos[0]) {
                case "PH":
                    labelPh?.Invoke(new actualizarLabels(ActualizarTexto), labelPh, datos[1].Trim());
                    break;
                case "TEMP":
                    labelTemperatura.Invoke(new actualizarLabels(ActualizarTexto), labelTemperatura, datos[1].Trim() + " °C");
                    break;
                case "Speed":
                    labelAgitacion.Invoke(new actualizarLabels(ActualizarTexto), labelAgitacion, datos[1].Trim() + " RPM");
                    break;
            }
        }

        public void ActualizarOnOff(string[] strings) {
            if (strings[0] == "Agit")
                if (bool.Parse(strings[1])) {
                    AgitadorOn.BackgroundImage = Resources.off;
                    isAgitador = true;
                } else {
                    AgitadorOn.BackgroundImage = Resources.on;
                    labelAgitacion?.Invoke(new actualizarLabels(ActualizarTexto),labelAgitacion,"000");
                    isAgitador = false;
                }
        }

        private void On_Click(object sender, EventArgs e) {
            Button button = (Button)sender;
            reactor.Escribir(button.Name);
        }

        private void Agitador_Click(object sender, EventArgs e) {
            if (isAgitador) {
                reactor.Escribir("AgitadorOff");                
            } else {
                reactor.Escribir("AgitadorOn");
            }
        }

        private void ActualizarTexto(Label l, string s) {
            l.Text = s;
        }

        private void Iniciar_Click(object sender, EventArgs e) {
            reactor.Start();
            
        }

        private void PausaButton_Click(object sender, EventArgs e) {
            reactor.Pausar();
           
        }

        private void StopButton_Click(object sender, EventArgs e) {
             reactor.Stop();
           
        }

        private void ButtonPlayTras_Click(object sender, EventArgs e) {
             reactor.StartTrasvase();
        }

        private void ButtonPauseTras_Click(object sender, EventArgs e) {          
                    reactor.PausarTras();
        }

        private void ColocarToolTip() {
            toolTip.InitialDelay = 400;
            toolTip.ReshowDelay = 400;

            toolTip.SetToolTip(OnResidencia, "Inicio de residencia");
            toolTip.SetToolTip(buttonPlayTrasvase, "Iniciar Trasvase");
            toolTip.SetToolTip(buttonStopTrasvase, "Detener Trasvase");

            toolTip.SetToolTip(AgitadorOn, "Encender/Apagar Agitador");

            toolTip.SetToolTip(AgitadorUp, "Subir Velocidad Agitador");
            toolTip.SetToolTip(AgitadorDown, "Bajar Velocidad Agitador");

            

            toolTip.SetToolTip(Acido, "Dosificar ácido");
            toolTip.SetToolTip(Base, "Dosificar base");

            toolTip.SetToolTip(PausaButtonResidencia, "Pausar residencia");
            toolTip.SetToolTip(StopButtonResidencia, "Detener residencia");

            toolTip.SetToolTip(buttonPauseTrasvase, "Pausar trasvase");
            toolTip.SetToolTip(buttonEstabilizar, "Estabilizar");
        }

        private void ButtonStopTrasvase_Click(object sender, EventArgs e) {
            reactor.StopTrasvase(false);
            
        }

        private void VisibleLabel( Label label,bool  isVisible) { 
              label.Visible = isVisible; 
        }

        public void ActulizarPhLimits(string min, string max) {

            labelPhMax?.Invoke(new actualizarLabels(ActualizarTexto), labelPhMax, $"PhMax:{max}");
            labelPhMin?.Invoke(new actualizarLabels(ActualizarTexto), labelPhMin, $"PhMin:{min}");
        }

        private void ButtonEstabilizar_Click(object sender, EventArgs e) {
            if (reactor.timerPrincipal.Enabled)
                return;

            reactor.ActualizarPhLimites(false);
            reactor.SetTimeNow();
            Thread.Sleep(10);
            reactor.Escribir("LecturaOn");
            Thread.Sleep(10);
            reactor.Escribir("AgitadorOn");
            CambiarColor(Color.Yellow);
         
        }

        public void CambiarColor(Color color) {
            ModuloGroupBox.ForeColor=color;

        }

        private void ControlReactores_Load(object sender, EventArgs e)
        {

        }
    }
}
