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
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace ControlDeUsuario
{
    public sealed partial class PachirisuNSL : UserControl, IPOkemonGrupal.iPokemon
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

        DispatcherTimer dtTime;
        public PachirisuNSL()
        {
            this.InitializeComponent();
            this.Loaded += MainPage_Loaded;
            StartIdleAnimation();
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
            get { return this.pbVida.Value; }
            set { this.pbVida.Value = value; }
        }

        public double Energia
        {
            get { return this.pbEnergia.Value; }
            set { this.pbEnergia.Value = value; }
        }


        public string Nombre {
            get { return this.tbNombre.Text; }
            set { this.tbNombre.Text = value; }
        }
        public string Categoría {
            get { return this.tbCategoria.Text; }
            set { this.tbCategoria.Text = value; }
        }
        public string Tipo {
            get { return this.tbTipo.Text; }
            set { this.tbCategoria.Text = value; }
        }
        public double Altura
        {
            get { return double.Parse(this.tbAltura.Text); }
            set { this.tbAltura.Text = value.ToString(); }
        }
        public double Peso
        {
            get { return double.Parse(this.tbPeso.Text); }
            set { this.tbPeso.Text = value.ToString(); }
        }
        public string Evolucion {
            get { return this.tbEvolucion.Text; }
            set { this.tbEvolucion.Text = value; }
        }
        public string Descripcion {
            get { return this.tbDescripcion.Text; }
            set { this.tbDescripcion.Text = value; }
        }

        
        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus(FocusState.Programmatic);
        }

        private void usarPocimaVida(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += increaseHealth;
            dtTime.Start();
            this.imRPotion.Visibility = Visibility.Collapsed;
        }

        private void increaseHealth(object sender, object e)
        {
            this.pbVida.Value += 0.5;
            if (pbVida.Value >= 100)
            {
                this.dtTime.Stop();
            }
        }

        private void usarPocimaEnergia(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += increaseEnergy;
            dtTime.Start();
            this.imYPotion.Visibility = Visibility.Collapsed;
        }

        private void increaseEnergy(object sender, object e)
        {
            this.pbEnergia.Value += 0.5;
            if (pbEnergia.Value >= 100)
            {
                this.dtTime.Stop();
            }
        }

        // Animaciones
        private void StartIdleAnimation()
        {
            Storyboard sb = (Storyboard)this.Resources["Idle"];
            sb.Begin();
        }

        public void verFondo(bool verfondo)
        {
            if (verfondo)
            {
                this.grPrincipal.Background.Opacity=100;
            }
            else
            {
                this.grPrincipal.Background.Opacity = 0;
            }
        }

        public void verFilaVida(bool ver)
        {
            this.pbVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            this.imRPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            this.imCorazon.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }


        public void verFilaEnergia(bool ver)
        {
            this.pbEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            this.imYPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            this.imEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionVida(bool ver)
        {
            this.imRPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionEnergia(bool ver)
        {
            this.imYPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verNombre(bool ver)
        {
            this.tbNombre.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                Storyboard sb = (Storyboard)this.Resources["Escudo"];
                sb.Begin();
            }
            else
            {
                Storyboard sb = (Storyboard)this.Resources["Escudont"];
                sb.Begin();
            }
        }

        public void activarAniIdle(bool activar)
        {
            Storyboard sb = (Storyboard)this.Resources["Idle"];
            if (activar)
            {
                sb.RepeatBehavior = RepeatBehavior.Forever;
                sb.Begin();
            }
            else
            {
                sb.Stop();
            }
        }

        public void animacionAtaqueFlojo()
        {
            Storyboard sb = (Storyboard)this.Resources["Ataque_Debil"];
            sb.Begin();
        }

        public void animacionAtaqueFuerte()
        {
            Storyboard sb = (Storyboard)this.Resources["Ataque_Fuerte"];
            sb.Begin();
        }

        public void animacionDefensa()
        {
            Storyboard sb = (Storyboard)this.Resources["Escudo"];
            sb.Begin();
        }

        public void animacionDescasar()
        {
            Storyboard sb = (Storyboard)this.Resources["Mimir"];
            sb.Begin();
        }

        public void animacionCansado()
        {
            Storyboard sb = (Storyboard)this.Resources["Cansado"];
            sb.Begin();
        }

        public void animacionNoCansado()
        {
            Storyboard sb = (Storyboard)this.Resources["Cansado"];
            sb.Stop();
        }

        public void animacionHerido()
        {
            Storyboard sb = (Storyboard)this.Resources["Herido"];
            sb.Begin();
        }

        public void animacionNoHerido()
        {
            Storyboard sb = (Storyboard)this.Resources["Heridont"];
            sb.Begin();
        }

        public void animacionDerrota()
        {
            Storyboard sb = (Storyboard)this.Resources["Derrotado"];
            sb.Begin();
        }

        public void animacionReset()
        {
            Storyboard sb = (Storyboard)this.Resources["Derrotado"];
            sb.Stop();
            sb = (Storyboard)this.Resources["Mimir"];
            sb.Stop();
            sb = (Storyboard)this.Resources["Escudo"];
            sb.Stop();
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> { };

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { "Acero", "Eléctrico", "Volador" };

        public List<string> Debilidades => new List<string> { "Tierra" };

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Puño Mareo",
            Tipo = "Normal",
            Danio = 25,
            Energia = 15
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Trueno",
            Tipo = "Eléctrico",
            Danio = 50,
            Energia = 50
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Escudo medieval",
            Tipo = "Acero",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Siesta Voltaica",
            Tipo = "Eléctrico",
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