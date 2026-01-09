using IPOkemonGrupal;
using System;
using System.Collections.Generic;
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
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace ProyectoUWPenBlanco
{
    public sealed partial class GardevoirAPM : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 200;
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


        public GardevoirAPM()
        {
            this.InitializeComponent();
            Movimientos = new List<Movimiento>
            {
                AtaqueDebil,
                AtaqueFuerte,
                MovDefensivo,
                MovDescanso
            };
            pbVida.Maximum = VidaMaxima;
            Vida = VidaMaxima;
            Energia = 100;

        }

        public double Vida
        {
            get => pbVida.Value; 
            set => pbVida.Value = value;
        }
        public double Energia
        {
            get => BarraEnergia.Value;
            set => BarraEnergia.Value = value;
        }
        public string Nombre { get; set; } = "Gardevoir";
        public string Categoría { get; set; } = "Abrazo";
        public string Tipo { get; set; } = "Psíquico / Hada";
        public double Altura { get; set; } = 1.6;
        public double Peso { get; set; } = 48.4;
        public string Evolucion { get; set; } = "Ralts → Kirlia → Gardevoir o Gallade";
        public string Descripcion { get; set; } = "Gardevoir es capaz de leer el futuro y distorsionar la dimensión para proteger a su entrenador. Su poder psíquico puede crear pequeños agujeros negros.";

        public void activarAniIdle(bool activar)
        {
            if (activar == true)
            {
                Estática.Begin();
            }
            else
            {
                Estática.Stop();
            }
        }

        public void animacionAtaqueFlojo()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/AtaqueFuerteSOund.mp3"));
            mpSonidos.Play();
            Ataque_Debil.Begin();
        }

        public void animacionAtaqueFuerte()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/impact-sound-effect-240901.mp3"));
            mpSonidos.Play();

            Ataque_Fuerte.Begin();
        }

        public void animacionCansado()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/gotaCansado.mp3"));
            mpSonidos.Play();

            Cansado.Begin();
        }

        public void animacionDefensa()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/space-attack-sound-effect-309133 (mp3cut.net).mp3"));
            mpSonidos.Play();

            Defensiva.Begin();
        }

        public void animacionDerrota()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/marimba-lose-250960.mp3"));
            mpSonidos.Play();

            Derrotado.Begin();
        }

        public void animacionNoDerrota()
        {
            Derrotado.Stop();
        }

        public void animacionDescasar()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/dreamy-bells-47721.mp3"));
            mpSonidos.Play();

            Descanso.Begin();
        }

        public void animacionHerido()
        {
            MediaPlayer mpSonidos = new MediaPlayer();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/hurt_c_08-102842.mp3"));
            mpSonidos.Play();

            Herido.Begin();
        }

        public void animacionNoCansado()
        {
            Cansado.Stop();
        }

        public void animacionNoHerido()
        {
            Herido.Stop();
        }

        public void verEscudo(bool ver)
        {
            if (ver == true)
            {
                MediaPlayer mpSonidos = new MediaPlayer();
                mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsGardevoirAPM/shield.mp3"));
                mpSonidos.Play();

                Escudo.Begin();
            }
            else
            {
                Escudo.Stop();
            }
        }

        public void verFilaEnergia(bool ver)
        {
            if(ver == true)
            {
                BarraEnergia.Visibility = Visibility.Visible;
                imgRayo.Visibility = Visibility.Visible;
            }
            else
            {
                BarraEnergia.Visibility = Visibility.Collapsed;
                imgRayo.Visibility = Visibility.Collapsed;
            }
        }

        public void verFilaVida(bool ver)
        {
            if(ver == true)
            {
                pbVida.Visibility = Visibility.Visible;
                imgCorazon.Visibility = Visibility.Visible;
            }
            else
            {
                pbVida.Visibility = Visibility.Collapsed;
                imgCorazon.Visibility = Visibility.Collapsed;
            }
        }

        public void verFondo(bool ver)
        {
            if (ver == true)
            {
                fondo.Visibility = Visibility.Visible;
            }
            else
            {
                fondo.Visibility = Visibility.Collapsed;
            }
        }

        public void verNombre(bool ver)
        {
            if(ver == true)
            {
                Name.Visibility = Visibility.Visible;
            }
            else
            {
                Name.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionEnergia(bool ver)
        {
            if (ver == true)
            {
                YellowPoti.Visibility = Visibility.Visible;
            }
            else
            {
                YellowPoti.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionVida(bool ver)
        {
            if (ver == true)
            {
                redPoti.Visibility = Visibility.Visible;
            }
            else
            {
                redPoti.Visibility = Visibility.Collapsed;
            }
        }

        public bool isFacingRight
        {
            get => true;
            set { }
        }

        public List<string> Inmunidades => new List<string> { "Dragón" };

        public List<string> FortalezasDobles => new List<string> { "Lucha" };

        public List<string> FortalezasNormales => new List<string> { "Psíquico" };

        public List<string> Debilidades => new List<string> { "Fantasma", "Acero", "Veneno"};

        public List<string> Superdebilidades => new List<string> { };

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Onda Vital",
            Tipo = "Hada",
            Danio = 50,
            Energia = 40
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Psicocarga",
            Tipo = "Psíquico",
            Danio = 100,
            Energia = 80
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Campo Protector",
            Tipo = "Psíquico",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Paz Mental",
            Tipo = "Normal",
            Danio = 30,
            Energia = -50
        };

        public IList<Movimiento> Movimientos { get; private set; }

        public int turnosCubierto { get; set; } = 0;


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
                if (estaCansado)
                    animacionCansado();
                else
                    animacionNoCansado();

                estabaCansado = estaCansado;
            }

            if (estaHerido != estabaHerido)
            {
                if (estaHerido)
                    animacionHerido();
                else
                    animacionNoHerido();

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
