using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using UndirLaFlota.Juego;

namespace UndirLaFlota;

public partial class MainPage : ContentPage
{
    private Tablero tabRival;
    private Tablero tabJugador;
    private Button[,] botonesJugador = new Button[10, 10];
    private Image[,] imagenesJugador = new Image[10, 10];
    private Image[,] imagenesRival = new Image[10, 10];

    private int contadorDisparos = 0;
    private int contadorAciertos = 0;
    private Random random = new Random();

    public MainPage()
    {
        InitializeComponent();

        ConfigurarDimensionesGrid(TableroGrid, 35);
        ConfigurarDimensionesGrid(TableroJugadorGrid, 25);

        InicializarJuego();
    }

    private void ConfigurarDimensionesGrid(Grid grid, int size)
    {
        grid.RowDefinitions.Clear();
        grid.ColumnDefinitions.Clear();

        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        for (int i = 0; i < 10; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = size });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = size });
        }
    }

    // Inicializa los objetos lógicos y monta dinámicamente las celdas del Grid visual
    private void InicializarJuego()
    {
        tabRival = new Tablero();
        tabJugador = new Tablero();

        contadorDisparos = 0;
        contadorAciertos = 0;
        LblDisparos.Text = "0";
        LblAciertos.Text = "0";

        TableroGrid.Children.Clear();
        TableroJugadorGrid.Children.Clear();

        PintarCoordenadas(TableroGrid);
        PintarCoordenadas(TableroJugadorGrid);

        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                // Configuración y montaje preventivo del Radar Rival (En la sombra)
                var gridContenedorRival = new Grid { Padding = 0, Margin = 0 };
                var imgRivalBase = new Image
                {
                    Aspect = Aspect.AspectFill,
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Fill
                };

                if (tabRival.TableroList[i][j] >= 2)
                {
                    string datosImagenEnemiga = tabRival.TableroImagenes[i, j];
                    string[] partes = datosImagenEnemiga.Split('_');

                    string tamano = partes[0];
                    string trozo = partes[1];
                    int esHorizontal = int.Parse(partes[2]);

                    imgRivalBase.Source = ImageSource.FromFile($"empire_{tamano}_{trozo}.png");

                    if (esHorizontal == 0)
                    {
                        imgRivalBase.Rotation = 90;
                    }
                }
                else
                {
                    imgRivalBase.Source = ImageSource.FromFile("transparent_casilla.png");
                }

                // Botón de máscara (Capa opaca de protección visual)
                var btnRival = new Button
                {
                    BackgroundColor = Color.FromRgb(25, 35, 45),
                    BorderColor = Color.FromRgb(56, 163, 165),
                    BorderWidth = 0.5,
                    Padding = 0,
                    Margin = 0,
                    CornerRadius = 0,
                    CommandParameter = new Tuple<int, int>(i, j)
                };

                btnRival.Clicked += (sender, e) =>
                {
                    var btn = sender as Button;
                    var pos = (Tuple<int, int>)btn.CommandParameter;
                    SeleccionJugador(btn, imgRivalBase, pos.Item1, pos.Item2);
                };

                gridContenedorRival.Children.Add(imgRivalBase);
                gridContenedorRival.Children.Add(btnRival);

                imagenesRival[i, j] = imgRivalBase;
                TableroGrid.Add(gridContenedorRival, j + 1, i + 1);

                // Configuración y visualización de la Flota Aliada del Jugador
                var imgJugador = new Image
                {
                    Aspect = Aspect.AspectFill,
                    Source = ImageSource.FromFile("transparent_casilla.png"),
                    HorizontalOptions = LayoutOptions.Fill,
                    VerticalOptions = LayoutOptions.Fill
                };

                if (tabJugador.TableroList[i][j] >= 2)
                {
                    string datosImagen = tabJugador.TableroImagenes[i, j];
                    string[] partes = datosImagen.Split('_');

                    string tamano = partes[0];
                    string trozo = partes[1];
                    int esHorizontal = int.Parse(partes[2]);

                    imgJugador.Source = ImageSource.FromFile($"rebel_{tamano}_{trozo}.png");

                    if (esHorizontal == 0)
                    {
                        imgJugador.Rotation = 90;
                    }
                }

                imagenesJugador[i, j] = imgJugador;
                TableroJugadorGrid.Add(imgJugador, j + 1, i + 1);
            }
        }
    }

    // Dibuja los índices de las coordenadas utilizando fuentes monoespaciadas y en negrita
    private void PintarCoordenadas(Grid grid)
    {
        string[] letras = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };
        for (int i = 0; i < 10; i++)
        {
            grid.Add(new Label { Text = letras[i], HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White, FontSize = 11, FontAttributes = FontAttributes.Bold, FontFamily = "Courier New" }, 0, i + 1);
            grid.Add(new Label { Text = (i + 1).ToString(), HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White, FontSize = 11, FontAttributes = FontAttributes.Bold, FontFamily = "Courier New" }, i + 1, 0);
        }
    }

    // Gestiona las interacciones tácticas, contadores, alertas y efectos de audio del Jugador
    public void SeleccionJugador(Button btn, Image imgRival, int row, int column)
    {
        string str = tabRival.Jugada(row, column);
        if (str == null) return;

        contadorDisparos++;
        LblDisparos.Text = contadorDisparos.ToString();

        btn.IsEnabled = false;
        btn.Opacity = 0;
        btn.BackgroundColor = Colors.Transparent;
        btn.BorderWidth = 0;

        if (str.Equals("Agua"))
        {
            imgRival.Source = ImageSource.FromFile("laser_fallido.png");
            Console.Beep(400, 150);
            TurnoMaquina();
        }
        else if (str.Equals("Tocado") || str.Equals("¡Hundido!"))
        {
            contadorAciertos++;
            LblAciertos.Text = contadorAciertos.ToString();
            Console.Beep(1200, 200);

            if (str.Equals("¡Hundido!"))
            {
                DisplayAlert("¡SISTEMA DESTRUIDO!", "¡Has derribado una nave del Imperio Galáctico!", "¡Por la Alianza!");
            }

            TurnoMaquina();
        }
        else if (str.Equals("Partida finalizada"))
        {
            Console.Beep(1500, 500);
            DisplayAlert("¡VICTORIA EN LA GALAXIA!", "Has derrotado a toda la flota del Emperador. ¡La galaxia está a salvo!", "OK");
            DeshabilitarTodoElTablero();
        }
    }

    // Controla los disparos automáticos del oponente con simulación de impacto visual
    private void TurnoMaquina()
    {
        bool disparoValido = false;

        while (!disparoValido)
        {
            int x = random.Next(0, 10);
            int y = random.Next(0, 10);

            string resultadoIA = tabJugador.Jugada(x, y);

            if (resultadoIA != null)
            {
                disparoValido = true;
                Image imgAfectada = imagenesJugador[x, y];

                if (resultadoIA.Equals("Agua"))
                {
                    imgAfectada.Source = ImageSource.FromFile("laser_fallido.png");
                    imgAfectada.Opacity = 1.0;
                }
                else if (resultadoIA.Equals("Tocado") || resultadoIA.Equals("¡Hundido!"))
                {
                    imgAfectada.Opacity = 0.2;

                    if (resultadoIA.Equals("¡Hundido!"))
                    {
                        DisplayAlert("¡ALERTA!", "El Imperio ha destruido una de nuestras naves.", "Evacuar");
                    }
                }
                else if (resultadoIA.Equals("Partida finalizada"))
                {
                    imgAfectada.Opacity = 0.1;
                    DisplayAlert("DERROTA", "La flota imperial ha destruido la base rebelde. Has perdido.", "Aceptar");
                    DeshabilitarTodoElTablero();
                }
            }
        }
    }

    private void DeshabilitarTodoElTablero()
    {
        foreach (var child in TableroGrid.Children)
        {
            if (child is Grid g)
            {
                foreach (var gChild in g.Children)
                {
                    if (gChild is Button btn) btn.IsEnabled = false;
                }
            }
        }
    }

    private void BtnReiniciar_Clicked(object sender, EventArgs e)
    {
        InicializarJuego();
    }
}