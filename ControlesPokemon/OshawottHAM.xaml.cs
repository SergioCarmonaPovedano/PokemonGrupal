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
using Windows.System;

using Windows.Media.Playback;
using Windows.Media.Core;
using poke_control_hugo;
using Windows.UI.Xaml.Media.Imaging;
using System.Runtime.ConstrainedExecution;
using IPOkemonGrupal;


namespace poke_control_hugo
{
    public sealed partial class OshawottHAM : UserControl, IPOkemonGrupal.iPokemon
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
                pbVida.Maximum = vidaMaxima;
                if (Vida > vidaMaxima)
                    Vida = vidaMaxima;
                else
                    pbVida.Value = Vida; // actualiza barra para reflejar vida actual
            }
        }

        DispatcherTimer dtTime;
        DispatcherTimer dtTime_e;
        Storyboard sb_iddle;
        Storyboard sb_transicion;
        Storyboard sb_aux;
        MediaPlayer mp;



        private bool herido = false;
        private bool cansado = false;
        private bool escudado = false;
        private bool descansando = false;
        private bool derrotado = false;


        private string nombre = "Oshawott";
        private string categoría = "Nutria";
        private string tipo = "Agua";
        private double altura = 0.5;
        private double peso = 5.9;
        private string evolucion = "Dewott";
        private string descripcion = "Se trata de un Pokémon enérgico y alegre. Ataca con la vieira de su ombligo. En cuanto para un ataque, pasa al contraataque sin dilación.\n" +
            "También la utiliza para cortar bayas que estén duras.";


        public bool Herido
        {
            get { return herido; }
            set { herido = value; }
        }

        public bool Cansado
        {
            get { return cansado; }
            set { cansado = value; }
        }

        public bool Escudado
        {
            get { return escudado; }
            set { escudado = value; }
        }

        public bool Descansando
        {
            get { return descansando; }
            set { descansando = value; }
        }

        public bool Derrotado
        {
            get { return derrotado; }
            set { derrotado = value; }
        }

        public double Vida {
            get { return this.pbVida.Value; }
            set { this.pbVida.Value = value; }
        }

        public double Energia
        {
            get { return this.pbEnergy.Value; }
            set { this.pbEnergy.Value = value; }
        }

        public string Nombre { get { return this.nombre; } set { this.nombre = value; } }
        public string Categoría { get { return this.categoría; } set { this.categoría = value; } }
        public string Tipo { get { return this.tipo; } set { this.tipo = value; } }
        public double Altura { get { return this.altura; } set { this.altura = value; } }
        public double Peso { get { return this.peso; } set { this.peso = value; } }
        public string Evolucion { get { return this.evolucion; } set { this.evolucion = value; } }
        public string Descripcion { get { return this.descripcion; } set { this.descripcion = value; } }


        public void verFondo(bool ver)
        {
            if (!ver) { this.imFondo.Source = null; }
            else { this.imFondo.Source = new BitmapImage(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/playa_foto.jpg")); }
        }

        public void verFilaVida(bool ver)
        {
            if (!ver) { this.pbVida.Visibility=Visibility.Collapsed; this.imCorazon.Visibility = Visibility.Collapsed; }
            else { this.pbVida.Visibility = Visibility.Visible; this.imCorazon.Visibility = Visibility.Visible; }
        }

        public void verFilaEnergia(bool ver)
        {
            if (!ver) { this.pbEnergy.Visibility = Visibility.Collapsed; this.imEnergia.Visibility = Visibility.Collapsed; }
            else { this.pbEnergy.Visibility = Visibility.Visible; this.imEnergia.Visibility = Visibility.Visible; }
        }

        public void verPocionVida(bool ver)
        {
            if (!ver) { this.imRPotion.Source = null; }
            else { this.imRPotion.Source = new BitmapImage(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/red-potion.png")); }
        }

        public void verPocionEnergia(bool ver)
        {
            if (!ver) { this.imYPotion.Source = null; }
            else { this.imYPotion.Source = new BitmapImage(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/yellow-potion.png")); }
        }

        public void verNombre(bool ver)
        {
            if (!ver) { this.tbNombre.Visibility = Visibility.Collapsed; }
            else { this.tbNombre.Visibility = Visibility.Visible; }
        }

        public void verEscudo(bool ver)
        {
            if (ver)
            {
                escudo.Opacity = 0.3;

                escudo.RenderTransform = escudo.RenderTransform as CompositeTransform ?? new CompositeTransform();
                var t = (CompositeTransform)escudo.RenderTransform;

                t.ScaleX = 6.613;
                t.ScaleY = 13.121;
                t.TranslateX = 15.882;
                t.TranslateY = 200;
            }
            else
            {
                escudo.Opacity = 0;

                escudo.RenderTransform = escudo.RenderTransform as CompositeTransform ?? new CompositeTransform();
                var t = (CompositeTransform)escudo.RenderTransform;

                t.ScaleX = 1;
                t.ScaleY = 1;
                t.TranslateX = 0;
                t.TranslateY = 0;
            }
        }


        public void activarAniIdle(bool activar)
        {
            if (activar) { sb_iddle.Begin(); }
            else { sb_iddle.Stop(); }

        }

        public void animacionAtaqueFlojo()
        {
            mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/lanzar_boomerang.mp3"));
            mp.Position = TimeSpan.FromSeconds(1.5);
            mp.Play();

            activarAniIdle(false);
            if (!Herido)
            {
                sb_aux = (Storyboard)Resources["ataque_flojo_key"];
                sb_aux.Completed += (s, args) => activarAniIdle(true);
            }
            else
            {
                sb_aux = (Storyboard)Resources["ataque_flojo_herido_key"];
                sb_aux.Completed += (s, args) => activarAniIdle(true);
            }

            sb_aux.Begin();

        }

        public void animacionAtaqueFuerte()
        {
            mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/rayolaser.mp4"));
            mp.Play();

            activarAniIdle(false); 


            if (!Herido)
            {
                sb_aux = (Storyboard)Resources["ataque_fuerte_key"];
                sb_aux.Completed += (s, args) => activarAniIdle(true);
            }
            else
            {
                sb_aux = (Storyboard)Resources["ataque_fuerte_herido_key"];
                sb_aux.Completed += (s, args) => activarAniIdle(true);
            }


            sb_aux.Begin();
        }

        public void animacionDefensa()
        {
            activarAniIdle(false);
            if (!Herido)
            {
                if (!Escudado)
                {
                    mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/barrera.mp3"));
                    mp.Position = TimeSpan.FromSeconds(2);
                    mp.Play();
                    sb_transicion = (Storyboard)Resources["poner_escudo_key"];
                    sb_iddle = (Storyboard)Resources["escudo_iddle_key"];
                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Escudado = true;
                    sb_transicion.Begin();
                }
                else
                {
                    sb_transicion = (Storyboard)Resources["escudo_to_normal_key"];
                    if (!Cansado)
                    {
                        sb_iddle = (Storyboard)Resources["iddle_key"];
                    }
                    else
                    {
                        sb_iddle = (Storyboard)Resources["cansado_key"];
                    }

                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Escudado = false;
                    sb_transicion.Begin();
                }
            }
            else
            {
                if (!Escudado)
                {
                    mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/barrera.mp3"));
                    mp.Position = TimeSpan.FromSeconds(2);
                    mp.Play();

                    sb_transicion = (Storyboard)Resources["herido_poner_escudo_key"];
                    sb_iddle = (Storyboard)Resources["escudo_herido_key"];
                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Escudado = true;
                    sb_transicion.Begin();
                }
                else
                {
                    sb_transicion = (Storyboard)Resources["escudo_to_herido_key"];
                    if (!Cansado)
                    {
                        sb_iddle = (Storyboard)Resources["herido_key"];
                    }
                    else
                    {
                        sb_iddle = (Storyboard)Resources["herido_cansado_key"];
                    }

                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Escudado = false;
                    sb_transicion.Begin();
                }
            }
        }

        public void animacionDescasar()
        {
            activarAniIdle(false); // Detener animación de idle
            if (!Herido)
            {
                if (!Descansando)
                {
                    mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/mimimi.mp3"));
                    mp.Play();
                    sb_transicion = (Storyboard)Resources["activar_descanso_key"];
                    sb_iddle = (Storyboard)Resources["descansando_key"];
                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Descansando = true;
                    sb_transicion.Begin();
                }
                else
                {
                    sb_transicion = (Storyboard)Resources["desactivar_descanso_key"];
                    if (!Cansado)
                    {
                        sb_iddle = (Storyboard)Resources["iddle_key"];
                    }
                    else
                    {
                        sb_iddle = (Storyboard)Resources["cansado_key"];
                    }

                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Descansando = false;
                    sb_transicion.Begin();
                }
            }
            else
            {
                if (!Descansando)
                {
                    mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/mimimi.mp3"));
                    mp.Play();
                    sb_transicion = (Storyboard)Resources["activar_descanso_herido_key"];
                    sb_iddle = (Storyboard)Resources["descansando_herido_key"];
                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Descansando = true;
                    sb_transicion.Begin();
                }
                else
                {
                    sb_transicion = (Storyboard)Resources["desactivar_descanso_herido_key"];
                    if (!Cansado)
                    {
                        sb_iddle = (Storyboard)Resources["herido_key"];
                    }
                    else
                    {
                        sb_iddle = (Storyboard)Resources["herido_cansado_key"];
                    }

                    sb_transicion.Completed += (s, args) => activarAniIdle(true);
                    Descansando = false;
                    sb_transicion.Begin();
                }
            }
        }

        public void animacionCansado()
        {
            activarAniIdle(false);
            if (!Herido)
            {
                sb_iddle = (Storyboard)Resources["cansado_key"];
                Cansado = true;
                activarAniIdle(true);
            }
            else
            {
                sb_iddle = (Storyboard)Resources["herido_cansado_key"];
                Cansado = true;
                activarAniIdle(true);
            }
        }

        public void animacionNoCansado()
        {
            activarAniIdle(false);
            if (!Herido)
            {
                sb_iddle = (Storyboard)Resources["iddle_key"];
                Cansado = false;
                activarAniIdle(true);
            }
            else
            {
                sb_iddle = (Storyboard)Resources["herido_key"];
                Cansado = false;
                activarAniIdle(true);
            }
        }

        public void animacionHerido()
        {
            mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/baja_vida.mp3"));
            mp.Play();
            activarAniIdle(false);
            if (!Cansado)
            {
                sb_transicion = (Storyboard)Resources["normal_to_herido_key"];
                sb_iddle = (Storyboard)Resources["herido_key"];
                sb_transicion.Completed += (s, args) => activarAniIdle(true);
                Herido = true;
                sb_transicion.Begin();
            }
            else
            {
                sb_transicion = (Storyboard)Resources["normal_to_herido_key"];
                sb_iddle = (Storyboard)Resources["herido_cansado_key"];
                sb_transicion.Completed += (s, args) => activarAniIdle(true);
                Herido = true;
                sb_transicion.Begin();
            }
        }

        public void animacionNoHerido()
        {
            mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/curar.mp3"));
            mp.Play();
            activarAniIdle(false);
            if (!Cansado)
            {
                sb_transicion = (Storyboard)Resources["herido_to_normal_key"];
                sb_iddle = (Storyboard)Resources["iddle_key"];
                sb_transicion.Completed += (s, args) => activarAniIdle(true);
                Herido = false;
                sb_transicion.Begin();
            }
            else
            {
                sb_transicion = (Storyboard)Resources["herido_to_normal_key"];
                sb_iddle = (Storyboard)Resources["cansado_key"];
                sb_transicion.Completed += (s, args) => activarAniIdle(true);
                Herido = false;
                sb_transicion.Begin();
            }
        }

        public void animacionDerrota()
        {
            mp.Source = MediaSource.CreateFromUri(new Uri("ms-appx:///ControlesPokemon/AssetsOshawottHAM/explosion.mp3"));
            mp.Position = TimeSpan.FromSeconds(2);
            mp.Play();
            activarAniIdle(false);
            Derrotado = true;
            sb_aux = (Storyboard)Resources["derrotado_key"];

            sb_aux.Begin();
        }

        // FIN DE IPOKEMON




        // MI CONSTRUCTOR
        public OshawottHAM()
        {
            this.InitializeComponent();

            sb_iddle = (Storyboard)Resources["iddle_key"];
            mp = new MediaPlayer();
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



        private void imRPotion_PointerReleased(object sender, PointerRoutedEventArgs e)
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

        private void imYPotion_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            dtTime_e = new DispatcherTimer();
            dtTime_e.Interval = TimeSpan.FromMilliseconds(100);
            dtTime_e.Tick += increaseEnergy;
            dtTime_e.Start();
            this.imYPotion.Visibility = Visibility.Collapsed;
        }

        private void increaseEnergy(object sender, object e)
        {
            this.pbEnergy.Value += 0.5;
            if (pbEnergy.Value >= 100)
            {
                this.dtTime_e.Stop();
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

        public List<string> Debilidades => new List<string> { "Eléctrico", "Planta" };

        public List<string> Superdebilidades => new List<string> { };

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Concha filo",
            Tipo = "Agua",
            Danio = 25,
            Energia = 25
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Rayo acuático",
            Tipo = "Agua",
            Danio = 50,
            Energia = 50
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Concha protectora",
            Tipo = "Agua",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Descanso profundo",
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
