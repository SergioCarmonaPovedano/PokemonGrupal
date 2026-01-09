using IPOkemonGrupal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;


// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace ProyectoUWPenBlanco
{
    public sealed partial class PsyduckERP : UserControl, IPOkemonGrupal.iPokemon
    {
        public void UsarPocionVida()
        {
            Vida += vidaMaxima * 0.5;
            verPocionVida(false);
        }
        public void UsarPocionEnergia()
        {
            Energia += 50;
            verPocionEnergia(false);
        }
        private double vidaMaxima = 70;
        public double VidaMaxima
        {
            get => vidaMaxima;
            set
            {
                vidaMaxima = value;
                pbVida.Maximum = vidaMaxima;
                if (Vida > vidaMaxima)
                    Vida = vidaMaxima;
                else
                    pbVida.Value = Vida; // actualiza barra para reflejar vida actual
            }
        }

        private MediaPlayer mpSonidos;
        public PsyduckERP()
        {
            this.InitializeComponent();
            mpSonidos = new MediaPlayer();
            Movimientos = new List<Movimiento>
                {
                    AtaqueDebil,
                    AtaqueFuerte,
                    MovDefensivo,
                    MovDescanso
                };

            Vida = VidaMaxima;
            pbVida.Maximum = VidaMaxima;
            Energia = 100;

        }


        public double Vida { get => pbVida.Value; set => pbVida.Value=value; }
        public double Energia { get => BarraEnergia.Value; set => BarraEnergia.Value = value; }
        public string Nombre { get; set; } = "Psyduck";
        public string Categoría { get; set; } = "Pato";
        public string Tipo { get; set; } = "Agua";
        public double Altura { get; set; } = 0.8;
        public double Peso { get; set; } = 19.6;
        public string Evolucion { get; set; } = "Golduck";
        public string Descripcion { get; set; } = "Psyduck sufre dolores de cabeza constantes. Cuando el dolor se intensifica, puede desatar poderes psíquicos de forma incontrolada.";

        private void PlaySound(string fileName)
        {
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri($"ms-appx:///ControlesPokemon/AssetsPsyduckERP/{fileName}"));
            mpSonidos.Play();
        }

        public void activarAniIdle(bool activar)
        {
            if(activar == true)
            {
                estatica.Begin();
            }
            else
            {
                estatica.Stop();
            }
            
        }

        public void animacionAtaqueFlojo()
        {
           PlaySound("debil1.wav");
           Ataque_Debil.Begin();

        }

        public void animacionAtaqueFuerte()
        {
            PlaySound("cascada1.wav");
            Ataque_Fuerte.Begin();
            
        }
        

        public void animacionCansado()
        {
            cansancio.Begin();
        }

        public void animacionDefensa()
        {
            PlaySound("barrera.wav");
            EstadoDefensa.Begin();

        }

        public void animacionDerrota()
        {
                muerto.Begin();
        }

        public void animacionDescasar()
        {
            recuperación.Begin();

        }

        public void animacionHerido()
        {
            herido.Begin();
        }

        public void animacionNoCansado()
        {
            cansancio.Stop();
        }

        public void animacionNoHerido()
        {
            herido.Stop();
        }

        public void verEscudo(bool ver)
        {
            if (ver == true)
            {
                Escudo.Visibility = Visibility.Visible;
            }
            else
            {
                Escudo.Visibility = Visibility.Collapsed;
            }   
        }

        public void verFilaEnergia(bool ver)
        {
            if (ver == true)
            {
                BarraEnergia.Visibility = Visibility.Visible;
                ImgRayo.Visibility = Visibility.Visible;
            }
            else
            {
                BarraEnergia.Visibility = Visibility.Collapsed;
                ImgRayo.Visibility = Visibility.Collapsed;
            }   
        }

        public void verFilaVida(bool ver)
        {
            if (ver == true)
            {
                pbVida.Visibility = Visibility.Visible;
                ImgCorazon.Visibility = Visibility.Visible;
            }
            else
            {
                pbVida.Visibility = Visibility.Collapsed;
                ImgCorazon.Visibility = Visibility.Collapsed;
            }
        }

        public void verFondo(bool ver)
        {
            if (ver == true)
            {
                imFondo.Visibility = Visibility.Visible;
            }
            else
            {
                imFondo.Visibility = Visibility.Collapsed;
            }   
        }

        public void verNombre(bool ver)
        {
            if (ver == true)
            {
                NombrePoke.Visibility = Visibility.Visible;
            }
            else
            {
                NombrePoke.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionEnergia(bool ver)
        {
            if (ver == true)
            {
                ImgEnergia.Visibility = Visibility.Visible;
            }
            else
            {
                ImgEnergia.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionVida(bool ver)
        {
            if (ver == true)
            {
                ImgCura.Visibility = Visibility.Visible;
            }
            else
            {
                ImgCura.Visibility = Visibility.Collapsed;
            }
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> { };

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { "Acero", "Agua", "Fuego", "Hielo" };

        public List<string> Debilidades => new List<string> { "Eléctrico", "Planta"};

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Paranormal",
            Tipo = "Psíquico",
            Danio = 30,
            Energia = 10
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Hidrobomba",
            Tipo = "Agua",
            Danio = 55,
            Energia = 40
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Muro Mental",
            Tipo = "Psíquico",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Meditación Profunda",
            Tipo = "Normal",
            Danio = 30,
            Energia = -50
        };

        public IList<Movimiento> Movimientos { get; private set; }


        public double CalcularMultiplicador(string tipoAtaque)
        {
            string tipo = tipoAtaque.Trim().ToLower();

            if (Inmunidades.Any(t => t.ToLower() == tipo))
                return 0.1;

            if (FortalezasDobles.Any(t => t.ToLower() == tipo))
                return 0.25;

            if (FortalezasNormales.Any(t => t.ToLower() == tipo))
                return 0.5;

            if (Debilidades.Any(t => t.ToLower() == tipo))
                return 2.0;

            if (Superdebilidades.Any(t => t.ToLower() == tipo))
                return 4.0;

            return 1.0;
        }

        private bool estabaCansado = false;
        private bool estabaHerido = false;

        public void ComprobarEstado()
        {
            if (Vida <= 0)
            {
                animacionDerrota();
                return;
            }

            bool estaCansado = Energia <= 30;
            bool estaHerido = Vida <= 30;

            if (estaCansado != estabaCansado)
            {
                if (estaCansado) animacionCansado();
                else animacionNoCansado();
                estabaCansado = estaCansado;
            }

            if (estaHerido != estabaHerido)
            {
                if (estaHerido) animacionHerido();
                else animacionNoHerido();
                estabaHerido = estaHerido;
            }
        }

        public void RecibirDanio(double danio, string tipo)
        {
            if (--turnosCubierto > 0)
            {
                Vida -= danio * 0.5 * CalcularMultiplicador(tipo);
                return;
            }
            else
            {
                verEscudo(false);
                Vida -= danio * CalcularMultiplicador(tipo);
            }
        }


        public double Atacar(int indiceMovimiento)
        {
            if (indiceMovimiento == 0)
            {
                Energia -= AtaqueDebil.Energia;
                animacionAtaqueFlojo();
                ComprobarEstado();
                return AtaqueDebil.Danio;
            }
            else if (indiceMovimiento == 1)
            {
                Energia -= AtaqueFuerte.Energia;
                animacionAtaqueFuerte();
                ComprobarEstado();
                return AtaqueFuerte.Danio;
            }
            else if (indiceMovimiento == 2)
            {
                turnosCubierto = 3;
                Energia -= MovDefensivo.Energia;
                animacionDefensa();
                ComprobarEstado();
            }
            else if (indiceMovimiento == 3)
            {
                Energia = Math.Min(Energia - MovDescanso.Energia, 100);
                Vida += MovDescanso.Danio;
                animacionDescasar();
                ComprobarEstado();
            }
            return 0;
        }

    }
}
