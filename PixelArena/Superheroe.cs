using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Superheroe:personajes
    {
        protected string poder;

        public Superheroe(string nombre, int vida, string ataque, string tipoPersonalidad, string poder) : base(nombre, vida, ataque, tipoPersonalidad)
        {
            this.poder = poder;
            Console.WriteLine("nace un superheroe!");
        }
        public void SetPoder(string poder)
        {
            this.poder = poder;
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Poder: {poder}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre}  ataca con {poder}");
        }
        public override string ToString()
        {
            return base.ToString() + $"  Poder: {poder}";
        }
    }
}
