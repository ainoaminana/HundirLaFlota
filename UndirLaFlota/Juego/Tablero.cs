
namespace UndirLaFlota.Juego;

public class Tablero
{
    public List<List<int>> TableroList { get; set; }
    private List<int> Barcos;
    private int aciertos = 0;
    private int TotalPuntos;
    public int Dim;
    

    public Tablero()
    {
        Dim = 10;
        TableroList = new List<List<int>>();
        Barcos= new List<int>();
        Barcos.Add(6);
        Barcos.Add(5);
        Barcos.Add(3);
        Barcos.Add(3);
        Barcos.Add(2);
        foreach (int i in Barcos)
        {
            TotalPuntos += i;
        }
        
        TableroLimpio();
        GenerarTablero();
    }

    private void TableroLimpio()
    {
        aciertos = 0;
        // Vacia la lista por completo para que no se acumulen filas 
        // de partidas anteriores en la memoria
        TableroList.Clear();

        for (int i = 0; i < Dim; i++)
        {
            TableroList.Add(new List<int>());
            for (int j = 0; j < Dim; j++)
            {
                TableroList[i].Add(0);
            }
        }
    }

    public void GenerarTablero()
    {
        // Usa un ID para diferenciar cada barco
        int idBarco = 2;
        foreach (int i in Barcos)
        {
            GenerarBarco(i, idBarco);
            idBarco++; // Cada barco tendrá su propio número único
        }
    }

    private void GenerarBarco(int tamano, int idBarco)
    {
        Random random = new Random();
        int x = 0;
        int y = 0;
        int dir = 0;
        int P_x = 0;
        int P_y = 0;
        bool entra = false;
        int pos;
        while (!entra)
        {
            entra = true;
            x = random.Next(0, Dim);
            y = random.Next(0, Dim);
            dir = random.Next(0, 4);
            P_x = x;
            P_y = y;
            pos = 0;
            while (pos < tamano)
            {
                if (P_x < 0 || P_x >= 10 || P_y < 0 || P_y >= 10)
                {
                    entra = false;
                    break;
                }
                else if (TableroList[P_x][P_y] != 0)
                {
                    entra = false;
                    break;
                }

                switch (dir)
                {
                    case 0: P_x++; break;
                    case 1: P_x--; break;
                    case 2: P_y++; break;
                    case 3: P_y--; break;
                }
                pos++;
            }
        }
        P_x = x;
        P_y = y;
        if (entra)
        {
            pos = 0;
            while (pos < tamano)
            {
                // Guarda el ID único de este barco en la matriz
                TableroList[P_x][P_y] = idBarco;
                switch (dir)
                {
                    case 0: P_x++; break;
                    case 1: P_x--; break;
                    case 2: P_y++; break;
                    case 3: P_y--; break;
                }
                pos++;
            }
        }
    }

    public String Jugada(int x, int y)
    {
        int casilla = TableroList[x][y];

        if (casilla == 0)
        {
            TableroList[x][y] = 1;
            return "Agua";
        }
        // Si es 1 (agua disparada) o negativo (barco ya tocado), no hace nada
        else if (casilla == 1 || casilla < 0)
        {
            return null;
        }
        // Si es mayor o igual a 2, significa que hay un barco con un ID único
        else if (casilla >= 2)
        {
            aciertos++;

            // Guarda el ID original del barco antes de cambiarlo
            int idBarcoGolpeado = TableroList[x][y];

            // Convierte el ID en negativo (ej: si era el barco 3, ahora es -3) para marcarlo como TOCADO
            TableroList[x][y] = -idBarcoGolpeado;

            if (aciertos >= TotalPuntos)
            {
                return "Partida finalizada";
            }

            // Comprueba si quedan partes de este barco específico en el tablero
            if (EstaBarcoHundido(idBarcoGolpeado))
            {
                return "¡Hundido!";
            }

            return "Tocado";
        }

        return null;
    }

    private bool EstaBarcoHundido(int idBarco)
    {
        // En lugar de hacer un escaneo complejo de vecinos que pueda fallar por los ejes cruzados de MAUI,
        // simplemente recorre la matriz del tablero buscando si queda alguna casilla con el ID de este barco.
        // Si queda algún número positivo idBarco, es que ese trozo sigue a flote.
        for (int i = 0; i < Dim; i++)
        {
            for (int j = 0; j < Dim; j++)
            {
                if (TableroList[i][j] == idBarco)
                {
                    return false; // Se ha encontrado una parte intacta, por lo que no está hundido.
                }
            }
        }
        // Si recorre todo el tablero y no encuentra el ID positivo, está hundido
        return true;
    }

}