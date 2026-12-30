namespace PixelArena
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*personajes p1 = new personajes("Conrado lo Demasiado", 3, "patada", "exagerado");
            personajes p2 = new personajes("Hola", 90, "rayo laser", "normal");
            personajes p3 = new personajes("Adiós", 30, "espada", "malhumorado");*/

            Guerrero g1 = new Guerrero("pablo", 100, "martillazo", "valiente", "martillo");
            Mago m1 = new Mago("joel", 80, "hechizo", "tranquilo", 50);
            Superheroe s1 = new Superheroe("jorge", 150, "vuelo", "serio", "laser");

            g1.MostrarFicha();
            g1.Atacar();
            m1.MostrarFicha();
            m1.Atacar();
            s1.MostrarFicha();
            s1.Atacar();


            /*if (p1 is Guerrero)
            {
                Console.WriteLine("ataque crítico!");
            }
            else if (p1 is Mago)
            {
                Console.WriteLine("el mago ataca con magia y se protege");
            }
            else if (p1 is Superheroe)
            {
                Console.WriteLine("el superhéroe utiliza su poder");
            }
            else
            {
                Console.WriteLine("ataque normal");
            }*/
        }
    }
}
