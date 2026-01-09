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
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace RegiceVVG
{
    public sealed partial class RegiceVVG : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 300;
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

        DispatcherTimer dtTimeVida;
        DispatcherTimer dtTimeEnergia;

        public double Vida
        {
            get { return pbVida.Value; }
            set
            {
                pbVida.Value = value;
                if (pbVida.Value > VidaMaxima) pbVida.Value = VidaMaxima; // Máximo VidaMaxima
                if (pbVida.Value < 0) pbVida.Value = 0; // Mínimo 0
            }
        }

        public double Energia
        {
            get { return pbEnergia.Value; }
            set
            {
                pbEnergia.Value = value;
                if (pbEnergia.Value > 100) pbEnergia.Value = 100;
                if (pbEnergia.Value < 0) pbEnergia.Value = 0;
            }
        }

        public string Nombre { get; set; } = "Regice";
        public string Categoría { get; set; } = "Iceberg Pokémon";
        public string Tipo { get; set; } = "Hielo";
        public double Altura { get; set; } = 1.8;
        public double Peso { get; set; } = 175.0;
        public string Evolucion { get; set; } = "No evoluciona";
        public string Descripcion { get; set; } = "Regice tiene un cuerpo hecho de hielo ultrafrío.";


        public RegiceVVG()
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


        public void TextBlock_SelectionChanged(object sender, RoutedEventArgs e)
        {

        }
        public void usarPocionVida(object sender, PointerRoutedEventArgs e)
        {
            dtTimeVida = new DispatcherTimer();
            dtTimeVida.Interval = TimeSpan.FromMilliseconds(100);
            dtTimeVida.Tick += subirVida;
            dtTimeVida.Start();
            this.pocionVida.Visibility = Visibility.Collapsed;

        }
        public void subirVida(object sender, object e)
        {
            this.pbVida.Value += 0.5;
            if (pbVida.Value >= 100)
            {
                this.dtTimeVida.Stop();
            }
        }
        public void usarPocionEnergia(object sender, PointerRoutedEventArgs e)
        {
            dtTimeEnergia = new DispatcherTimer();
            dtTimeEnergia.Interval = TimeSpan.FromMilliseconds(100);
            dtTimeEnergia.Tick += subirEnergia;
            dtTimeEnergia.Start();
            this.pocionEnergia.Visibility = Visibility.Collapsed;

        }
        public void subirEnergia(object sender, object e)
        {
            this.pbEnergia.Value += 0.5;
            if (pbEnergia.Value >= 100)
            {
                this.dtTimeEnergia.Stop();
            }
        }
        public void ControlTeclas(object sender, KeyRoutedEventArgs e)
        {
            Storyboard sbaux7;
            Storyboard sbaux5;
            switch (e.Key)
            {
                case Windows.System.VirtualKey.Number7:
                    sbaux7 = (Storyboard)this.Resources["escudo1"];
                    sbaux7.Begin();
                    break;
                case Windows.System.VirtualKey.Number8:
                    sbaux7 = (Storyboard)this.Resources["escudo1"];
                    sbaux7.Stop();
                    break;
                case Windows.System.VirtualKey.Number1:
                    Storyboard sbaux = (Storyboard)this.Resources["ataque_fuerte"];
                    sbaux.Begin();
                    break;

                case Windows.System.VirtualKey.Number2:
                    Storyboard sbaux2 = (Storyboard)this.Resources["ataque_debil"];
                    sbaux2.Begin();
                    break;
                case Windows.System.VirtualKey.Number3:
                    Storyboard sbaux3 = (Storyboard)this.Resources["defensa"];
                    sbaux3.Begin();
                    break;
                case Windows.System.VirtualKey.Number4:
                    Storyboard sbaux4 = (Storyboard)this.Resources["descansar"];
                    sbaux4.Begin();
                    break;
                case Windows.System.VirtualKey.Number5:
                    sbaux5 = (Storyboard)this.Resources["herido"];
                    sbaux5.Begin();
                    break;
                case Windows.System.VirtualKey.Number6:
                    sbaux5 = (Storyboard)this.Resources["herido"];
                    sbaux5.Stop();
                    break;
                case Windows.System.VirtualKey.Number9:
                    sbaux5 = (Storyboard)this.Resources["cansado"];
                    sbaux5.Begin();
                    break;
                case Windows.System.VirtualKey.Number0:
                    sbaux5 = (Storyboard)this.Resources["derrota"];
                    sbaux5.Begin();
                    break;
            }

        }

        public void verFondo(bool ver)
        {
            fondo.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaVida(bool ver)
        {
            pbVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            pocionVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            corazon.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            filaVida.Height = ver ? new GridLength(50) : new GridLength(0);
        }

        public void verFilaEnergia(bool ver)
        {
            pbEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            pocionEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            rayo.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            filaEnergia.Height = ver ? new GridLength(50) : new GridLength(0);
        }

        public void verPocionVida(bool ver)
        {
            pocionVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionEnergia(bool ver)
        {
            pocionEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verNombre(bool ver)
        {
            nombre.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verEscudo(bool ver)
        {
            Storyboard escudo = (Storyboard)this.Resources["escudo1"];
            if (ver) escudo.Begin();
            else escudo.Stop();
        }


        public void activarAniIdle(bool activar)
        {
            Storyboard idle = (Storyboard)this.Resources["idle"];
            if (activar){
                idle.Begin();
            }else idle.Stop();
        }

        public void animacionAtaqueFlojo()
        {
            ((Storyboard)this.Resources["ataque_debil"]).Begin();
        }

        public void animacionAtaqueFuerte()
        {
            ((Storyboard)this.Resources["ataque_fuerte"]).Begin();
        }

        public void animacionDefensa()
        {
            ((Storyboard)this.Resources["defensa"]).Begin();
        }

        public void animacionDescasar()
        {
            ((Storyboard)this.Resources["descansar"]).Begin();
        }

        public void animacionCansado()
        {
            ((Storyboard)this.Resources["cansado"]).Begin();
        }

        public void animacionNoCansado()
        {
            ((Storyboard)this.Resources["cansado"]).Stop();
        }

        public void animacionHerido()
        {
            ((Storyboard)this.Resources["herido"]).Begin();
        }

        public void animacionNoHerido()
        {
            ((Storyboard)this.Resources["herido"]).Stop();
        }

        public void animacionDerrota()
        {
            ((Storyboard)this.Resources["derrota"]).Begin();
        }
        public bool isFacingRight
        {
            get => true;
            set { }
        }

        public List<string> Inmunidades => new List<string> { };

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { "Hielo" };

        public List<string> Debilidades => new List<string> { "Acero", "Fuego", "Lucha","Roca" };

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Placaje Hielo",
            Tipo = "Hielo",
            Danio = 50,
            Energia = 40
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Lanzamiento Helado",
            Tipo = "Hielo",
            Danio = 120,
            Energia = 100
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Bloque Gélido",
            Tipo = "Hielo",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Refrigeración Interna",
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
