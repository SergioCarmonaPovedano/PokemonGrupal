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
using muxc = Microsoft.UI.Xaml.Controls;



// La plantilla de elemento Página en blanco está documentada en https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0xc0a

namespace IPOkemonGrupal
{
    /// <summary>
    /// Página vacía que se puede usar de forma independiente o a la que se puede navegar dentro de un objeto Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            var theme = Application.Current.RequestedTheme;

            string imageSource = theme == ApplicationTheme.Dark
                ? "ms-appx:///Assets/PokeBall_Blanca.png"
                : "ms-appx:///Assets/PokeBall.png";

            PokeballImage.Source = new BitmapImage(new Uri(imageSource));

            IniciarAnimacionPokeball();
        }

        private void BtnEntrarCombate_Click(object sender, RoutedEventArgs e)
        {
            BienvenidaPanel.Visibility = Visibility.Collapsed;
            ContentFrame.Navigate(typeof(CombatePage));

            // Forzar selección visual del item "Combate"
            foreach (var item in navView.MenuItems)
            {
                if (item is muxc.NavigationViewItem navItem && navItem.Tag?.ToString() == "combate")
                {
                    navView.SelectedItem = navItem;
                    break;
                }
            }
        }


        private void navView_SelectionChanged(muxc.NavigationView sender, muxc.NavigationViewSelectionChangedEventArgs args)
        {
            var tag = (args.SelectedItem as muxc.NavigationViewItem)?.Tag?.ToString();

            if (tag == "inicio")
            {
                ContentFrame.Content = null;
                BienvenidaPanel.Visibility = Visibility.Visible;
                navView.IsPaneOpen = false;
            }
            else
            {
                // Ocultar bienvenida en cualquier otra opción
                BienvenidaPanel.Visibility = Visibility.Collapsed;
                navView.IsPaneOpen = true;

                switch (tag)
                {
                    case "pokedex":
                        ContentFrame.Navigate(typeof(PokedexPage));
                        break;
                    case "combate":
                        ContentFrame.Navigate(typeof(CombatePage));
                        navView.IsPaneOpen = false; // Cerrar el panel al entrar en Combate
                        break;
                    case "info":
                        ContentFrame.Navigate(typeof(InfoPage));
                        navView.IsPaneOpen = true;
                        break;

                }
            }
        }

        private void BtnEntrarPokedex_Click(object sender, RoutedEventArgs e)
        {
            BienvenidaPanel.Visibility = Visibility.Collapsed;
            ContentFrame.Navigate(typeof(PokedexPage));

            // Forzar selección visual del item "Pokédex"
            foreach (var item in navView.MenuItems)
            {
                if (item is muxc.NavigationViewItem navItem && navItem.Tag?.ToString() == "pokedex")
                {
                    navView.SelectedItem = navItem;
                    break;
                }
            }
        }
        private void IniciarAnimacionPokeball()
        {
            var storyboard = new Storyboard();
            var animacion = new DoubleAnimation
            {
                From = 0,
                To = 360,
                Duration = new Duration(TimeSpan.FromSeconds(3)),
                RepeatBehavior = RepeatBehavior.Forever
            };

            Storyboard.SetTarget(animacion, PokeballRotate);
            Storyboard.SetTargetProperty(animacion, "Angle");

            storyboard.Children.Add(animacion);
            storyboard.Begin();
        }


    }

}
