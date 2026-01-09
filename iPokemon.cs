using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IPOkemonGrupal
{
    interface iPokemon
    {
        int turnosCubierto { get; set; } // Turnos que le quedan al pokemon con escudo
        double VidaMaxima { get; }
        Movimiento AtaqueDebil { get; }
        Movimiento AtaqueFuerte { get; }
        Movimiento MovDescanso{ get; }
        Movimiento MovDefensivo { get; }
        IList<Movimiento> Movimientos { get; }
        double Vida { get; set; }
        double Energia { get; set; }
        string Nombre { get; set; } 
        string Categoría { get; set; } 
        string Tipo { get; set; } 
        double Altura { get; set; } // En metros
        double Peso { get; set; } // En kilos
        string Evolucion { get; set; } 
        string Descripcion { get; set; } 

        bool isFacingRight { get; set; } 

        List<string> Inmunidades { get; }
        List<string> FortalezasDobles { get; }
        List<string> FortalezasNormales { get; }
        List<string> Debilidades { get; }
        List<string> Superdebilidades { get; }

        void verFondo(bool ver);
        void verFilaVida(bool ver);
        void verFilaEnergia(bool ver);
        void verPocionVida(bool ver);
        void verPocionEnergia(bool ver);
        void verNombre(bool ver);
        void verEscudo(bool ver);
        void UsarPocionVida();
        void UsarPocionEnergia();


        void activarAniIdle(bool activar);
        void animacionAtaqueFlojo();
        void animacionAtaqueFuerte();
        void animacionDefensa();
        void animacionDescasar();

        void animacionCansado();
        void animacionNoCansado();
        void animacionHerido();
        void animacionNoHerido();
        void animacionDerrota();
        void ComprobarEstado();

        double CalcularMultiplicador(string tipoAtaque);
        void RecibirDanio(double danio, string tipo);
        double Atacar(int indiceMovimiento);
    }
    public class Movimiento
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; } // Ej: "Lucha", "Tierra"
        public double Danio { get; set; } // Daño que hace el movimiento, si es negativo se cura a si mismo
        public double Energia { get; set; } // Energía que consume el movimiento, si es negativa regenera
    }
}
