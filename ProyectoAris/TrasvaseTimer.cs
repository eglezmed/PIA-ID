using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Timer = System.Timers.Timer;

namespace ProyectoAris {
    public class TrasvaseTimer {

        private int bolosDiv;
        private int bolosRemaining;
        private int pausa;
        private int activo;
        private float mlpersecond;

        private bool travaseOn = false;
        private string nombre;

        Timer timerActivo=new Timer();
        Timer timerDelay=new Timer();

        SerialPort puerto;

        public TrasvaseTimer(SerialPort puerto, string nombre) {
            this.puerto = puerto;
            this.nombre = nombre;
            mlpersecond = float.Parse(ConfigurationManager.AppSettings["mlporsegundo"]);
        }
        
        public void Start(bool boton, int ml) {
            pausa = int.Parse(ConfigurationManager.AppSettings[$"{nombre}Paus"]);
            bolosDiv = int.Parse(ConfigurationManager.AppSettings[$"{nombre}Bol"]);
            //boton
            if (boton && !travaseOn) {
                bolosRemaining = bolosDiv;
                int ml1= int.Parse(ConfigurationManager.AppSettings[$"{nombre}Tras"]);
                activo = (int)((ml1 / bolosDiv) / mlpersecond * 1000);

            } else {//residencia
                int bolosMas = ml / bolosDiv;
                bolosRemaining += bolosMas;
                


            }



            



        }





    }
}
