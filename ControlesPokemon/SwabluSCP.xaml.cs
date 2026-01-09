using IPOkemonGrupal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace ProyectoUWPenBlanco
{

    public sealed partial class SwabluSCP : UserControl, iPokemon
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
        private double vidaMaxima = 85;
        public double VidaMaxima
        {
            get => vidaMaxima;
            set
            {
                vidaMaxima = value;
                pbHealth.Maximum = vidaMaxima;
                if (Vida > vidaMaxima)
                    Vida = vidaMaxima;
                else
                    pbHealth.Value = Vida; // actualiza barra para reflejar vida actual
            }
        }

        private double _vida = 100; // VIDA INICIAL A 100
        private double _energia = 100;
        DispatcherTimer dtTime;
        DispatcherTimer dtTime2;

        public SwabluSCP()
        {
            this.InitializeComponent();
            Movimientos = new List<Movimiento>
            {
                AtaqueDebil,
                AtaqueFuerte,
                MovDefensivo,
                MovDescanso
            };
            pbHealth.Maximum = VidaMaxima; // Establece el máximo de la barra de vida
            Vida = VidaMaxima;
            Energia = 100;

        }

        public double Vida
        {
            get => _vida;
            set
            {
                _vida = value;
                pbHealth.Value = _vida;
            }
        }
        public double Energia
        {
            get => _energia;
            set
            {
                _energia = value;
                EnergiaProgressBar.Value = _energia;
            }
        }

        public string Nombre
        {
            get => "Swablu";
            set => PokemonNameTextBlock.Text = value;
        }

        public string Categoría
        {
            get => "Pájaro Algodón";
            set { }
        }

        public string Tipo
        {
            get => "Normal / Volador";
            set { }
        }

        public double Altura
        {
            get => 0.4;
            set { }
        }

        public double Peso
        {
            get => 1.2;
            set { }
        }

        public string Evolucion
        {
            get => "Altaria";
            set { }
        }

        public string Descripcion
        {
            get => "Tiene alas cubiertas de una suave pluma que parecen nubes. Le encanta posarse en la cabeza de la gente.";
            set { }
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> {"Fantasma","Tierra"};

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { "Planta", "Bicho" };

        public List<string> Debilidades => new List<string> { "Hielo", "Eléctrico", "Roca" };

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Bote",
            Tipo = "Volador",
            Danio = 35,
            Energia = 30
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Tornado",
            Tipo = "Volador",
            Danio = 50,
            Energia = 40
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Escudo Nube",
            Tipo = "Volador",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Curación variocolor",
            Tipo = "Normal",
            Danio = 30,
            Energia = -50
        };

        public IList<Movimiento> Movimientos { get; private set; }


        public void activarAniIdle(bool activar)
        {

            if (activar)
            {
                Movimiento_estático.Begin();
            }
            else
            {
                Movimiento_estático.Stop();
            }
        }

        public void animacionAtaqueFlojo()
        {
            esfera_ataque_debil.Visibility = Visibility.Visible;
            Ataque_Débil.Begin();
            media.Source = new Uri("ms-appx:///ControlesPokemon/AssetsSwabluSCP/Débil.mp3");

            // Al terminar, ejecutar la inversa
            Ataque_Débil.Completed += (s, e) =>
            {
                Ataque_Débil_Inverso.Begin();
            };

        }

        public void animacionAtaqueFuerte()
        {
            Tornado.Visibility = Visibility.Visible;
            NUBES.Visibility = Visibility.Visible;
            media.Source = new Uri("ms-appx:///ControlesPokemon/AssetsSwabluSCP/Viento.mp3");
            Ataque_fuerte.Begin();
        }

        public void animacionCansado()
        {
            Cansado.Begin();
        }

        public void animacionDefensa()
        {
            Escudo.Visibility = Visibility.Visible;
            Escudo1.Begin();
        }

        public void animacionDerrota()
        {
            ojo_cerrado_derecho.Visibility = Visibility.Visible;
            ojo_cerrado_izquierdo.Visibility = Visibility.Visible;
            media.Source = new Uri("ms-appx:///ControlesPokemon/AssetsSwabluSCP/Derrotado.mp3");
            Derrotado.Begin();
        }

        public void animacionDescasar()
        {
            {
                Aro_curación.Visibility = Visibility.Visible;
                Recuperación.Begin();
                media.Source = new Uri("ms-appx:///ControlesPokemon/AssetsSwabluSCP/Recuperación.mp3");
                media.Play();
            }
        }

            public void animacionHerido()
        {
            Corte.Visibility = Visibility.Visible;
            Corte1.Visibility = Visibility.Visible;
            Herido.Begin();
            ojo_der_Copiar.Visibility = Visibility.Visible;
            ojo_der_Copiar.Opacity = 1;
        }

        public void animacionNoCansado()
        {
            Cansado_Invertir.Begin();
        }

        public void animacionNoHerido()
        {
            Herido.Stop();
            Corte.Visibility = Visibility.Collapsed;
            Corte1.Visibility = Visibility.Collapsed;
            Corte.Opacity = 0;
            Corte1.Opacity = 0;
            ojo_der_Copiar.Visibility = Visibility.Collapsed;
            ojo_der_Copiar.Opacity = 0;
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                Escudo.Visibility = Visibility.Visible;
                Escudo.Opacity = 1;
                Escudo1.Begin();
                media.Source = new Uri("ms-appx:///ControlesPokemon/AssetsSwabluSCP/Escudo.mp3");
            }
            else
            {
                Escudo1.Stop();
                Escudo.Opacity = 0;
                Escudo.Visibility = Visibility.Collapsed;
            }
        }

        public void verFilaEnergia(bool ver)
        {
            EnergiaProgressBar.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaVida(bool ver)
        {
            pbHealth.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFondo(bool ver)
        {
            Grid_Swablu.Background.Opacity = ver ? 1 : 0;
        }

        public void verNombre(bool ver)
        {
            PokemonNameTextBlock.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionEnergia(bool ver)
        {
            Pocion_energia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionVida(bool ver)
        {
            Pocion_vida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }
        private void usePotionRed(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += increaseHealth;
            dtTime.Start();
            this.Pocion_vida.Visibility = Visibility.Collapsed;
        }

        private void usePotionYellow(object sender, PointerRoutedEventArgs e)
        {
            dtTime2 = new DispatcherTimer();
            dtTime2.Interval = TimeSpan.FromMilliseconds(100);
            dtTime2.Tick += increaseEnergy;
            dtTime2.Start();
            this.Pocion_energia.Visibility = Visibility.Collapsed;
        }
        private void increaseHealth(object sender, object e)
        {
            this.pbHealth.Value += 0.5;
            if (pbHealth.Value >= 100)
            {
                this.dtTime.Stop();
            }
        }
        private void increaseEnergy(object sender, object e)
        {
            this.EnergiaProgressBar.Value += 0.5;
            if (EnergiaProgressBar.Value >= 100)
            {
                this.dtTime2.Stop();
            }
        }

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
