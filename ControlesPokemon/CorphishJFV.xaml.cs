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


namespace Prueba
{
    public sealed partial class CorphishJFV : UserControl, IPOkemonGrupal.iPokemon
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
        private double vidaMaxima = 70;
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
        public CorphishJFV()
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

        public double Vida
        {
            get { return this.pbVida.Value; }
            set { this.pbVida.Value = value; }
        }
        public double Energia
        {
            get { return this.pbEnergy.Value; }
            set { this.pbEnergy.Value = value; }
        }
        public string Nombre
        {
            get { return this.tbNombre.Text; }
            set { this.tbNombre.Text = value; }

        }
        public string Categoría
        {
            get { return this.Categoria.Text; }
            set { this.Categoria.Text = value; }
        }
        public string Tipo
        {
            get { return this.tbTipo.Text; }
            set { this.tbTipo.Text = value; }
        }
        public double Altura
        {
            get { return this.pbAltura.Value; }
            set { this.pbAltura.Value = value; }
        }
        public double Peso
        {
            get { return this.pbPeso.Value; }
            set { this.pbPeso.Value = value; }
        }
        public string Evolucion
        {
            get { return this.tbEvolucion.Text; }
            set { this.tbEvolucion.Text = value; }
        }
        public string Descripcion
        {
            get { return this.tbDescripcion.Text; }
            set { this.tbDescripcion.Text = value; }
        }

        public void activarAniIdle(bool activar)
        {
            Storyboard Basico = (Storyboard)FindName("Basico");

            if (activar)
            {
                Basico?.Begin();
            }
            else
            {
                Basico?.Stop();
            }

        }

        public void animacionAtaqueFlojo()
        {
            Storyboard ataqueFlojo = (Storyboard)FindName("Ataque_Debil");
            ataqueFlojo?.Begin();

        }


        public void animacionAtaqueFuerte()
        {
            Storyboard ataqueFuerte = (Storyboard)FindName("Ataque_Fuerte");
            ataqueFuerte?.Begin();
        }

        public void animacionCansado()
        {
            Storyboard cansado = (Storyboard)FindName("Normal_Cansado");
            cansado?.Begin();
        }

        public void animacionDefensa()
        {
            Storyboard Defensa = (Storyboard)FindName("Basico");
            verPocionVida(false);
            pbVida.Value += 50;
            Defensa?.Begin();
        }

        public void animacionDerrota()
        {
            Storyboard Derrota = (Storyboard)FindName("Muerto");
            Derrota?.Begin();
        }

        public void animacionDescasar()
        {
            Storyboard Descansar = (Storyboard)FindName("Cansado_Normal");
            verPocionEnergia(false);
            pbEnergy.Value += 50;
            Descansar?.Begin();
        }

        public void animacionHerido()
        {
            Storyboard Herido = (Storyboard)FindName("Normal_Herido");
            Herido?.Begin();
        }

        public void animacionNoCansado()
        {
            Storyboard noCansado = (Storyboard)FindName("Cansado_Normal");
            noCansado?.Begin();
        }

        public void animacionNoHerido()
        {
            Storyboard noHerido = (Storyboard)FindName("Herido_Normal");
            noHerido?.Begin();
        }

        public void verEscudo(bool ver)
        {
            Storyboard Escudo = (Storyboard)FindName("Escudo");
            if (ver)
            {
                Escudo?.Begin();
            }
            else
            {
                Escudo?.Stop();
            }
        }

        public void verFilaEnergia(bool ver)
        {
            if (!ver) { this.pbEnergy.Visibility = Visibility.Collapsed; imEnergia.Visibility = Visibility.Collapsed; }
            else { this.pbEnergy.Visibility = Visibility.Visible; imEnergia.Visibility = Visibility.Visible; }
        }

        public void verFilaVida(bool ver)
        {
            if (!ver) { this.pbVida.Visibility = Visibility.Collapsed; imCorazon.Visibility = Visibility.Collapsed; }
            else { this.pbVida.Visibility = Visibility.Visible; imCorazon.Visibility = Visibility.Visible; }
        }

        public void verFondo(bool ver)
        {
            if (!ver) { this.ImFondo.Visibility = Visibility.Collapsed; }
            else { this.ImFondo.Visibility = Visibility.Visible; }

        }

        public void verNombre(bool ver)
        {
            if (!ver) { this.tbNombre.Visibility = Visibility.Collapsed; }
            else { this.tbNombre.Visibility = Visibility.Visible; }
        }

        public void verPocionEnergia(bool ver)
        {
            if (!ver) { this.imYPotion.Visibility = Visibility.Collapsed; }
            else { this.imYPotion.Visibility = Visibility.Visible; }
        }

        public void verPocionVida(bool ver)
        {
            if (!ver) { this.imRPotion.Visibility = Visibility.Collapsed; }
            else { this.imRPotion.Visibility = Visibility.Visible; }
        }

        private void tbEvolucion_SelectionChanged(object sender, RoutedEventArgs e)
        {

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
            Nombre = "Tenaza",
            Tipo = "Dragón",
            Danio = 20,
            Energia = 15
        };

        public Movimiento AtaqueFuerte => new Movimiento
        {
            Nombre = "Burbuja Golpeante",
            Tipo = "Agua",
            Danio = 40,
            Energia = 35
        };

        public Movimiento MovDefensivo => new Movimiento
        {
            Nombre = "Defensa Divina",
            Tipo = "Hada",
            Danio = 0,
            Energia = 15
        };

        public Movimiento MovDescanso => new Movimiento
        {
            Nombre = "Reposo Submarino",
            Tipo = "Agua",
            Danio = 30,         // Recuperación de vida
            Energia = -50       // Recuperación de energía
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
                Vida -= danio * 0.5 * CalcularMultiplicador(tipo); // daño reducido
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
