using System;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI;
using IPOkemonGrupal; // Asegúrate de que este namespace es el correcto
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;
using System.Reflection;
using Windows.UI.Text;
using Windows.UI.Xaml.Media.Imaging;

namespace IPOkemonGrupal
{
    public sealed partial class CombatePage : Page
    {
        private iPokemon turnoActual;
        private bool pocionVidaUsadaP1 = false;
        private bool pocionEnergiaUsadaP1 = false;
        private bool pocionVidaUsadaP2 = false;
        private bool pocionEnergiaUsadaP2 = false;

        private iPokemon pokemon1;
        private iPokemon pokemon2;

        public CombatePage()
        {
            this.InitializeComponent();
            CargarPokemons();
            btnIniciarCombate.Click += BtnIniciarCombate_Click;
        }

        private void ResaltarTurno(iPokemon activo)
        {
            bordeP1.BorderThickness = (activo == pokemon1) ? new Thickness(5) : new Thickness(0);
            bordeP2.BorderThickness = (activo == pokemon2) ? new Thickness(5) : new Thickness(0);
        }

        private void BtnIniciarCombate_Click(object sender, RoutedEventArgs e)
        {
            lvJugador1.Visibility = Visibility.Collapsed;
            lvJugador2.Visibility = Visibility.Collapsed;
            btnIniciarCombate.Visibility = Visibility.Collapsed;

            // Expandir zona central
            colJugador1.Width = new GridLength(0);
            colJugador2.Width = new GridLength(0);

            turnoActual = pokemon1;
            ResaltarTurno(turnoActual);
            ActualizarBotonera(turnoActual);
        }

        private void CargarPokemons()
        {
            List<PokemonListado> todosLosPokemons = new List<PokemonListado>();
            var tipos = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => typeof(iPokemon).IsAssignableFrom(t) &&
                            t.IsClass &&
                            !t.IsAbstract);

            var lista = new List<PokemonListado>();
            foreach (var tipo in tipos)
            {
                lista.Add(new PokemonListado
                {
                    NombreClase = tipo.Name,
                    Tipo = tipo
                });
            }
            todosLosPokemons = lista.OrderBy(p => p.NombreClase).ToList();
        
            lvJugador1.ItemsSource = todosLosPokemons;
            lvJugador2.ItemsSource = todosLosPokemons;
        }

        private void MostrarNotificacionFinCombate(iPokemon ganador)
        {
            string nombreJugador;

            if (ganador == pokemon1)
                nombreJugador = "Jugador 1";
            else if (ganador == pokemon2)
                nombreJugador = "Jugador 2";
            else
                nombreJugador = "Desconocido";

            var plantilla = new Windows.Data.Xml.Dom.XmlDocument();
            plantilla.LoadXml($@"
    <toast>
        <visual>
            <binding template='ToastGeneric'>
                <text>¡Combate terminado!</text>
                <text>{nombreJugador} ha ganado con {ganador.Nombre}</text>
            </binding>
        </visual>
    </toast>");

            var noti = new Windows.UI.Notifications.ToastNotification(plantilla);
            var toast = Windows.UI.Notifications.ToastNotificationManager.CreateToastNotifier();
            toast.Show(noti);
        }

        private void ActualizarBotonera(iPokemon pokemon)
        {
            panelMovimientos.Children.Clear();

            bool esP1 = pokemon == pokemon1;
            bool vidaUsada = esP1 ? pocionVidaUsadaP1 : pocionVidaUsadaP2;
            bool energiaUsada = esP1 ? pocionEnergiaUsadaP1 : pocionEnergiaUsadaP2;

            // Botón poción de vida (imagen solo si no está usada)
            var btnVida = new Button
            {
                Width = 100,
                Height = 100,
                Margin = new Thickness(8),
                Background = new SolidColorBrush(Windows.UI.Colors.Transparent),
                BorderThickness = new Thickness(0),
                IsEnabled = !vidaUsada,
                Content = vidaUsada ? null : new Image
                {
                    Source = new BitmapImage(new Uri("ms-appx:///Assets/red-potion.png")),
                    Stretch = Stretch.Uniform
                }
            };
            btnVida.Click += (s, e) => UsarPocionVida(pokemon);
            panelMovimientos.Children.Add(btnVida);

            // Botones de movimientos
            for (int i = 0; i < pokemon.Movimientos.Count; i++)
            {
                var mov = pokemon.Movimientos[i];
                var boton = new Button
                {
                    Width = 160,
                    Height = 120,
                    Margin = new Thickness(8),
                    IsEnabled = pokemon.Energia >= mov.Energia,
                    Background = new SolidColorBrush(GetColorPorTipo(mov.Tipo)),
                    Foreground = new SolidColorBrush(Colors.White),
                    Content = new StackPanel
                    {
                        Orientation = Orientation.Vertical,
                        Children =
                {
                    new TextBlock { Text = mov.Nombre, FontWeight = FontWeights.Bold },
                    new TextBlock { Text = "Tipo: " + mov.Tipo },
                    new TextBlock
                    {
                        Text = GenerarDescripcionMovimiento(mov, i),
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = TextAlignment.Center
                    }
                }
                    }
                };
                int indice = i;
                boton.Click += (s, e) => RealizarMovimiento(pokemon, indice);
                panelMovimientos.Children.Add(boton);
            }

            // Botón poción de energía (imagen solo si no está usada)
            var btnEnergia = new Button
            {
                Width = 100,
                Height = 100,
                Margin = new Thickness(8),
                Background = new SolidColorBrush(Windows.UI.Colors.Transparent),
                BorderThickness = new Thickness(0),
                IsEnabled = !energiaUsada,
                Content = energiaUsada ? null : new Image
                {
                    Source = new BitmapImage(new Uri("ms-appx:///Assets/yellow-potion.png")),
                    Stretch = Stretch.Uniform
                }
            };
            btnEnergia.Click += (s, e) => UsarPocionEnergia(pokemon);
            panelMovimientos.Children.Add(btnEnergia);
        }

        private void RealizarMovimiento(iPokemon atacante, int indice)
        {
            iPokemon defensor = atacante == pokemon1 ? pokemon2 : pokemon1;

            double danio = atacante.Atacar(indice);
            defensor.RecibirDanio(danio, atacante.Movimientos[indice].Tipo);
            defensor.ComprobarEstado();
            if (pokemon1.Vida <= 0 || pokemon2.Vida <= 0)
            {
                MostrarNotificacionFinCombate(pokemon1.Vida > 0 ? pokemon1 : pokemon2);
                panelMovimientos.Children.Clear();

                var botonReiniciar = new Button
                {
                    Content = "Volver a combatir",
                    Width = 200,
                    Height = 80,
                    FontSize = 20
                };
                botonReiniciar.Click += (s, e) =>
                {
                    Frame.Navigate(typeof(CombatePage));
                };

                panelMovimientos.Children.Add(botonReiniciar);
                return;
            }
            turnoActual = defensor;
            ResaltarTurno(turnoActual);
            ActualizarBotonera(turnoActual);
        }

        private void UsarPocionVida(iPokemon p)
        {
            if (p == pokemon1 && !pocionVidaUsadaP1)
            {
                p.UsarPocionVida();
                pocionVidaUsadaP1 = true;
            }
            else if (p == pokemon2 && !pocionVidaUsadaP2)
            {
                p.UsarPocionVida();
                pocionVidaUsadaP2 = true;
            }
            ActualizarBotonera(p);
        }

        private void UsarPocionEnergia(iPokemon p)
        {
            if (p == pokemon1 && !pocionEnergiaUsadaP1)
            {
                p.UsarPocionEnergia();
                pocionEnergiaUsadaP1 = true;
            }
            else if (p == pokemon2 && !pocionEnergiaUsadaP2)
            {
                p.UsarPocionEnergia();
                pocionEnergiaUsadaP2 = true;
            }
            ActualizarBotonera(p);
        }

        private string GenerarDescripcionMovimiento(Movimiento mov, int indice)
        {
            if (indice==2)
                return "Protege 0.5 del daño durante 3 turnos";
            else if (indice==3)
                return $"Recupera {mov.Danio} vida y {Math.Abs(mov.Energia)} energía";
            else
                return $"Daño: {mov.Danio} | Energía: {mov.Energia}";
        }

        private Color GetColorPorTipo(string tipo)
        {
            switch (tipo.ToLower())
            {
                case "fuego": return Colors.OrangeRed;
                case "agua": return Colors.SkyBlue;
                case "planta": return Colors.ForestGreen;
                case "eléctrico": return Colors.Gold;
                case "psíquico": return Colors.MediumPurple;
                case "lucha": return Colors.IndianRed;
                case "volador": return Colors.LightBlue;
                case "bicho": return Colors.OliveDrab;
                case "normal": return Colors.LightGray;
                case "hielo": return Colors.LightCyan;
                case "dragón": return Colors.DarkSlateBlue;
                case "fantasma": return Colors.Indigo;
                case "siniestro": return Colors.DarkSlateGray;
                case "acero": return Colors.SlateGray;
                case "hada": return Colors.HotPink;
                case "roca": return Colors.SaddleBrown;
                case "tierra": return Colors.Peru;
                case "veneno": return Colors.MediumOrchid;
                default: return Colors.Gray;
            }
        }

        private void lvJugador1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvJugador1.SelectedItem is PokemonListado seleccion && seleccion.Tipo is Type tipo)
            {
                pokemon1 = (iPokemon)Activator.CreateInstance(tipo);
                pokemon1.verFilaVida(true);
                pokemon1.verFilaEnergia(true);
                pokemon1.verFondo(false);
                pokemon1.verNombre(false);
                pokemon1.verPocionEnergia(false);
                pokemon1.verPocionVida(false);
                pokemon1.activarAniIdle(true);
                pokemon1.Vida = pokemon1.VidaMaxima; // Aseguramos que la vida esté al máximo al seleccionar un Pokémon
                var uiElement1 = pokemon1 as UIElement;
                uiElement1.RenderTransformOrigin = new Point(0.5, 0.5);
                if (!pokemon1.isFacingRight)
                {
                    uiElement1.RenderTransform = new ScaleTransform { ScaleX = -1 };
                }
                pokemonJugador1.Content = uiElement1;
            }

            ComprobarInicioDisponible();
        }

        private void lvJugador2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvJugador2.SelectedItem is PokemonListado seleccion && seleccion.Tipo is Type tipo)
            {
                pokemon2 = (iPokemon)Activator.CreateInstance(tipo);
                pokemon2.verFilaVida(true);
                pokemon2.verFilaEnergia(true);
                pokemon2.verFondo(false);
                pokemon2.verNombre(false);
                pokemon2.verPocionEnergia(false);
                pokemon2.verPocionVida(false);
                pokemon2.activarAniIdle(true);
                pokemon2.Vida = pokemon2.VidaMaxima; // Aseguramos que la vida esté al máximo al seleccionar un Pokémon
                var uiElement2 = pokemon2 as UIElement;
                uiElement2.RenderTransformOrigin = new Point(0.5, 0.5);
                if (pokemon2.isFacingRight)
                {
                    uiElement2.RenderTransform = new ScaleTransform { ScaleX = -1 };
                }
                pokemonJugador2.Content = uiElement2;
            }

            ComprobarInicioDisponible();
        }

        private void ComprobarInicioDisponible()
        {
            btnIniciarCombate.IsEnabled = (pokemon1 != null && pokemon2 != null);
        }
    }
}