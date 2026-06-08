using System;
using System.Collections.Generic;

namespace UndirLaFlota.Juego;

public class Tablero
{
    public List<List<int>> TableroList { get; set; }
    public string[,] TableroImagenes { get; set; }
    private List<int> Barcos;
    private int aciertos = 0;
    private int TotalPuntos;
    public int Dim;

    public Tablero()
    {
        Dim = 10;
        TableroList = new List<List<int>>();
        TableroImagenes = new string[10, 10];
        Barcos = new List<int> { 6, 5, 3, 3, 2 };

        foreach (int i in Barcos)
        {
            TotalPuntos += i;
        }

        TableroLimpio();
        GenerarTablero();
    }

    // Inicializa el despliegue aleatorio de toda la flota
    public void GenerarTablero()
    {
        int idBarco = 2;
        foreach (int i in Barcos)
        {
            GenerarBarco(i, idBarco);
            idBarco++;
        }
    }

    // Algoritmo de posicionamiento aleatorio y validación de colisiones para un barco
    private void GenerarBarco(int tamano, int idBarco)
    {
        Random random = new Random();
        int x = 0, y = 0, dir = 0, P_x = 0, P_y = 0;
        bool entra = false;
        int pos;

        while (!entra)
        {
            entra = true;
            x = random.Next(0, Dim);
            y = random.Next(0, Dim);
            dir = random.Next(0, 4); // 0: Abajo, 1: Arriba, 2: Derecha, 3: Izquierda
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

        int esHorizontal = (dir == 2 || dir == 3) ? 1 : 0;
        P_x = x;
        P_y = y;
        pos = 0;

        while (pos < tamano)
        {
            TableroList[P_x][P_y] = idBarco;

            int indiceTrozoReal = pos;
            if (dir == 1 || dir == 3)
            {
                indiceTrozoReal = (tamano - 1) - pos;
            }

            TableroImagenes[P_x, P_y] = $"{tamano}_{indiceTrozoReal}_{esHorizontal}";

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

    // Resetea las matrices de datos del escenario a su estado inicial vacío
    private void TableroLimpio()
    {
        aciertos = 0;
        TableroList.Clear();
        for (int i = 0; i < Dim; i++)
        {
            TableroList.Add(new List<int>());
            for (int j = 0; j < Dim; j++)
            {
                TableroList[i].Add(0);
                TableroImagenes[i, j] = "0_0_0";
            }
        }
    }

    // Procesa el impacto del disparo recibido devolviendo el estado de la celda afectada
    public string Jugada(int x, int y)
    {
        int casilla = TableroList[x][y];

        if (casilla == 0)
        {
            TableroList[x][y] = 1;
            return "Agua";
        }
        else if (casilla == 1 || casilla < 0)
        {
            return null;
        }
        else if (casilla >= 2)
        {
            aciertos++;
            int idBarcoGolpeado = casilla;
            TableroList[x][y] = -idBarcoGolpeado;

            if (aciertos >= TotalPuntos)
            {
                return "Partida finalizada";
            }

            if (EstaBarcoHundido(idBarcoGolpeado))
            {
                return "¡Hundido!";
            }

            return "Tocado";
        }

        return null;
    }

    // Comprueba si quedan segmentos intactos asociados al identificador del barco evaluado
    private bool EstaBarcoHundido(int idBarco)
    {
        for (int i = 0; i < Dim; i++)
        {
            for (int j = 0; j < Dim; j++)
            {
                if (TableroList[i][j] == idBarco)
                {
                    return false;
                }
            }
        }
        return true;
    }
}