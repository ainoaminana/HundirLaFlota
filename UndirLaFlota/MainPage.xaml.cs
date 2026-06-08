using UndirLaFlota.Juego;

namespace UndirLaFlota
{
    public partial class MainPage : ContentPage
    {
        // Dos tableros lógicos
        private Tablero tabRival;   // El de la máquina (donde dispara el jugador)
        private Tablero tabJugador; // El del jugador (donde dispara la máquina)
        
        // Matriz de botones para poder pintar los disparos de la máquina en el tablero del jugador
        private Button[,] botonesJugador = new Button[10, 10];
        
        private int contadorDisparos = 0;
        private int contadorAciertos = 0;
        private Random random = new Random();

        public MainPage()
        {
            InitializeComponent();
            
            // Configurar dinámicamente las dimensiones de las celdas en C# para ahorrar espacio en XAML
            ConfigurarDimensionesGrid(TableroGrid, 35);
            ConfigurarDimensionesGrid(TableroJugadorGrid, 25); // El tablero del jugador es más pequeño para que quepa bien

            InicializarJuego();
        }

        private void ConfigurarDimensionesGrid(Grid grid, int size)
        {
            grid.RowDefinitions.Clear();
            grid.ColumnDefinitions.Clear();
            for (int i = 0; i < 11; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = size });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = size });
            }
        }

        private void InicializarJuego()
        {
            // Crea las dos lógicas de juego independientes
            tabRival = new Tablero();
            tabJugador = new Tablero();

            contadorDisparos = 0;
            contadorAciertos = 0;
            LblDisparos.Text = "0";
            LblAciertos.Text = "0";

            TableroGrid.Children.Clear();
            TableroJugadorGrid.Children.Clear();

            // Rellenar etiquetas de coordenadas para ambos tableros
            PintarCoordenadas(TableroGrid);
            PintarCoordenadas(TableroJugadorGrid);

            // Generar ambos tableros visuales
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    // 1. Botón para atacar al Rival
                    var btnRival = new Button
                    {
                        BackgroundColor = Color.FromRgb(34, 87, 122),
                        CommandParameter = new Tuple<int, int>(i, j)
                    };
                    btnRival.Clicked += (sender, e) =>
                    {
                        var btn = sender as Button;
                        var pos = (Tuple<int, int>)btn.CommandParameter;
                        SeleccionJugador(btn, pos.Item1, pos.Item2);
                    };
                    TableroGrid.Add(btnRival, i + 1, j + 1);

                    // 2. Botón de visualización de la flota del jugador (No clickeable por el usuario)
                    var btnJugador = new Button
                    {
                        IsEnabled = false,
                        // Para que pinte todos los barcos con IDs (2, 3, 4, 5, 6)
                        BackgroundColor = tabJugador.TableroList[i][j] >= 2 ? Color.FromRgb(46, 117, 89) : Color.FromRgb(20, 24, 46)
                    };
                    botonesJugador[i, j] = btnJugador; // Guarda la referencia para que la IA lo pueda pintar luego
                    TableroJugadorGrid.Add(btnJugador, i + 1, j + 1);
                }
            }
        }

        private void PintarCoordenadas(Grid grid)
        {
            string[] letras = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J" };
            for (int i = 0; i < 10; i++)
            {
                grid.Add(new Label { Text = letras[i], HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White, FontSize = 10 }, 0, i + 1);
                grid.Add(new Label { Text = (i + 1).ToString(), HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, TextColor = Colors.White, FontSize = 10 }, i + 1, 0);
            }
        }

        public void SeleccionJugador(Button btn, int row, int column)
        {
            string str = tabRival.Jugada(row, column);
            if (str == null) return;

            contadorDisparos++;
            LblDisparos.Text = contadorDisparos.ToString();
            btn.IsEnabled = false;

            if (str.Equals("Agua"))
            {
                btn.Text = "💧";
                btn.BackgroundColor = Color.FromRgb(128, 207, 224);
                
                // Si el jugador dispara o falla, es el turno de la máquina
                TurnoMaquina();
            }
            else if (str.Equals("Tocado"))
            {
                contadorAciertos++;
                LblAciertos.Text = contadorAciertos.ToString();
                btn.Text = "💥";
                btn.BackgroundColor = Color.FromRgb(230, 57, 70);
                
                TurnoMaquina();
            }
            else if (str.Equals("Partida finalizada"))
            {
                btn.Text = "💥";
                btn.BackgroundColor = Color.FromRgb(230, 57, 70);
                DisplayAlert("¡VICTORIA!", "¡Has hundido toda la flota enemiga antes que la IA!", "OK");
                DeshabilitarTodoElTablero();
            }
            else if (str.Equals("¡Hundido!"))
            {
                contadorAciertos++;
                LblAciertos.Text = contadorAciertos.ToString();
                btn.Text = "💀";
                btn.BackgroundColor = Color.FromRgb(110, 13, 22);

                DisplayAlert("¡Buen disparo!", "¡Has hundido un barco enemigo!", "Continuar");

                TurnoMaquina();
            }
            else if (str.Equals("Partida finalizada"))
            {
                btn.Text = "💀";
                btn.BackgroundColor = Color.FromRgb(110, 13, 22);
                DisplayAlert("¡VICTORIA!", "¡Has hundido toda la flota enemiga antes que la IA!", "OK");
                DeshabilitarTodoElTablero();
            }
        }

        private void TurnoMaquina()
        {
            bool disparoValido = false;

            while (!disparoValido)
            {
                int x = random.Next(0, 10);
                int y = random.Next(0, 10);

                // Fuerza a la máquina a ejecutar su jugada en el tablero del usuario
                string resultadoIA = tabJugador.Jugada(x, y);

                // Si devuelve null es que la IA ya había disparado ahí, el bucle "while" buscará otra casilla
                if (resultadoIA != null)
                {
                    disparoValido = true;
                    Button btnAfectado = botonesJugador[x, y];

                    if (resultadoIA.Equals("Agua"))
                    {
                        btnAfectado.Text = "💧";
                        btnAfectado.BackgroundColor = Colors.DarkBlue;
                    }
                    else if (resultadoIA.Equals("Tocado"))
                    {
                        btnAfectado.Text = "💥";
                        btnAfectado.BackgroundColor = Colors.Purple;
                    }
                    else if (resultadoIA.Equals("¡Hundido!"))
                    {
                        btnAfectado.Text = "💀";
                        btnAfectado.BackgroundColor = Colors.Purple;

                        DisplayAlert("¡Oh no!", "¡El enemigo ha hundido uno de tus barcos!", "Continuar");
                    }
                    else if (resultadoIA.Equals("Partida finalizada"))
                    {
                        btnAfectado.Text = "💀";
                        btnAfectado.BackgroundColor = Colors.Purple;
                        DisplayAlert("DERROTA", "El enemigo ha destruido todos tus barcos. ¡Has perdido!", "Aceptar");
                        DeshabilitarTodoElTablero();
                    }
                }
            }
        }

        private void DeshabilitarTodoElTablero()
        {
            foreach (var child in TableroGrid.Children)
            {
                if (child is Button btn) btn.IsEnabled = false;
            }
        }

        private void BtnReiniciar_Clicked(object sender, EventArgs e)
        {
            InicializarJuego();
        }
    }
}