using System;
using System.Collections.Generic;
using System.Text;

namespace PixelArena
{
    internal class personajes
    {
        protected string nombre;
        protected int vida;
        protected string ataque;
        protected string tipoPersonalidad;
        static int nPersonajes=0;

        public personajes(string nombre, int vida, string ataque, string tipoPersonalidad)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.ataque = ataque;
            this.tipoPersonalidad = tipoPersonalidad;
            nPersonajes++;
        }

        public personajes() : this("desconocido", 0, "patada", "normal")
        {
        }
        public string GetNombre()
        {
            return nombre;
        }
        public void SetNombre(string nombre)
        {
            this.nombre=nombre;
        }
        public int Vida
        {
            get { return vida; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    vida = value;
                }
            }
        }
        public string Estado
        {
            get
            {
                string estadoString;
                if (vida >= 70)
                {
                    estadoString= "sanado";
                }
                else if (vida >= 30)
                {
                    estadoString= "herido";
                }
                else
                {
                    estadoString = "al borde de la muerte";
                }
                return estadoString;
            }
        }
        public string GetAtaque()
        {
            return ataque;
        }
        public void SetAtaque(string ataque)
        {
            this.ataque = ataque;
        }

        public string GetTipoPersonalidad()
        {
            return tipoPersonalidad;
        }

        public void SetTipoPersonalidad(string tipoPersonalidad)
        {
            this.tipoPersonalidad = tipoPersonalidad;
        }
        public virtual void MostrarFicha()
        {
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Vida: {vida}");
            Console.WriteLine($"Ataque: {ataque}");
            Console.WriteLine($"Personalidad: {tipoPersonalidad}");
        }
        public virtual void Atacar()
        {
            Console.WriteLine($"{nombre} ataca!");
        }
        public override string ToString()
        {
            return $"{nombre} Vida: {vida} - Estado: {Estado}";
        }
    }
}
