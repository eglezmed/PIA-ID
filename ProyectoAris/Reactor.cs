using System;
using System.IO.Ports;
using System.Configuration;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using Timer = System.Timers.Timer;
using System.Timers;
using System.Drawing;

namespace ProyectoAris { 

    public class Reactor {

        private string phMax;
        private string phMin;
       
        public string nombre;
        public string COM;

        public bool isReciculador = false;
        

        public event Tiempos EventPrincipal;
        public event Tiempo EventTrasvase;

        private readonly SerialPort puerto;       
        public ControlReactores control;

        public event Mensajes Exportar;
        public event Mensajes Ph;
        public event Mensajes Temp;
        public event Mensajes MensajeReciculador;
        public event Mensajes2 MensajePhRef;
        public event Ring NombreReactor;
        public event OnOff EventOnOff;
        public event PhLimits PhLimits;
        public event CambiarColor cambiarColor;
        public event LimpiarPantalla limpiar;

        private readonly List<Temporizador> temporizadorResidenciasList=new List<Temporizador>();
        private readonly List<Temporizador> temporizadorListElimRes=new List<Temporizador>();
        private readonly Queue<Temporizador> trasvaseList= new Queue<Temporizador>();

        DateTime horaInicio;
        DatosSQL datosSQL;

        public readonly Timer timerPrincipal = new Timer(1000);
        public readonly Timer timerTrasvase = new Timer();

        public Reactor(string COM) {
            
            this.COM=COM;
            puerto=new SerialPort(COM, int.Parse(ConfigurationManager.AppSettings["BaudRate"]));
            puerto.DataReceived+=new SerialDataReceivedEventHandler(DatosResibidos);
            puerto.WriteTimeout=1000;
            puerto.ReadTimeout=0;            
            puerto.Open();
            
        }

        private void InicioReactores() {
            timerPrincipal.Elapsed += new ElapsedEventHandler(Principal_Tick);
            timerTrasvase.Elapsed += new ElapsedEventHandler(Trasvase_Tick);
            ActualizarPhLimites(false);
            
        }

        private void DatosResibidos(object sender, SerialDataReceivedEventArgs e) {
            Procesado(sender);
        }

        private void Procesado(object sender){
            
            SerialPort port = (SerialPort)sender;
            string dato;
            try { dato = port.ReadTo("\r").Trim(); } catch { return; }            
           
            string[] datos;
            datos = dato.Split(':');       
            TimeSpan timeSpan;

            if (isReciculador) 
                MensajeReciculador?.Invoke(dato);             
            else if (Program.nombreModulos.Contains(dato)) {
                if (dato == "?") {
                    nombre = "Recirculador";
                    isReciculador = true;
                } else if (nombre == null) {

                    nombre = dato;
                    InicioReactores();
                }
                NombreReactor?.Invoke();
            } 
            else {
                if (datos[0] == "Agit")
                    EventOnOff?.Invoke(datos);
                else if (datos[0] == "PH")
                    Ph?.Invoke(datos[1].Trim());
                else if (datos[0] == "TEMP")
                    Temp?.Invoke(datos[1].Trim());
                else if (datos[0] == "Export")
                    Exportar?.Invoke(datos[1].Trim());
                else if (datos[0] == "PhMax" || datos[0] == "PhMin")
                    MensajePhRef?.Invoke(nombre, datos[0].Trim(), datos[1].Trim());
                control?.LabelActualizar(dato);


                //Escribir
                if (Program.tablaActual != null)
                    switch (datos[0]) {
                        case "PH":
                            if (datosSQL != null && datosSQL.Reactor != null) {

                                timeSpan = DateTime.Now.Subtract(horaInicio);
                                datosSQL.TimePh = timeSpan.TotalSeconds.ToString();
                                datosSQL.Ph = datos[1];
                                datosSQL.Fecha = DateTime.Now.ToShortDateString();
                                datosSQL.Hora = DateTime.Now.ToShortTimeString();
                                if (timerPrincipal.Enabled)
                                    datosSQL.Residencia = "Activa";
                                else 
                                    datosSQL.Residencia = "Desactiva";                                
                                SQLiteConexion.SaveDatos(datosSQL, Program.tablaActual);

                            }
                            break;
                        case "TEMP":
                            datosSQL = new DatosSQL {Reactor = nombre};
                            timeSpan = DateTime.Now.Subtract(horaInicio);
                            datosSQL.TimeTemperatura = timeSpan.TotalSeconds.ToString();
                            datosSQL.Temperatura = datos[1];

                            break;
                        case "Speed":
                            if (datosSQL != null && datosSQL.Reactor != null) {
                                timeSpan = DateTime.Now.Subtract(horaInicio);
                                datosSQL.TimeRPM = timeSpan.TotalSeconds.ToString();
                                datosSQL.RPM = datos[1];
                            }
                            break;
                        case "Trasvase":
                            if (datosSQL != null && datosSQL.Reactor != null) {
                                timeSpan = DateTime.Now.Subtract(horaInicio);
                                datosSQL.TimeTrasvase = timeSpan.TotalSeconds.ToString();
                                datosSQL.Trasvase = datos[1];
                            }
                            break;
                       
                    }
            }
            

        }

        public void Escribir(string dato) {         
                if (puerto.IsOpen) {
                    puerto.Write(dato + "\r");
                }
        }

        public void Start() {
            Start(false,null,null,null,null,false);
        }

        public void Start(bool isCalendario,string tiempo,string trasvase,string phMin,string phMax,bool Establizar) {

            if (temporizadorResidenciasList.Count == 0||isCalendario) {
                Temporizador temporizadorNuevo = new Temporizador();
                temporizadorResidenciasList.Add(temporizadorNuevo);
                string timeString;
                temporizadorNuevo.estabilizar= Establizar;
                if (isCalendario) {
                    timeString = tiempo;
                    temporizadorNuevo.ml = trasvase;
                    this.phMin = phMin;
                    this.phMax = phMax;
                    
                } else {
                    timeString = ConfigurationManager.AppSettings[$"{nombre}Res"];
                    temporizadorNuevo.ml = ConfigurationManager.AppSettings[$"{nombre}Tras"];
                    
                }               
                
                string[] timeTimes = timeString.Split(':');             
                temporizadorNuevo.segundos = int.Parse(timeTimes[0]) * 3600 + int.Parse(timeTimes[1]) * 60 + int.Parse(timeTimes[2]);
                if (temporizadorResidenciasList.Count==1)
                    horaInicio = DateTime.Now;

            }
            Escribir("LecturaOn");
            Thread.Sleep(10);
            Escribir("AgitadorOn");
            ActualizarPhLimites(isCalendario);
            timerPrincipal.Start();
            cambiarColor?.Invoke(Color.LightGreen);
        }

        public void StartTrasvase() {
            StartTrasvase(false,null);
        }

        public void StartTrasvase(bool residencia, Temporizador temporizador) {
            double mlperSecond = float.Parse(ConfigurationManager.AppSettings["mlporsegundo"]);
            int bolos = int.Parse(ConfigurationManager.AppSettings[$"{nombre}Bol"]);
            int pausaSeg = int.Parse(ConfigurationManager.AppSettings[$"{nombre}Paus"]);
            float ml;            
            if (residencia) {
                ml = float.Parse(temporizador.ml);
                temporizador.milisegundosPorBolo = (int)Math.Round(ml/mlperSecond/bolos*1000);
                temporizador.bolos= bolos;
                temporizador.pausaMilisegundos = pausaSeg*1000;
                temporizador.milisegundos = temporizador.milisegundosPorBolo;
                trasvaseList.Enqueue(temporizador);
                
            } else if (trasvaseList.Count==0){
                Temporizador temporizadorTemp= new Temporizador();
                ml = int.Parse(ConfigurationManager.AppSettings[$"{nombre}Tras"]);                
                temporizadorTemp.milisegundosPorBolo = (int)Math.Round(ml / mlperSecond / bolos * 1000);
                temporizadorTemp.bolos = bolos;
                temporizadorTemp.pausaMilisegundos = pausaSeg * 1000;
                temporizadorTemp.milisegundos = temporizadorTemp.milisegundosPorBolo;
                trasvaseList.Enqueue(temporizadorTemp);
            }
            Escribir("TrasvaseOn");
            Escribir("LecturaOn");
            cambiarColor?.Invoke(Color.LightGreen); 
            if(trasvaseList.Count==1)
                timerTrasvase.Interval= 100;
            timerTrasvase.Start();

        }

        public void Pausar() {
            Escribir("TrasvaseOff");
            Thread.Sleep(10);
            Escribir("LecturaOff");
            Thread.Sleep(10);
            Escribir("AgitadorOff");
            timerPrincipal.Stop();
            cambiarColor?.Invoke(Color.Red);
            limpiar?.Invoke();
        }

        public void PausarTras() {
            timerTrasvase.Stop();
            Escribir("LecturaOff");            
            Thread.Sleep(10);
            Escribir("TrasvaseOff");
            cambiarColor?.Invoke(Color.Red);
            limpiar?.Invoke();
        }

        public void ActualizarPhLimites(bool isCalendar) {
            if(!isCalendar) {
                phMax = ConfigurationManager.AppSettings[$"{nombre}Max"];
                phMin = ConfigurationManager.AppSettings[$"{nombre}Min"];
            }            
            Escribir($"PhMax,{phMax}");
            Thread.Sleep(15);
            Escribir($"PhMin,{phMin}");
            PhLimits?.Invoke(phMin, phMax);

        }

        public void StopTrasvase(bool estabilizar) {            
            Escribir("TrasvaseOff");
            Thread.Sleep(10);
            if (!estabilizar) {
                Escribir("LecturaOff");
                Thread.Sleep(10);
                limpiar?.Invoke();
                cambiarColor?.Invoke(Color.Red);
            }
            else
                cambiarColor?.Invoke(Color.Yellow);
            timerTrasvase.Stop();                        
            EventTrasvase?.Invoke(0);            

        }

        public void Stop() {            
            Escribir("LecturaOff");
            Thread.Sleep(10);
            Escribir("AgitadorOff");
            if(trasvaseList.Count==0)
                cambiarColor?.Invoke(Color.Red);
            limpiar?.Invoke();
            timerPrincipal.Stop();          

            foreach (Temporizador t in temporizadorResidenciasList)
                t.segundos = 0;            
            EventPrincipal?.Invoke(temporizadorResidenciasList);
            temporizadorResidenciasList.Clear();
        }

        private void Trasvase_Tick(object sender, ElapsedEventArgs e) {            
            if (trasvaseList.Count > 0) {
                if (trasvaseList.Peek().isPausa) {
                    trasvaseList.Peek().isPausa = false;
                    timerTrasvase.Stop();
                    timerTrasvase.Interval = 100;
                    Escribir("TrasvaseOn");
                    timerTrasvase.Start();
                }
                    
                trasvaseList.Peek().milisegundos -= 100;
                if (trasvaseList.Peek().milisegundos <= 0) {
                    trasvaseList.Peek().bolos--;
                    if (trasvaseList.Peek().bolos <= 0) {
                        Temporizador ultimo = trasvaseList.Dequeue();
                        if (trasvaseList.Count == 0)
                            StopTrasvase(ultimo.estabilizar);
                    } else {
                        timerTrasvase.Stop();
                        timerTrasvase.Interval = trasvaseList.Peek().pausaMilisegundos;
                        trasvaseList.Peek().milisegundos = trasvaseList.Peek().milisegundosPorBolo;
                        trasvaseList.Peek().isPausa= true;
                        Escribir("TrasvaseOff");
                        timerTrasvase.Start();
                    }
                }
                    

            }
            else
                timerTrasvase.Stop();                    
            if(trasvaseList.Count>0)
                EventTrasvase?.Invoke(trasvaseList.Peek().milisegundos);
            else
                EventTrasvase?.Invoke(0);

        }

        private void Principal_Tick(Object source, ElapsedEventArgs e) {           
            temporizadorListElimRes.Clear();
            foreach (Temporizador t in temporizadorResidenciasList) {
                t.segundos--;
                if (t.segundos <= 0) {
                    temporizadorListElimRes.Add(t);
                    StartTrasvase(true, t);
                }
            }
            foreach (Temporizador t in temporizadorListElimRes) {               
                temporizadorResidenciasList.Remove(t);
            }

            if (temporizadorResidenciasList.Count == 0)                
                Stop();
            temporizadorListElimRes.Clear();
            EventPrincipal?.Invoke(temporizadorResidenciasList);                           

        }
        public void SetTimeNow() {
            horaInicio = DateTime.Now;
        }
    }
}
