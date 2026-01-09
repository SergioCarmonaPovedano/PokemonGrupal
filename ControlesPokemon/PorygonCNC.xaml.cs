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
using Windows.UI.Xaml.Media.Animation;
using IPOkemonGrupal;

namespace ProyectoUWPenBlanco
{
    public sealed partial class PorygonCNC : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 80;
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

        private DispatcherTimer dtTime;
        private double targetHealth;

        public double Vida
        {
            get => pbVida.Value;
            set => pbVida.Value = value;
        }

        public double Energia
        {
            get => energy_progressbar.Value;
            set => energy_progressbar.Value = value;
        }

        public string Nombre
        {
            get => pokeName.Text;
            set => pokeName.Text = value;
        }

        public string Categoría { get; set; } = "Virtual";
        public string Tipo { get; set; } = "Normal";
        public double Altura { get; set; } = 0.8;
        public double Peso { get; set; } = 36.5;
        public string Evolucion { get; set; } = "Porygon2";
        public string Descripcion { get; set; } =
            "Porygon es capaz de moverse libremente en el ciberespacio. Su código fue diseñado por humanos.";

        public PorygonCNC()
        {
            this.InitializeComponent();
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

        private void PlayAnimation(Storyboard animation, MediaElement sound)
        {
            estatico.Stop();
            animation.Completed += (s, e) =>
            {
                animation.Completed -= Animation_Completed;
                activarAniIdle(true);
            };
            animation.Begin();
            sound?.Play();
        }

        private void Animation_Completed(object sender, object e)
        {
            var animation = sender as Storyboard;
            if (animation != null)
            {
                animation.Completed -= Animation_Completed;
            }
        }

        private void RedPotion_Tapped(object sender, TappedRoutedEventArgs e)
        {
            UsePotionRed();
        }

        private void YellowPotion_Tapped(object sender, TappedRoutedEventArgs e)
        {
            usePotionYellow();
        }

        private void UsePotionRed()
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += IncreaseHealth;
            targetHealth = pbVida.Value + (pbVida.Maximum * 0.15);
            if (targetHealth > pbVida.Maximum)
            {
                targetHealth = pbVida.Maximum;
            }
            dtTime.Start();
        }

        private void usePotionYellow()
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += IncreaseEnergy;
            targetHealth = energy_progressbar.Value + (energy_progressbar.Maximum * 0.15);
            if (targetHealth > energy_progressbar.Maximum)
            {
                targetHealth = energy_progressbar.Maximum;
            }
            dtTime.Start();
        }

        private void IncreaseHealth(object sender, object e)
        {
            pbVida.Value += 0.5;
            if (pbVida.Value >= targetHealth)
            {
                dtTime.Stop();
            }
        }

        private void IncreaseEnergy(object sender, object e)
        {
            energy_progressbar.Value += 0.5;
            if (energy_progressbar.Value >= targetHealth)
            {
                dtTime.Stop();
            }
        }

        public void verFondo(bool ver)
        {
            this.gridGeneral.Background.Opacity = ver ? 1 : 0;
        }

        public void verFilaVida(bool ver)
        {
            this.gridGeneral.RowDefinitions[0].Height = ver ? new GridLength(50) : new GridLength(0);
            iconoVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaEnergia(bool ver)
        {
            this.gridGeneral.RowDefinitions[1].Height = ver ? new GridLength(50) : new GridLength(0);
            iconoEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionVida(bool ver)
        {
            this.pocimaVida.Width = ver ? 50 : 0;
        }

        public void verPocionEnergia(bool ver)
        {
            this.pocimaEnergia.Width = ver ? 50 : 0;
        }

        public void verNombre(bool ver)
        {
            this.gridGeneral.RowDefinitions[3].Height = ver ? new GridLength(50) : new GridLength(0);
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                conEscudo.Begin();
            }
            else
            {
                quitarConEscudo.Begin();
            }
        }

        public void activarAniIdle(bool activar)
        {
            if (activar)
            {
                estatico.Begin();
            }
            else
            {
                estatico.Stop();
            }
        }

        public void animacionAtaqueFlojo()
        {
            PlayAnimation(Ataque_Debil, soundAtaqueDebil);
        }

        public void animacionAtaqueFuerte()
        {
            PlayAnimation(Ataque_Fuerte, soundAtaqueFuerte);
        }

        public void animacionDefensa()
        {
            PlayAnimation(escudo, soundAtaqueEscudo);
        }

        public void animacionDescasar()
        {
            PlayAnimation(descanso, soundDescanso);
        }

        public void animacionCansado()
        {
            PlayAnimation(Cansado, null);
        }

        public void animacionNoCansado()
        {
            PlayAnimation(quitarCansado, null);
        }

        public void animacionHerido()
        {
            PlayAnimation(Herido, null);
        }

        public void animacionNoHerido()
        {
            PlayAnimation(quitarHerido, null);
        }

        public void animacionDerrota()
        {
            PlayAnimation(Derrotado, soundDerrotado);
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> {"Fantasma"};

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { };

        public List<string> Debilidades => new List<string> { "Lucha" };

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Picadura Férrea",
            Tipo = "Acero",
            Danio = 30,
            Energia = 20
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Picotazo Cuántico",
            Tipo = "Psíquico",
            Danio = 45,
            Energia = 35
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Defensa fuerte",
            Tipo = "Normal",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Reinicio",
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