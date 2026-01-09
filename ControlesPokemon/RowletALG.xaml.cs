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
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;

namespace ProyectoUWP_RowletALG
{
    public sealed partial class RowletALG : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 60;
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
        Storyboard stbAnildle, sbPlacaje, sbAtaqueFuertePrincipio, sbAtaqueFuerteFinal, sbAtaqueFuerteFinalP, stbCansado, stbDefensa, stbDescanso, stbHerido, stbDerrota;
        MediaPlayer mSonidoAnildle, mSonidoPlacajeEnfado, mSonidoPlacaje, mSonidoPrincipioAtaqueFuerte, mSonidoFinalAtaqueFuerte, mSonidoCansado, mSonidoDefensa, mSonidoDescanso, mSonidoHerido, mSonidoDerrota = new MediaPlayer();

        private double energia = 100;
        public double Energia
        {
            get => energia;
            set
            {
                energia = Math.Min(value, 100);
                pbEnergy.Value = energia;
            }
        }

        private double vida;
        public double Vida
        {
            get => vida;
            set
            {
                vida = Math.Min(value, vidaMaxima);
                pbVida.Value = vida;
            }
        }

        private string nombre = "Rowlet";
        public string Nombre
        {
            get => nombre;
            set
            {
                nombre = value;
                NombrePokemon.Text = value;
            }
        }

        private string categoria = "Plumita";
        public string Categoría
        {
            get => categoria;
            set => categoria = value;
        }

        private string tipo = "Planta/Volador";
        public string Tipo
        {
            get => tipo;
            set => tipo = value;
        }

        private double altura = 0.3;
        public double Altura
        {
            get => altura;
            set => altura = value;
        }

        private double peso = 1.5;
        public double Peso
        {
            get => peso;
            set => peso = value;
        }

        private string evolucion = "Dartrix";
        public string Evolucion
        {
            get => evolucion;
            set => evolucion = value;
        }
        public string Descripcion
        {
            get
            {
                return "Rowlet es un Pokémon de tipo Planta/Volador originario de la" +
                    " región de Alola. Se asemeja a un búho pequeño con plumaje en tonos verdes" +
                    " y marrones, y posee grandes ojos expresivos. Conocido por su naturaleza" +
                    " curiosa y amigable, Rowlet destaca por su capacidad para girar la cabeza" +
                    " y volar silenciosamente, lo que le permite ser un compañero ágil y astuto" +
                    " para cualquier entrenador.";
            }
            set { } 
        }
        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Placaje",
            Tipo = "Normal",
            Danio = 20,
            Energia = 20
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Tempestad de Semillas",
            Tipo = "Planta",
            Danio = 50,
            Energia = 50
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Hoja Escudo",
            Tipo = "Planta",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Descanso Profundo",
            Tipo = "Normal",
            Danio = 30,
            Energia = -50
        };

        public IList<Movimiento> Movimientos { get; private set; }

        public int turnosCubierto { get; set; } = 0;

        private bool verEnergia = true;
        public bool VerEnergia
        {
            get { return verEnergia; }
            set
            {
                this.verEnergia = value;
                if (!verEnergia)
                    this.GridGeneral.RowDefinitions[1].Height = new GridLength(0);
                else this.GridGeneral.RowDefinitions[1].Height = new GridLength(50,
                GridUnitType.Pixel);
            }
        }

        public RowletALG()
        {
            this.InitializeComponent();
            this.Focus(FocusState.Programmatic);

            mSonidoAnildle = new MediaPlayer();
            mSonidoPlacajeEnfado = new MediaPlayer();
            mSonidoPlacaje = new MediaPlayer();
            mSonidoPrincipioAtaqueFuerte = new MediaPlayer();
            mSonidoFinalAtaqueFuerte = new MediaPlayer();
            mSonidoCansado = new MediaPlayer();
            mSonidoDefensa = new MediaPlayer();
            mSonidoDescanso = new MediaPlayer();
            mSonidoHerido = new MediaPlayer();

            Movimientos = new List<Movimiento>
            {
                AtaqueDebil,
                AtaqueFuerte,
                MovDefensivo,
                MovDescanso
            };
            pbVida.Maximum = VidaMaxima; // Inicializar la barra de vida con el máximo
            Vida = VidaMaxima;  
            Energia = 100;      
        }


        private void PocionRoja_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += increaseHealth;
            dtTime.Start();
            this.imRPotion.Visibility = Visibility.Collapsed;
        }

        private void increaseHealth(object sender, object e)
        {
            // La propiedad .Value es un doble
            this.pbVida.Value += 0.8;
            if (pbVida.Value >= 100)
            {
                this.dtTime.Stop();
            }
        }

        private void PocionAmarilla_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += increaseEnergy;
            dtTime.Start();
            this.imYPotion.Visibility = Visibility.Collapsed;
        }

        private void increaseEnergy(object sender, object e)
        {
            // La propiedad .Value es un doble
            this.pbEnergy.Value += 0.95;
            if (pbEnergy.Value >= 100)
            {
                this.dtTime.Stop();
            }
        }

        private void PrepararAnimaciones()
        {
            // Detener animaciones si están inicializadas
            stbAnildle?.Stop();
            sbPlacaje?.Stop();
            sbAtaqueFuertePrincipio?.Stop();
            sbAtaqueFuerteFinal?.Stop();
            sbAtaqueFuerteFinalP?.Stop();
            stbCansado?.Stop();
            stbDefensa?.Stop();
            stbDescanso?.Stop();
            stbHerido?.Stop();
            stbDerrota?.Stop();

            // Detener sonidos si están inicializados
            mSonidoAnildle?.Pause();
            mSonidoPlacajeEnfado?.Pause();
            mSonidoPlacaje?.Pause();
            mSonidoPrincipioAtaqueFuerte?.Pause();
            mSonidoFinalAtaqueFuerte?.Pause();
            mSonidoCansado?.Pause();
            mSonidoDefensa?.Pause();
            mSonidoDescanso?.Pause();
            mSonidoHerido?.Pause();
            mSonidoDerrota?.Pause();

            // Ocultar Imagenes
            PlacajeRoto.Visibility = Visibility.Collapsed;
            HojasAlaIzq.Visibility = Visibility.Collapsed;
            HojasAlaDer.Visibility = Visibility.Collapsed;
            FuegoAlaIzq.Visibility = Visibility.Collapsed;
            FuegoAlaDer.Visibility = Visibility.Collapsed;
            SemillasAlaIzquierda.Visibility = Visibility.Collapsed;
            SemillasAlaDerecha.Visibility = Visibility.Collapsed;
            PlantaIzq.Visibility = Visibility.Collapsed;
            PlantaDer.Visibility = Visibility.Collapsed;
            Escudo.Visibility = Visibility.Collapsed;
            Revitalizar.Visibility = Visibility.Collapsed;
            BurbujaAnimeDescanso.Visibility = Visibility.Collapsed;
            Suenio.Visibility = Visibility.Collapsed;
            Tirita.Visibility = Visibility.Collapsed;
            Rasgunio1.Visibility = Visibility.Collapsed;
            Rasgunio2.Visibility = Visibility.Collapsed;
            Rasgunio3.Visibility = Visibility.Collapsed;
            OjoIzqDerrota.Visibility = Visibility.Collapsed;
            OjoDerDerrota.Visibility = Visibility.Collapsed;
            Derrota.Visibility = Visibility.Collapsed;
            canvasEntero.Visibility = Visibility.Visible;
            canvasEntero.Opacity = 1;
            Escudo.Opacity = 1;
            Revitalizar.Opacity = 1;

            // Volver Colores a la normalidad.
            Cuerpo.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xBC, 0x99, 0x71));
            AfueraOjos.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xEB, 0xE5, 0xE5));
            AlaIizqIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xBC, 0x99, 0x71));
            AlaIzqDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x19, 0x8C, 0x6D));
            AlaDerDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xBC, 0x99, 0x71));
            AlaDerIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x19, 0x8C, 0x6D));
            OjoIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x00, 0x00, 0x00));
            PupilaIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xFF, 0xFF, 0xFF));
            PupilaIzq.Stroke = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xFF, 0xFF, 0xFF));
            OjoDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x00, 0x00, 0x00));
            PupilaDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xFF, 0xFF, 0xFF));
            PupilaDer.Stroke = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xFF, 0xFF, 0xFF));
            Pajarita.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x19, 0x8c, 0x6D));
            Plumaje.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xEB, 0xE7, 0xE7));
            Cola.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x10, 0x5D, 0x4B));
            PataIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xAF, 0x61, 0x36));
            PataDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xAF, 0x61, 0x36));
            Pico.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xF0, 0xE8, 0xE8));
            PicoInf.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xE7, 0x6A, 0x35));
            Lengua.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0xB6, 0x67, 0x63));
            PartIntIzq.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x68, 0x32, 0x45));
            PartIntDer.Fill = new SolidColorBrush(ColorHelper.FromArgb(0xFF, 0x68, 0x32, 0x45));

            // Mostrar Figuras
            PicoInf.Visibility = Visibility.Visible;
            Lengua.Visibility = Visibility.Visible;
            PartIntIzq.Visibility = Visibility.Visible;
            PartIntDer.Visibility = Visibility.Visible;
        }

        private void ReproducirSonidoPorTiempo(MediaPlayer player, TimeSpan duracion)
        {
            player.Play();
            var timer = new DispatcherTimer { Interval = duracion };
            timer.Tick += (sender, args) =>
            {
                timer.Stop();
                player.Pause();
                player.PlaybackSession.Position = TimeSpan.Zero;
            };
            timer.Start();
        }


        public void verFondo(bool verfondo)
        {
            if (!verfondo)
            {
                // Para detener el video y quitar la fuente
                backgroundMedia.Stop();
                backgroundMedia.Source = null;
            }
            else
            {
                // Asigna nuevamente la fuente del video
                backgroundMedia.Source = new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/FondoFloral.mp4");
                backgroundMedia.Play();
            }
        }

        public void verFilaVida(bool ver)
        {
            pbVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            CorazonVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaEnergia(bool ver)
        {
            pbEnergy.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            RayoEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionVida(bool ver)
        {
            imRPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionEnergia(bool ver)
        {
            imYPotion.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verNombre(bool ver)
        {
            NombrePokemon.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                Escudo.Visibility = Visibility.Visible;
                Escudo.Opacity = 0.8;
            }
            else
            {
                Escudo.Visibility = Visibility.Collapsed;
                // Opcional: restablecer opacidad si fuera necesario
                Escudo.Opacity = 1.0;
            }
        }


        public void activarAniIdle(bool activar)
        {
            PrepararAnimaciones();
            if (activar)
            {
                if (mSonidoAnildle == null)
                {
                    mSonidoAnildle = new MediaPlayer();
                }

                // Crear un MediaPlaybackList
                var playbackList = new MediaPlaybackList();
                // Crear el MediaPlaybackItem con la fuente del sonido
                var playbackItem = new MediaPlaybackItem(
                    MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsAniIdle/SonidoRowlet.mp3"))
                );
                playbackList.Items.Add(playbackItem);
                // Habilitar repetición infinita
                playbackList.AutoRepeatEnabled = true;

                // Asignar el MediaPlaybackList como fuente del MediaPlayer
                mSonidoAnildle.Source = playbackList;

                // Reproducir la animación y el sonido
                stbAnildle = (Storyboard)this.Resources["sbAnildle"];
                stbAnildle.Begin();
                mSonidoAnildle.Play();
            }
            else
            {
                stbAnildle.Stop();
            }
        }

        public void animacionAtaqueFlojo()
        {
            PrepararAnimaciones();

            if (mSonidoPlacajeEnfado == null)
                mSonidoPlacajeEnfado = new MediaPlayer(); // Inicialización segura

            sbPlacaje = (Storyboard)this.Resources["sbAnimacionPlacaje"];
            sbPlacaje.Begin();
            mSonidoPlacajeEnfado.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsAtaqueFlojo/SonidoPlacajeEnfado.mp3"));
            // Reproducir solo por 1.4 segundos
            ReproducirSonidoPorTiempo(mSonidoPlacajeEnfado, TimeSpan.FromSeconds(1.4));
            // Mostrar la imagen después de que el sonido se detiene
            mSonidoPlacaje.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsAtaqueFlojo/SonidoPlacaje.mp3"));
            mSonidoPlacaje.Play();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) };
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                PlacajeRoto.Visibility = Visibility.Visible;
            };
            timer.Start();
        }

        public void animacionAtaqueFuerte()
        {
            PrepararAnimaciones();

            if (mSonidoPrincipioAtaqueFuerte == null || mSonidoFinalAtaqueFuerte == null)
                mSonidoPrincipioAtaqueFuerte = new MediaPlayer(); // Inicialización segura
            mSonidoFinalAtaqueFuerte = new MediaPlayer(); // Inicialización segura

            HojasAlaIzq.Visibility = Visibility.Visible;
            HojasAlaDer.Visibility = Visibility.Visible;
            FuegoAlaIzq.Visibility = Visibility.Visible;
            FuegoAlaDer.Visibility = Visibility.Visible;

            sbAtaqueFuertePrincipio = (Storyboard)this.Resources["sbAtaqueFuerteAlas"];
            sbAtaqueFuertePrincipio.Begin();
            mSonidoPrincipioAtaqueFuerte.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsAtaqueFuerte/SonidoPrincipioAtaqueFuerte.mp3"));
            mSonidoPrincipioAtaqueFuerte.Play();

            // Primer temporizador para esperar 500ms
            var timer1 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            timer1.Tick += (s, args) =>
            {
                timer1.Stop();
                HojasAlaIzq.Visibility = Visibility.Collapsed;
                HojasAlaDer.Visibility = Visibility.Collapsed;
                FuegoAlaIzq.Visibility = Visibility.Collapsed;
                FuegoAlaDer.Visibility = Visibility.Collapsed;

                SemillasAlaIzquierda.Visibility = Visibility.Visible;
                SemillasAlaDerecha.Visibility = Visibility.Visible;
                sbAtaqueFuerteFinal = (Storyboard)this.Resources["sbAtaqueFuerteF"];
                sbAtaqueFuerteFinal.Begin();

                // Segundo temporizador para esperar 4000ms
                var timer2 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(4000) };
                timer2.Tick += (s2, args2) =>
                {
                    timer2.Stop();
                    PlantaIzq.Visibility = Visibility.Visible;
                    PlantaDer.Visibility = Visibility.Visible;
                    sbAtaqueFuerteFinalP = (Storyboard)this.Resources["sbAtaqueFSon"];
                    sbAtaqueFuerteFinalP.Begin();
                    mSonidoFinalAtaqueFuerte.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsAtaqueFuerte/SonidoFinalAtaqueFuerte.mp3"));
                    mSonidoFinalAtaqueFuerte.Play();
                };
                timer2.Start();
            };
            timer1.Start();
        }


        public void animacionDefensa()
        {
            PrepararAnimaciones();

            if (mSonidoDefensa == null)
                mSonidoDefensa = new MediaPlayer(); // Inicialización segura

            Escudo.Visibility = Visibility.Visible;
            Revitalizar.Visibility = Visibility.Visible;
            stbDefensa = (Storyboard)this.Resources["sbDefensa"];
            stbDefensa.Begin();
            mSonidoDefensa.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsDefensa/SonidoEscudo.mp3"));
            // Reproducir solo por 5 segundos
            ReproducirSonidoPorTiempo(mSonidoDefensa, TimeSpan.FromSeconds(2));
            this.pbVida.Value += 10;
            Revitalizar.Opacity = 0.5;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2000) };
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                Escudo.Opacity = 0.8;
                Revitalizar.Opacity = 0;
            };
            timer.Start();

        }

        public void animacionDescasar()
        {
            PrepararAnimaciones();

            if (mSonidoDescanso == null)
            {
                mSonidoDescanso = new MediaPlayer();
            }

            // Crear un MediaPlaybackList
            var playbackListD = new MediaPlaybackList();
            // Crear el MediaPlaybackItem con la fuente del sonido
            var playbackItemD = new MediaPlaybackItem(
                MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsDescansar/SonidoDescansar.mp3"))
            );
            playbackListD.Items.Add(playbackItemD);
            // Habilitar repetición infinita
            playbackListD.AutoRepeatEnabled = true;

            // Asignar el MediaPlaybackList como fuente del MediaPlayer
            mSonidoDescanso.Source = playbackListD;
            BurbujaAnimeDescanso.Visibility = Visibility.Visible;
            Suenio.Visibility = Visibility.Visible;
            PicoInf.Visibility = Visibility.Collapsed;
            Lengua.Visibility = Visibility.Collapsed;
            PartIntIzq.Visibility = Visibility.Collapsed;
            PartIntDer.Visibility = Visibility.Collapsed;
            // Reproducir la animación y el sonido
            stbDescanso = (Storyboard)this.Resources["sbDescanso"];
            stbDescanso.Begin();
            mSonidoDescanso.Play();
            this.pbEnergy.Value += 10;
        }
        public bool ForzarAnimacionCansado { get; set; } = false;

        public void animacionCansado()
        {
            PrepararAnimaciones();

            if (this.pbEnergy.Value <= 20 || this.ForzarAnimacionCansado)
            {
                if (mSonidoCansado == null)
                    mSonidoCansado = new MediaPlayer(); // Inicialización segura

                stbCansado = (Storyboard)this.Resources["sbCansado"];
                stbCansado.Begin();
                mSonidoCansado.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsCansado/SonidoCansado.mp3"));
                // Reproducir solo por 5 segundos
                ReproducirSonidoPorTiempo(mSonidoCansado, TimeSpan.FromSeconds(5));
                return;
            }
        }

        public void animacionNoCansado()
        {
            activarAniIdle(true);
        }
        public bool ForzarAnimacionHerido { get; set; } = false;

        public void animacionHerido()
        {
            PrepararAnimaciones();

            if (this.pbVida.Value <= 30 || this.ForzarAnimacionHerido)
            {
                if (mSonidoHerido == null)
                {
                    mSonidoHerido = new MediaPlayer();
                }

                // Crear un MediaPlaybackList
                var playbackListH = new MediaPlaybackList();
                // Crear el MediaPlaybackItem con la fuente del sonido
                var playbackItemH = new MediaPlaybackItem(
                    MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsHerido/SonidoHeridoDesarrollo.mp3"))
                );
                playbackListH.Items.Add(playbackItemH);
                // Habilitar repetición infinita
                playbackListH.AutoRepeatEnabled = true;

                // Asignar el MediaPlaybackList como fuente del MediaPlayer
                mSonidoHerido.Source = playbackListH;
                Tirita.Visibility = Visibility.Visible;
                Rasgunio1.Visibility = Visibility.Visible;
                Rasgunio2.Visibility = Visibility.Visible;
                Rasgunio3.Visibility = Visibility.Visible;

                PicoInf.Visibility = Visibility.Collapsed;
                Lengua.Visibility = Visibility.Collapsed;
                PartIntIzq.Visibility = Visibility.Collapsed;
                PartIntDer.Visibility = Visibility.Collapsed;
                // Reproducir la animación y el sonido
                stbHerido = (Storyboard)this.Resources["sbHerido"];
                stbHerido.Begin();
                mSonidoHerido.Play();
                return;
            }
        }

        public void animacionNoHerido()
        {
            activarAniIdle(true);
        }

        public void animacionDerrota()
        {
            PrepararAnimaciones();

            if (mSonidoDerrota == null)
                mSonidoDerrota = new MediaPlayer(); // Inicialización segura

            OjoIzqDerrota.Visibility = Visibility.Visible;
            OjoDerDerrota.Visibility = Visibility.Visible;
            stbDerrota = (Storyboard)this.Resources["sbDerrota"];
            stbDerrota.Begin();
            mSonidoDerrota.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsRowletALG/AssetsDerrota/SonidoDerrota.mp3"));
            // Reproducir el sonido durante el tiempo especificado
            ReproducirSonidoPorTiempo(mSonidoDerrota, TimeSpan.FromSeconds(4));

            // Primer temporizador para esperar 1000ms
            var timer1 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1000) };
            timer1.Tick += (sender1, args1) =>
            {
                timer1.Stop();
                Derrota.Visibility = Visibility.Visible;
                canvasEntero.Opacity = 0.8;

                // Segundo temporizador para esperar otros 1000ms
                var timer2 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1000) };
                timer2.Tick += (sender2, args2) =>
                {
                    timer2.Stop();
                    canvasEntero.Opacity = 0.5;

                    // Tercer temporizador para esperar otros 1000ms
                    var timer3 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1000) };
                    timer3.Tick += (sender3, args3) =>
                    {
                        timer3.Stop();
                        canvasEntero.Opacity = 0.2;
                        canvasEntero.Visibility = Visibility.Collapsed;
                    };
                    timer3.Start();
                };
                timer2.Start();
            };
            timer1.Start();
        }
        public bool isFacingRight
        {
            get => true;
            set { }
        }

        public List<string> Inmunidades => new List<string> {"Tierra"};

        public List<string> FortalezasDobles => new List<string> {"Planta"};

        public List<string> FortalezasNormales => new List<string> {"Agua", "Lucha"};

        public List<string> Debilidades => new List<string> { "Volador", "Fuego", "Roca", "Veneno" };

        public List<string> Superdebilidades => new List<string> { "Hielo" };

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