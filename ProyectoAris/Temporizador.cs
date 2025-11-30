using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;


namespace ProyectoAris {

    public class Temporizador {
        public int segundos = 0;
        public string ml;
        public bool estabilizar=false;

        public int milisegundos;
        public int milisegundosPorBolo;
        public int bolos;
        public int pausaMilisegundos;
        public bool isPausa=false;
    }
}
