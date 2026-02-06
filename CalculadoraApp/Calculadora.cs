using System;

namespace CalculadoraApp
{
    /// <summary>
    /// Classe Calculadora avec 5 fonctions
    /// </summary>
    public class Calculadora
    {
        // 1️⃣ Sumar
        public int Sumar(int a, int b) => a + b;

        // 2️⃣ Restar
        public int Restar(int a, int b) => a - b;

        // 3️⃣ Multiplicar
        public int Multiplicar(int a, int b) => a * b;

        // 4️⃣ Dividir
        public int Dividir(int a, int b)
        {
            if (b == 0) throw new DivideByZeroException("Division par zéro impossible");
            return a / b;
        }

        // 5️⃣ EsPar
        public bool EsPar(int numero) => numero % 2 == 0;
    }
}

