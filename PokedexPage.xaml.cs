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
using Windows.UI.Xaml.Navigation;
using System.Reflection;
using IPOkemonGrupal;


namespace IPOkemonGrupal
{
    public class PokemonListado
    {
        public string NombreClase { get; set; }
        public Type Tipo { get; set; }
    }

    public sealed partial class PokedexPage : Page
    {
        public PokedexPage()
        {
            this.InitializeComponent();
            CargarPokemons();
        }

        private List<PokemonListado> todosLosPokemons = new List<PokemonListado>();
        private void AplicarFiltros()
        {
            if (todosLosPokemons == null || lvPokedex == null)
                return;

            string texto = txtBusqueda.Text?.ToLower() ?? "";
            var comboItem = cmbTipo.SelectedItem as ComboBoxItem;
            string tipoSeleccionado = comboItem != null ? comboItem.Content.ToString() : "Todos";

            var filtrados = todosLosPokemons.Where(p =>
            {
                bool coincideNombre = p.NombreClase.ToLower().Contains(texto);
                if (Activator.CreateInstance(p.Tipo) is iPokemon pk)
                {
                    bool coincideTipo = tipoSeleccionado == "Todos" || pk.Tipo.ToLower().Contains(tipoSeleccionado.ToLower());
                    return coincideNombre && coincideTipo;
                }
                return false;
            }).ToList();

            lvPokedex.ItemsSource = filtrados.OrderBy(p => p.NombreClase).ToList();
        }
        private void txtBusqueda_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void cmbTipo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void CargarPokemons()
        {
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
            lvPokedex.ItemsSource = todosLosPokemons;
        }
        private void lvPokedex_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvPokedex.SelectedItem is PokemonListado seleccionado)
            {
                if (Activator.CreateInstance(seleccionado.Tipo) is iPokemon instancia)
                {
                    instancia.verNombre(false);
                    instancia.verFondo(true);
                    instancia.verFilaVida(false);
                    instancia.verFilaEnergia(false);
                    instancia.verPocionEnergia(false);
                    instancia.verPocionVida(false);
                    instancia.activarAniIdle(true);

                    // Contenedor visual del Pokémon
                    var contenedor = new Grid
                    {
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 20, 0, 20)
                    };

                    var pokemonControl = instancia as UIElement;
                    pokemonControl.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
                    pokemonControl.SetValue(FrameworkElement.HeightProperty, 375.0);

                    contenedor.Children.Add(pokemonControl);


                    // Etiqueta de tipo con color
                    // Contenedor horizontal de las etiquetas de tipo
                    var tipoPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        Spacing = 8
                    };

                    // Separar por " / " y generar etiquetas
                    var tipos = instancia.Tipo.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (var tipoRaw in tipos)
                    {
                        var tipo = tipoRaw.Trim();
                        var color = Windows.UI.Colors.Gray;

                        switch (tipo.ToLower())
                        {
                            case "fuego": color = Windows.UI.Colors.OrangeRed; break;
                            case "agua": color = Windows.UI.Colors.SkyBlue; break;
                            case "planta": color = Windows.UI.Colors.ForestGreen; break;
                            case "eléctrico": color = Windows.UI.Colors.Gold; break;
                            case "psíquico": color = Windows.UI.Colors.MediumPurple; break;
                            case "lucha": color = Windows.UI.Colors.IndianRed; break;
                            case "volador": color = Windows.UI.Colors.LightBlue; break;
                            case "bicho": color = Windows.UI.Colors.OliveDrab; break;
                            case "normal": color = Windows.UI.Colors.LightGray; break;
                            case "hielo": color = Windows.UI.Colors.LightCyan; break;
                            case "dragón": color = Windows.UI.Colors.DarkSlateBlue; break;
                            case "fantasma": color = Windows.UI.Colors.Indigo; break;
                            case "siniestro": color = Windows.UI.Colors.DarkSlateGray; break;
                            case "acero": color = Windows.UI.Colors.SlateGray; break;
                            case "hada": color = Windows.UI.Colors.HotPink; break;
                            case "roca": color = Windows.UI.Colors.SaddleBrown; break;
                            case "tierra": color = Windows.UI.Colors.Peru; break;
                            case "veneno": color = Windows.UI.Colors.MediumOrchid; break;
                        }

                        var etiqueta = new Border
                        {
                            Background = new SolidColorBrush(color),
                            Padding = new Thickness(10, 4, 10, 4),
                            CornerRadius = new CornerRadius(6),
                            HorizontalAlignment = HorizontalAlignment.Left,
                            Child = new TextBlock
                            {
                                Text = tipo,
                                FontSize = 16,
                                Foreground = new SolidColorBrush(Windows.UI.Colors.White)
                            }
                        };

                        tipoPanel.Children.Add(etiqueta);
                    }



                    // Panel de ficha
                    var layout = new StackPanel
                    {
                        Orientation = Orientation.Vertical,
                        Spacing = 12,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(20)
                    };

                    layout.Children.Add(contenedor);
                    layout.Children.Add(new TextBlock { Text = "Nombre: " + instancia.Nombre, FontSize = 24, FontWeight = Windows.UI.Text.FontWeights.Bold });
                    layout.Children.Add(tipoPanel);
                    layout.Children.Add(new TextBlock { Text = "Categoría: " + instancia.Categoría, FontSize = 16 });
                    layout.Children.Add(new TextBlock { Text = "Altura: " + instancia.Altura.ToString("0.00") + " m", FontSize = 16 });
                    layout.Children.Add(new TextBlock { Text = "Peso: " + instancia.Peso.ToString("0.00") + " kg", FontSize = 16 });
                    layout.Children.Add(new TextBlock { Text = "Evolución: " + instancia.Evolucion, FontSize = 16 });
                    layout.Children.Add(new TextBlock
                    {
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Text = instancia.Descripcion,
                        TextWrapping = TextWrapping.Wrap,
                        FontSize = 15,
                        MaxWidth = 600,
                        Margin = new Thickness(0, 10, 0, 0)
                    });

                    DetallePokemon.Content = layout;
                }
            }
        }
    }
}
