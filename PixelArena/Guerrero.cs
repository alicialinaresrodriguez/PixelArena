using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Guerrero : personajes
    {
        protected string arma;
        public void SetArma(string arma)
        {
            this.arma = arma;
        }
        public Guerrero(string nombre, int vida, string ataque, string tipoPersonalidad, string arma) : base(nombre, vida, ataque, tipoPersonalidad)
        {
            this.arma = arma;
            Console.WriteLine("nace un guerrero!");
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Arma: {arma}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre} el guerrero pega fuerte");
        }
        public override string ToString()
        {
            return base.ToString() + $"  Arma: {arma}";
        }

    }
}
