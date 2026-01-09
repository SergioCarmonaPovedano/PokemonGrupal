using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.Media.Core;
using Windows.Media.Playback;
using System.Collections.Generic;
using System.Linq;
using IPOkemonGrupal;

namespace Practica1IPO2
{
    public sealed partial class PigniteJHL : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 100;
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
        DispatcherTimer dtTimeEnergia;

        public PigniteJHL()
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

            Nombre = "Pignite";
            Categoría = "Cerdo Fuego";
            Tipo = "Fuego / Lucha";
            Altura = 1.0;
            Peso = 55.5;
            Evolucion = "Emboar";
            Descripcion = "Pignite mantiene encendida su llama interior. Cuando corre, lanza llamaradas por su nariz y ataca con embestidas ardientes.";
        }

        public double Vida
        {
            get => pbVida.Value;
            set => pbVida.Value = value;
        }

        public double Energia
        {
            get => pbEnergia.Value;
            set => pbEnergia.Value = value;
        }

        public string Nombre
        {
            get => nombrePokemon.Text;
            set => nombrePokemon.Text = value;
        }

        public string Categoría { get; set; }
        public string Tipo { get; set; }
        public double Altura { get; set; }
        public double Peso { get; set; }
        public string Evolucion { get; set; }
        public string Descripcion { get; set; }

        public void verFondo(bool v)
        {
            background.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaVida(bool v)
        {
            pbVida.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
            corazon.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
            imRPotion.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaEnergia(bool v)
        {
            pbEnergia.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
            energia.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
            pocionEnergia.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionVida(bool v)
        {
            imRPotion.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verPocionEnergia(bool v)
        {
            pocionEnergia.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verNombre(bool v)
        {
            nombrePokemon.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verEscudo(bool v)
        {
            escudo.Opacity = v ? 0.7 : 0.0;
            escudo.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
        }

        public void activarAniIdle(bool activar)
        {
            if (activar)
                AnimacionIdle.Begin();
            else
                AnimacionIdle.Stop();
        }

        public void animacionAtaqueFlojo()
        {
            var player = new MediaPlayer();
            player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsPigniteJHL/ataqueDebil.mp3"));
            player.Play();

            Ataque_Debil.Begin();

            Ataque_Debil.Completed += async (s, e) =>
            {
                MovimientoHaciaAbajo.Begin();
                MovimientoHaciaAbajo.Completed += async (s2, e2) =>
                {
                    await Task.Delay(1000);
                    RegresoAtaqueDebil.Begin();
                };
            };
        }

        public void animacionAtaqueFuerte()
        {
            var player = new MediaPlayer();
            player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsPigniteJHL/ataqueFuerte.mp3"));
            player.Play();

            Ataque_Fuerte.Begin();

            Ataque_Fuerte.Completed += async (s, e) =>
            {
                await Task.Delay(1500);
                RegresarAtaqueFuerte.Begin();
            };
        }

        public void animacionDefensa()
        {
            var player = new MediaPlayer();
            player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsPigniteJHL/escudo.mp3"));
            player.Play();

            MostrarEscudo.Begin();

            MostrarEscudo.Completed += async (s, e) =>
            {
                await Task.Delay(2500);
                OcultarEscudo.Begin();
            };
        }

        public void animacionDescasar()
        {
            var player = new MediaPlayer();
            player.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsPigniteJHL/descanso.mp3"));
            player.Play();

            AnimacionDescanso.Begin();

            AnimacionDescanso.Completed += (s, e) =>
            {
                DesaparicionParticulas.Begin();
            };
        }

        public void animacionHerido()
        {
            verTirita(true);
        }

        public void animacionNoHerido()
        {
            verTirita(false);
        }

        public void animacionCansado()
        {
            verCansado(true);
        }

        public void animacionNoCansado()
        {
            verCansado(false);
        }

        public void animacionDerrota()
        {
            // Si tienes una animación de derrota y sonido, añade aquí
        }

        // Métodos auxiliares

        private void verTirita(bool v)
        {
            tirita.Visibility = v ? Visibility.Visible : Visibility.Collapsed;
            boca.Visibility = v ? Visibility.Collapsed : Visibility.Visible;
            bocaTriste.Visibility = v ? Visibility.Visible : Visibility.Collapsed;

            double desplazamiento = v ? 5 : 0;
            double desplazarDienteDch = v ? 11 : 0;

            var transformIzq = dienteizq.RenderTransform as CompositeTransform;
            transformIzq.TranslateY = desplazamiento;

            var transformDch = dientedch.RenderTransform as CompositeTransform;
            transformDch.TranslateY = desplazarDienteDch;
        }

        private void verCansado(bool v)
        {
            cansado.Visibility = v ? Visibility.Visible : Visibility.Collapsed;

            var transform = canvasCola.RenderTransform as CompositeTransform;
            transform.TranslateY = v ? 10 : 0;
        }

        private void usePotionRed(object sender, PointerRoutedEventArgs e)
        {
            dtTime = new DispatcherTimer();
            dtTime.Interval = TimeSpan.FromMilliseconds(100);
            dtTime.Tick += (s, ev) =>
            {
                pbVida.Value += 0.5;
                if (pbVida.Value >= 100) dtTime.Stop();
            };
            dtTime.Start();
        }

        private void usePotionEnergia(object sender, PointerRoutedEventArgs e)
        {
            dtTimeEnergia = new DispatcherTimer();
            dtTimeEnergia.Interval = TimeSpan.FromMilliseconds(100);
            dtTimeEnergia.Tick += (s, ev) =>
            {
                pbEnergia.Value += 0.5;
                if (pbEnergia.Value >= 100) dtTimeEnergia.Stop();
            };
            dtTimeEnergia.Start();
        }
        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> { };

        public List<string> FortalezasDobles => new List<string> {"Bicho"};

        public List<string> FortalezasNormales => new List<string> { "Acero", "Fuego", "Hielo","Planta","Siniestro" };

        public List<string> Debilidades => new List<string> { "Volador", "Psíquico", "Agua", "Tierra" };

        public List<string> Superdebilidades => new List<string> { };

        public int turnosCubierto { get; set; } = 0;

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Pirueta fuego",
            Tipo = "Fuego",
            Danio = 40,
            Energia = 30
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Embestida Llameante",
            Tipo = "Fuego",
            Danio = 75,
            Energia = 60
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Cuerpo en Llamas",
            Tipo = "Fuego",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Respiración Ardiente",
            Tipo = "Fuego",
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
