using System;
using System.Collections.Generic;

class EjercicioPrimerCaracter
{
    public static void Ejecutar()
    {
        string[] pruebas =
        {
            "programacion",
            "aabbcdd",
            "stress",
            "aabb",
            "AaBbCcA"
        };

        foreach (string prueba in pruebas)
        {
            char? resultado = PrimerCaracterNoRepetido(prueba);

            if (resultado.HasValue)
                Console.WriteLine($"{prueba} => {resultado}");
            else
                Console.WriteLine($"{prueba} => null");
        }
    }

    static char? PrimerCaracterNoRepetido(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return null;

        texto = texto.ToLower();

        Dictionary<char, int> frecuencias = new Dictionary<char, int>();

        foreach (char caracter in texto)
        {
            if (frecuencias.ContainsKey(caracter))
                frecuencias[caracter]++;
            else
                frecuencias[caracter] = 1;
        }

        foreach (char caracter in texto)
        {
            if (frecuencias[caracter] == 1)
                return caracter;
        }

        return null;
    }
}