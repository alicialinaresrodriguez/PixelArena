using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class Mago : personajes
    {
        protected int mana;
        public void SetMana(int mana)
        {
            this.mana = mana;
        }
        public Mago(string nombre, int vida, string ataque, string tipoPersonalidad, int mana) : base(nombre, vida, ataque, tipoPersonalidad)
        {
            this.mana = mana;
            Console.WriteLine("nace un mago!");
        }
        public override void MostrarFicha()
        {
            base.MostrarFicha();
            Console.WriteLine($"Mana: {mana}");
        }
        public override void Atacar()
        {
            Console.WriteLine($"{nombre}  el mago ataca con magia y gasta mana");
            mana--;
        }

        public override string ToString()
        {
            return base.ToString() + $"  Mana: {mana}";
        }
    }
}
