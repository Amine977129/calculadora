using System;
using Xunit;
using CalculadoraApp;

namespace CalculadoraTests
{
    public class CalculadoraTests
    {
        private Calculadora _calculadora = new Calculadora();

        [Fact]
        public void TestSumar()
        {
            Assert.Equal(5, _calculadora.Sumar(2, 3));
            Assert.Equal(0, _calculadora.Sumar(-2, 2));
            Assert.NotEqual(10, _calculadora.Sumar(3, 3));
        }

        [Fact]
        public void TestRestar()
        {
            Assert.Equal(1, _calculadora.Restar(3, 2));
            Assert.Equal(-5, _calculadora.Restar(0, 5));
            Assert.NotEqual(10, _calculadora.Restar(8, 1));
        }

        [Fact]
        public void TestMultiplicar()
        {
            Assert.Equal(6, _calculadora.Multiplicar(2, 3));
            Assert.Equal(0, _calculadora.Multiplicar(5, 0));
            Assert.NotEqual(9, _calculadora.Multiplicar(2, 2));
        }

        [Fact]
        public void TestDividir()
        {
            Assert.Equal(2, _calculadora.Dividir(4, 2));
            Assert.Equal(5, _calculadora.Dividir(10, 2));
            Assert.Throws<DivideByZeroException>(() => _calculadora.Dividir(5, 0));
        }

        [Fact]
        public void TestEsPar()
        {
            Assert.True(_calculadora.EsPar(4));
            Assert.False(_calculadora.EsPar(3));
            Assert.True(_calculadora.EsPar(0));
        }
    }
}
