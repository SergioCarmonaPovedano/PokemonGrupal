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
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;


namespace ControlDeUsuarioPokemon
{
    public sealed partial class MimikyuCBM : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 90;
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
        DispatcherTimer dtTimeEergia;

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

        public string Nombre
        {
            get => "Mimikyu";
            set { } 
        }

        public string Categoría
        {
            get => "Disfraz";
            set { }
        }

        public string Tipo
        {
            get => "Fantasma / Hada";
            set { }
        }

        public double Altura
        {
            get => 0.2;
            set { }
        }

        public double Peso
        {
            get => 0.7;
            set { }
        }

        public string Evolucion
        {
            get => "No evoluciona";
            set { }
        }

        public string Descripcion
        {
            get => "Mimikyu se disfraza de Pikachu para hacerse querer. Si alguien ve su verdadero cuerpo, podría sufrir una terrible maldición.";
            set { }
        }

        public MimikyuCBM()
        {
            this.InitializeComponent();
            this.IsTabStop = true;
            Movimientos = new List<Movimiento>
{
                AtaqueDebil,
                AtaqueFuerte,
                MovDefensivo,
                MovDescanso
};

            Vida = VidaMaxima;
            pbVida.Maximum = vidaMaxima;
            Energia = 100;

        }

        private void ControlTeclas(object sender, KeyRoutedEventArgs e)
        {
            switch (e.Key)
            {
                case Windows.System.VirtualKey.Number1:
                    Storyboard sb = (Storyboard)this.Resources["StMovimiento"];
                    sb.Begin();
                    break;
                case Windows.System.VirtualKey.Number2:
                    Storyboard sb1 = (Storyboard)this.Resources["StGarra"];
                    sb1.Begin();
                    MediaPlayer mpSonidosGarra = new MediaPlayer();
                    mpSonidosGarra.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/garra.mp3"));
                    mpSonidosGarra.Play();
                    break;
                case Windows.System.VirtualKey.Number3:
                    Storyboard sb2 = (Storyboard)this.Resources["StBola"];
                    sb2.Begin();
                    MediaPlayer mpSonidosBola = new MediaPlayer();
                    mpSonidosBola.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/bola.mp3"));
                    mpSonidosBola.Play();
                    break;
                case Windows.System.VirtualKey.Number4:
                    Storyboard sb3 = (Storyboard)this.Resources["StDefensa"];
                    sb3.Begin();
                    MediaPlayer mpSonidosDefensa = new MediaPlayer();
                    mpSonidosDefensa.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/escudo.mp3"));
                    mpSonidosDefensa.Play();
                    break;
                case Windows.System.VirtualKey.Number5:
                    Storyboard sb4 = (Storyboard)this.Resources["StRecuperacion"];
                    sb4.Begin();
                    MediaPlayer mpSonidosRecuperacion = new MediaPlayer();
                    mpSonidosRecuperacion.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/recuperacion.mp3"));
                    mpSonidosRecuperacion.Play();
                    break;
                case Windows.System.VirtualKey.Number6:
                    Storyboard sb5 = (Storyboard)this.Resources["StHerido"];
                    sb5.Begin();
                    break;
                case Windows.System.VirtualKey.Number7:
                    Storyboard sb6 = (Storyboard)this.Resources["StCansado"];
                    sb6.Begin();
                    break;
                case Windows.System.VirtualKey.Number8:
                    Storyboard sb7 = (Storyboard)this.Resources["StDerrotado"];
                    sb7.Begin();
                    break;
            }
        }

        private void usarPocimaVida(object sender, PointerRoutedEventArgs e)
        {
            dtTimeVida = new DispatcherTimer();
            dtTimeVida.Interval = TimeSpan.FromMilliseconds(100);
            dtTimeVida.Tick += incrementarVida;
            dtTimeVida.Start();
            this.ImagenPocionRoja.Visibility = Visibility.Collapsed;
        }

        private void incrementarVida(object sender, object e)
        {
            if (pbVida.Value < 100)
            {
                pbVida.Value++;
            }
            else
            {
                this.dtTimeVida.Stop();
            }
        }

        private void usarPocionEnergia(object sender, PointerRoutedEventArgs e)
        {
            dtTimeEergia = new DispatcherTimer();
            dtTimeEergia.Interval = TimeSpan.FromMilliseconds(100);
            dtTimeEergia.Tick += incrementarEnergia;
            dtTimeEergia.Start();
            this.ImagenPocionAmarilla.Visibility = Visibility.Collapsed;
        }

        private void incrementarEnergia(object sender, object e)
        {
            if (BarraEnergia.Value < 100)
            {
                BarraEnergia.Value++;
            }
            else
            {
                this.dtTimeEergia.Stop();
            }
        }

        public void verFondo(bool ver)
        {
            if (ver)
            {
                FondoPantalla.Opacity = 100;
            }
            else
            {
                FondoPantalla.Opacity = 0;
            }
        }

        public void verFilaVida(bool ver)
        {
            if (ver)
            {
                pbVida.Opacity = 100;
                ImagenCorazon.Opacity = 100;
            }
            else
            {
                pbVida.Opacity = 0;
                ImagenCorazon.Opacity = 0;
            }
        }

        public void verFilaEnergia(bool ver)
        {
            if (ver)
            {
                BarraEnergia.Opacity = 100;
                ImagenEnergia.Opacity = 100;
            }
            else
            {
                BarraEnergia.Opacity = 0;
                ImagenEnergia.Opacity = 0;
            }
        }

        public void verPocionVida(bool ver)
        {
            if (ver)
            {
                ImagenPocionRoja.Opacity = 100;
            }
            else
            {
                ImagenPocionRoja.Opacity = 0;
            }
        }

        public void verPocionEnergia(bool ver)
        {
            if (ver)
            {
                ImagenPocionAmarilla.Opacity = 100;
            }
            else
            {
                ImagenPocionAmarilla.Opacity = 0;
            }
        }

        public void verNombre(bool ver)
        {
            if (ver)
            {
                NombrePokemon.Opacity = 100;
            }
            else
            {
                NombrePokemon.Opacity = 0;
            }
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                SombraCabeza.Opacity = 100;
                SombraCola.Opacity = 100;
                SombraCuerpo.Opacity = 100;
                SombraOrejaDrc.Opacity = 100;
                SombraOrejaIzq.Opacity = 100;
            }
            else
            {
                SombraCabeza.Opacity = 0;
                SombraCola.Opacity = 0;
                SombraCuerpo.Opacity = 0;
                SombraOrejaDrc.Opacity = 0;
                SombraOrejaIzq.Opacity = 0;
            }
        }

        public void activarAniIdle(bool activar)
        {
            StMovimiento.Begin();
        }

        public void animacionAtaqueFlojo()
        {
            StGarra.Begin();
            MediaPlayer mpSonidosGarra = new MediaPlayer();
            mpSonidosGarra.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/garra.mp3"));
            mpSonidosGarra.Play();
        }

        public void animacionAtaqueFuerte()
        {
            StBola.Begin();
            MediaPlayer mpSonidosBola = new MediaPlayer();
            mpSonidosBola.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/bola.mp3"));
            mpSonidosBola.Play();
        }

        public void animacionDefensa()
        {
            StDefensa.Begin();
            MediaPlayer mpSonidosDefensa = new MediaPlayer();
            mpSonidosDefensa.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/escudo.mp3"));
            mpSonidosDefensa.Play();
        }

        public void animacionDescasar()
        {
            StRecuperacion.Begin();
            MediaPlayer mpSonidosRecuperacion = new MediaPlayer();
            mpSonidosRecuperacion.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsMimikyuCBM/recuperacion.mp3"));
            mpSonidosRecuperacion.Play();
        }

        public void animacionCansado()
        {
            StCansado.Begin();
        }

        public void animacionNoCansado()
        {
            StCansado.Stop();
        }

        public void animacionHerido()
        {
            StHerido.Begin();
        }

        public void animacionNoHerido()
        {
            StHerido.Stop();
        }

        public void animacionDerrota()
        {
            StDerrotado.Begin();
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> { "Dragón","Lucha","Normal" };

        public List<string> FortalezasDobles => new List<string> { "Bicho" };

        public List<string> FortalezasNormales => new List<string> { };

        public List<string> Debilidades => new List<string> { "Acero", "Fantasma" };

        public List<string> Superdebilidades => new List<string> { };

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Garra Umbría",
            Tipo = "Siniestro",
            Danio = 40,
            Energia = 30
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Semilla Psíquica",
            Tipo = "Fantasma",
            Danio = 60,
            Energia = 50
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Sombra protectora",
            Tipo = "Siniestro",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Descanso ancestral",
            Tipo = "Fantasma",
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
