using IPOkemonGrupal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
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


namespace ControlDeUsuarioPokemon
{
    public sealed partial class GengarRSR : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 150;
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

        public double Vida
        {
            get { return this.pbVida.Value;}
            set { this.pbVida.Value = value;}
        }

        public double Energia
        {
            get { return this.ProgressBarEner.Value; }
            set { this.ProgressBarEner.Value = value; }
        }

        public string Nombre { get { return "Gengar"; } set { } }
        public string Categoría { get { return "Sombra"; } set { } }
        public string Tipo { get { return "Fantasma / Veneno"; } set { } }
        public double Altura { get { return 1.5; } set { } }
        public double Peso { get { return 40.5; } set { } }
        public string Evolucion { get { return "No tiene evolución como tal, Gengar es la segunda evolución de Gastly y la evolución de Haunter, aunque puede megaevolucionar a Mega-Gengar"; } set { } }
        public string Descripcion{ get {return "A pesar de su apariencia aterradora, Gengar es un Pokémon bromista que solo busca reírse asustando a humanos y Pokémon. Si un entrenador llega a tener uno, Gengar será fiel a él para siempre, e intentará que sea feliz. Siempre está riéndose y para él todo es un juego."; } set { } }

        public GengarRSR()
        {
            this.InitializeComponent();
            this.InitializeComponent();
            this.IsTabStop = true;
            this.Focus(FocusState.Programmatic);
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


        private void enfadarOjoI(object sender, TappedRoutedEventArgs e)
        {
            Storyboard sb = (Storyboard)this.Resources["ojoIzqNegroKey"];
            sb.Begin();
        }

        private void enfadarOjoDerecho(object sender, TappedRoutedEventArgs e)
        {
            Storyboard sb = (Storyboard)this.Resources["ojoDerNegroKey"];
            sb.Begin();
        }


        private async void enfadarGengar(object sender, TappedRoutedEventArgs e)
        {
            // ===== TEMBLOR =====
            DoubleAnimation temblor = new DoubleAnimation
            {
                From = -3,
                To = 3,
                Duration = new Duration(TimeSpan.FromMilliseconds(100)),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(6)
            };

            Storyboard sbTemblor = new Storyboard();
            sbTemblor.Children.Add(temblor);

            // Asegurar que haya un TranslateTransform aplicado
            if (!(cvGengar.RenderTransform is TranslateTransform))
                cvGengar.RenderTransform = new TranslateTransform();

            Storyboard.SetTarget(temblor, cvGengar);
            Storyboard.SetTargetProperty(temblor, "(UIElement.RenderTransform).(TranslateTransform.X)");

            sbTemblor.Begin();

            // ===== CAMBIO DE COLOR DE OJOS =====
            Storyboard sbIzq = (Storyboard)this.Resources["ojoIzqNegroKey"];
            Storyboard sbDer = (Storyboard)this.Resources["ojoDerNegroKey"];
            sbIzq.Begin();
            sbDer.Begin();


            // ===== BOCA ENFADADA =====
            Storyboard sbBoca = (Storyboard)this.Resources["bocaEnfadadaKey"];
            Storyboard sbDientesOcultar = (Storyboard)this.Resources["dientesOcultarKey"];
            sbBoca.Begin();
            sbDientesOcultar.Begin();

            await Task.Delay(1000);

            // ===== VOLVER A NORMAL =====
            Storyboard sbBocaNormal = (Storyboard)this.Resources["bocaNormalKey"];
            Storyboard sbDientesMostrar = (Storyboard)this.Resources["dientesMostrarKey"];
            sbBocaNormal.Begin();
            await Task.Delay(200); // esperamos un poco para que la boca vuelva primero
            sbDientesMostrar.Begin();
        }


        public void verFondo(bool ver)
        {
            fondoPokemon.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaVida(bool ver)
        {
            pbVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            iconoVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verFilaEnergia(bool ver)
        {
            ProgressBarEner.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
            iconoEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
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
            gengar.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void verEscudo(bool ver)
        {
            escudo.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        }

        public void activarAniIdle(bool activar)
        {
            var sbIdle = (Storyboard)this.Resources["IdleGengar"];
            sbIdle.Begin();
        }

        public void animacionAtaqueFlojo()
        {
            ResetDefensa();
            Storyboard sbAtaqueDebil = (Storyboard)this.Resources["ataqueDebilKey"];
            sndGolpe.Play(); // sonido de impacto
            sbAtaqueDebil.Begin();
        }

        public async void animacionAtaqueFuerte()
        {
            ResetDefensa();

            lengua.Visibility = Visibility.Visible; 

            AtaqueFuerteGengar.Begin();
            ((Storyboard)this.Resources["dientesOcultarKey"]).Begin();
            ((Storyboard)this.Resources["ImpactoVisualKey"]).Begin();

            ImpactoVisualElement.Visibility = Visibility.Visible;
            ImpactoVisualElement2.Visibility = Visibility.Visible;
            ImpactoVisualElement3.Visibility = Visibility.Visible;
            ImpactoVisualElement4.Visibility = Visibility.Visible;

            ImpactoVisualElement5.Visibility = Visibility.Visible;
            ImpactoVisualElement6.Visibility = Visibility.Visible;
            ImpactoVisualElement7.Visibility = Visibility.Visible;
            ImpactoVisualElement8.Visibility = Visibility.Visible;

            sndLengua.Play();

            await Task.Delay(500); // esperar a que acabe animación

            ((Storyboard)this.Resources["dientesMostrarKey"]).Begin();

            // ===== VOLVER A NORMAL =====
            ((Storyboard)this.Resources["bocaNormalKey"]).Begin();
            ((Storyboard)this.Resources["dientesMostrarKey"]).Begin();

            ImpactoVisualElement.Visibility = Visibility.Collapsed;
            ImpactoVisualElement2.Visibility = Visibility.Collapsed;
            ImpactoVisualElement3.Visibility = Visibility.Collapsed;
            ImpactoVisualElement4.Visibility = Visibility.Collapsed;

            ImpactoVisualElement5.Visibility = Visibility.Collapsed;
            ImpactoVisualElement6.Visibility = Visibility.Collapsed;
            ImpactoVisualElement7.Visibility = Visibility.Collapsed;
            ImpactoVisualElement8.Visibility = Visibility.Collapsed;

            await Task.Delay(200);
        }

        public void animacionDefensa()
        {
            escudo.Visibility = Visibility.Visible;
            DestelloDefensa.Visibility = Visibility.Visible;
            AuraEscudo.Visibility = Visibility.Visible;
            sndDefensa.Play();

            var animacionEscudo = (Storyboard)this.Resources["DefensaGengar"];
            animacionEscudo.Begin();
        }

        private void ResetDefensa()
        {
            escudo.Visibility = Visibility.Collapsed;
            DestelloDefensa.Visibility = Visibility.Collapsed;
            AuraEscudo.Visibility = Visibility.Collapsed;

            Particula1.Opacity = 0;
            Particula2.Opacity = 0;
            Particula3.Opacity = 0;

            cvGengar.Opacity = 1;
        }

        public async void animacionDescasar()
        {
            ResetDefensa();  // Restablecer defensa, si es necesario

            // Reproducir sonido de descanso
            sndDescanso.Play();

            // Iniciar la animación de descanso
            var sbDescanso = (Storyboard)this.Resources["DescansarGengar"];
            sbDescanso.Begin();

            // Activar las animaciones de ojos dormidos y boca cerrada
            var sbOjosDormidos = (Storyboard)this.Resources["ojoDormidoKey"];
            var sbBocaCerrada = (Storyboard)this.Resources["bocaCerradaKey"];
            sbOjosDormidos.Begin();
            sbBocaCerrada.Begin();

            // Mostrar "zzz" y las estrellas
            imgZzz.Visibility = Visibility.Visible;
            estrella1.Visibility = Visibility.Visible;
            estrella2.Visibility = Visibility.Visible;
            estrella3.Visibility = Visibility.Visible;
            estrella4.Visibility = Visibility.Visible;
            estrella5.Visibility = Visibility.Visible;
            estrella6.Visibility = Visibility.Visible;

            // Esperar unos segundos (para dar tiempo a la animación de descanso)
            await Task.Delay(4000);  // Aquí se espera el tiempo de la animación de descanso

            // Restaurar a su estado original
            ((Storyboard)this.Resources["RestaurarOjosNormales"]).Begin();
            ((Storyboard)this.Resources["bocaNormalKey"]).Begin();
            ((Storyboard)this.Resources["dientesMostrarKey"]).Begin();

            // Ocultar "zzz" y las estrellas
            imgZzz.Visibility = Visibility.Collapsed;
            estrella1.Visibility = Visibility.Collapsed;
            estrella2.Visibility = Visibility.Collapsed;
            estrella3.Visibility = Visibility.Collapsed;
            estrella4.Visibility = Visibility.Collapsed;
            estrella5.Visibility = Visibility.Collapsed;
            estrella6.Visibility = Visibility.Collapsed;
        }


        public void animacionCansado()
        {
            ResetDefensa();

            var sbCansado = (Storyboard)this.Resources["CansadoGengar"];
            sbCansado.Begin();

            var sbDientes = (Storyboard)this.Resources["dientesOcultarKey"];
            sbDientes.Begin();
        }

        public void animacionNoCansado()
        {

            var sbCansado = (Storyboard)this.Resources["CansadoGengar"];
            sbCansado.Stop();

            var sbBocaNormal = (Storyboard)this.Resources["bocaNormalKey"];
            sbBocaNormal.Begin();

            var sbDientes = (Storyboard)this.Resources["dientesMostrarKey"];
            sbDientes.Begin();

            Gota1.Visibility = Visibility.Collapsed;
            Gota2.Visibility = Visibility.Collapsed;
        }

        public void animacionHerido()
        {
            ResetDefensa();
            var sbHerido = (Storyboard)this.Resources["HeridoGengar"];
            sbHerido.Begin();
            // Reproducir sonido de llanto
            sndLloro.Play();
        }

        public void animacionNoHerido()
        {
            var sbHerido = (Storyboard)this.Resources["HeridoGengar"];
            sbHerido.Stop();
            sndLloro.Stop();
            corazonHerido.Visibility = Visibility.Collapsed;
            lagrimaIzq.Visibility = Visibility.Collapsed;
            lagrimaDer.Visibility = Visibility.Collapsed;
        }

        public void animacionDerrota()
        {
            // Iniciar animación derrotado
            ResetDefensa();
            var sbDerrotado = (Storyboard)this.Resources["DerrotadoGengar"];
            sbDerrotado.Begin();
        }

        public bool isFacingRight
        {
            get => false;
            set { }
        }

        public List<string> Inmunidades => new List<string> { "Lucha", "Normal" };

        public List<string> FortalezasDobles => new List<string> { "Bicho", "Veneno" };

        public List<string> FortalezasNormales => new List<string> { "Hada", "Planta" };

        public List<string> Debilidades => new List<string> { "Fantasma", "Psíquico", "Siniestro", "Tierra" };

        public List<string> Superdebilidades => new List<string> { };

        public Movimiento AtaqueDebil => new Movimiento
        {
            Nombre = "Puño fuego",
            Tipo = "Fuego",
            Danio = 30,
            Energia = 30
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Lengua Sombría",
            Tipo = "Fantasma",
            Danio = 60,
            Energia = 60
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Escudo medieval",
            Tipo = "Lucha",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Pesadilla",
            Tipo = "Siniestro",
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
