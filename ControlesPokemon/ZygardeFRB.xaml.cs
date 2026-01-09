using IPOkemonGrupal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace ControlDeUsuarioPokemon
{
    public sealed partial class ZygardeFRB : UserControl, IPOkemonGrupal.iPokemon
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

        DispatcherTimer dtTimeRed;
        DispatcherTimer dtTimeYellow;
        MediaPlayer mpSonidos = new MediaPlayer();

        public double Vida
        {
            get { return this.pbVida.Value; }
            set { this.pbVida.Value = value; }
        }
        private bool verVida = true;
        public bool VerVida
        {
            get { return verVida; }
            set
            {
                this.verVida = value;
                if (!verVida)
                    this.gridGeneral.RowDefinitions[0].Height = new GridLength(0);
                else
                    this.gridGeneral.RowDefinitions[0].Height = new GridLength(50, GridUnitType.Pixel);
            }
        }
        public double Energia
        {
            get { return this.pbEnergia.Value; }
            set { this.pbEnergia.Value = value; }
        }
        private bool verEnergia = true;
        public bool VerEnergia
        {
            get { return verEnergia; }
            set
            {
                this.verEnergia = value;
                if (!verEnergia)
                    this.gridGeneral.RowDefinitions[1].Height = new GridLength(0);
                else
                    this.gridGeneral.RowDefinitions[1].Height = new GridLength(50, GridUnitType.Pixel);
            }
        }
        public string Nombre { get; set; } = "Zygarde (Forma Completa)";
        public string Categoría { get; set; } = "Equilibrio";
        public string Tipo { get; set; } = "Dragón / Tierra";
        public double Altura { get; set; } = 4.5;
        public double Peso { get; set; } = 610.0;
        public string Evolucion { get; set; } = "No evoluciona";
        public string Descripcion { get; set; } = "Cuando el ecosistema de Kalos se encuentra en peligro, aparece y revela su poder secreto. Nace cuando todas las células de Zygarde se han reunido, utilizando su fuerza para neutralizar a aquellos que dañan el ecosistema. Tiene suficiente poder para imponerse incluso a Xerneas o Yveltal.";

        public ZygardeFRB()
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

        public void verFondo(bool ver)
        {
            Visibility estado = ver ? Visibility.Visible : Visibility.Collapsed;

            Fondo.Visibility = estado;
        }

        public void verFilaVida(bool ver)
        {
            VerVida = ver;
        }

        public void verFilaEnergia(bool ver)
        {
            VerEnergia = ver;
        }

        public void verPocionVida(bool ver)
        {
            Visibility estado = ver ? Visibility.Visible : Visibility.Collapsed;

            imgPocVida.Visibility = estado;
        }

        public void verPocionEnergia(bool ver)
        {
            Visibility estado = ver ? Visibility.Visible : Visibility.Collapsed;

            imgPocEnergia.Visibility = estado;
        }

        public void verNombre(bool ver)
        {
            Visibility estado = ver ? Visibility.Visible : Visibility.Collapsed;

            txtPokemon.Visibility = estado;
        }

        public void verEscudo(bool ver)
        {
            Visibility estado = ver ? Visibility.Visible : Visibility.Collapsed;

            CEscudo.Visibility = estado;

            HexagonoCentro.Visibility = estado;
            Hexagono1.Visibility = estado;
            Hexagono11.Visibility = estado;
            Hexagono12.Visibility = estado;
            Hexagono13.Visibility = estado;
            Hexagono14.Visibility = estado;
            Hexagono15.Visibility = estado;
            HexagonoFuera.Visibility = estado;
            HexagonoFuera1.Visibility = estado;
            HexagonoFuera2.Visibility = estado;
            HexagonoFuera3.Visibility = estado;
            HexagonoFuera4.Visibility = estado;
            HexagonoFuera5.Visibility = estado;
            HexagonoFuera6.Visibility = estado;
            HexagonoFuera7.Visibility = estado;
            HexagonoFuera8.Visibility = estado;
            HexagonoFuera9.Visibility = estado;
            HexagonoFuera10.Visibility = estado;
            HexagonoFuera11.Visibility = estado;
        }

        private bool IdleEnEjecucion = false;
        private bool hexIdleEnEjecucion = false;
        public void activarAniIdle(bool activar)
        {
            if (activar)
            {
                AnimHexIdle.Begin();
                AnimIdle.Begin();
                IdleEnEjecucion = true;
                hexIdleEnEjecucion = true;
            }
            else
            {
                AnimHexIdle.Stop();
                AnimIdle.Stop();
                IdleEnEjecucion = false;
                hexIdleEnEjecucion = false;
            }
        }

        public void animacionAtaqueFlojo()
        {
            AnimAtDebil.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/thousandArrows.mp3"));
            mpSonidos.PlaybackSession.PlaybackRate = 2.6;
            mpSonidos.Play();
        }

        public void animacionAtaqueFuerte()
        {
            AnimAtFuerte.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/coreEnforcer.mp3"));
            mpSonidos.PlaybackSession.PlaybackRate = 2.5;
            mpSonidos.Play();
            EventHandler<object> handler = null;
            handler = (s, e) =>
            {
                if (IdleEnEjecucion)
                {
                    AnimIdle.Stop();
                    AnimIdle.Begin();
                }
                AnimAtFuerte.Completed -= handler;
            };
            AnimAtFuerte.Completed += handler;
        }

        public void animacionDefensa()
        {
            CEscudo.Visibility = Visibility.Visible;
            AnimEscudo.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/escudo.mp3"));
            mpSonidos.Play();
        }

        public async void animacionDescasar()
        {
            AnimCuracion.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/restaurar.mp3"));
            mpSonidos.Play();
            await Task.Delay(TimeSpan.FromSeconds(2));
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///AssetsZygardeFRB/cura.mp3"));
            mpSonidos.Play();
        }

        public void animacionCansado()
        {
            AnimCansado.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/zygarde.wav"));
            mpSonidos.PlaybackSession.PlaybackRate = 0.7;
            mpSonidos.Play();
        }

        public void animacionNoCansado()
        {
            AnimCansado.Stop();
        }

        public void animacionHerido()
        {
            AnimHerido.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/herido.mp3"));
            mpSonidos.Play();
        }

        public void animacionNoHerido()
        {
            AnimHerido.Stop();
            if (hexIdleEnEjecucion)
            {
                AnimHexIdle.Stop();
                AnimHexIdle.Begin();
            }
        }

        public async void animacionDerrota()
        {
            AnimDerrotado.Begin();
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/zygardeComplete.wav"));
            mpSonidos.PlaybackSession.PlaybackRate = 1.5;
            mpSonidos.Play();
            await Task.Delay(TimeSpan.FromSeconds(1.5));
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/explosion.mp3"));
            mpSonidos.Play();
            await Task.Delay(TimeSpan.FromSeconds(2.5));
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsZygardeFRB/muelto.mp3"));
            mpSonidos.Play();
        }

        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> {"Eléctrico"};

        public List<string> FortalezasDobles => new List<string> { };

        public List<string> FortalezasNormales => new List<string> { "Fuego", "Roca", "Veneno" };

        public List<string> Debilidades => new List<string> {"Dragón", "Hada" };

        public List<string> Superdebilidades => new List<string> {"Hielo"};

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Mil Flechas",
            Tipo = "Veneno",
            Danio = 50,
            Energia = 40
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Láser Mortífero",
            Tipo = "Psíquico",
            Danio = 100,
            Energia = 100
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Hexamuro",
            Tipo = "Tierra",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Regeneración Z",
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
