using System;
using System.Collections.Generic;

class EjercicioParentesis
{
    public static void Ejecutar()
    {
        string[] pruebas =
        {
            "()[]{}",
            "([{}])",
            "(]",
            "([)]",
            "{[()]}",
            "a+(b*c)-[d/e]"
        };

        foreach (string prueba in pruebas)
        {
            Console.WriteLine($"{prueba} => {EstaBalanceado(prueba)}");
        }
    }

    static bool EstaBalanceado(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return true;

        Stack<char> pila = new Stack<char>();

        Dictionary<char, char> pares = new Dictionary<char, char>
        {
            { ')', '(' },
            { ']', '[' },
            { '}', '{' }
        };

        foreach (char caracter in texto)
        {
            if (caracter == '(' || caracter == '[' || caracter == '{')
            {
                pila.Push(caracter);
            }
            else if (pares.ContainsKey(caracter))
            {
                if (pila.Count == 0)
                    return false;

                char ultimoAbierto = pila.Pop();

                if (ultimoAbierto != pares[caracter])
                    return false;
            }
        }

        return pila.Count == 0;
    }
}