using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading.Tasks;
namespace LabAct1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LABITORIA_ASH
  
            //User must input 3 noun and 3 adjectives

            Console.Write(" Enter 1st Noun:");
            String noun1 = Console.ReadLine();
            Console.Write(" Enter 2nd Noun:");
            String noun2 = Console.ReadLine();
            Console.Write(" Enter 3rd Noun:");
            String noun3 = Console.ReadLine();

            /////////////////////////////////////////

            Console.Write(" Enter 1st Adjective:");
            String adj1 = Console.ReadLine();
            Console.Write(" Enter 2nd Adjective:");
            String adj2 = Console.ReadLine();
            Console.Write(" Enter 3rd Adjective:");
            String adj3 = Console.ReadLine();

            ///////////////////////////////////////

            //User must input a song/Poem
            Console.WriteLine("\n******** POEM ********");
            Console.WriteLine("The night sky whispers low,");
            Console.WriteLine("Ugly Stars like lanterns start to glow,");
            Console.WriteLine("Dreams are carried on the breeze,");
            Console.WriteLine("Dancing softly through the trees,");
            Console.WriteLine("Moonlight paints the world in white,");
            Console.WriteLine("Guiding hearts throughout the night,");
            Console.WriteLine("Till the morning sun appears,");
            Console.WriteLine("Chasing shadows, drying tears.");


            /////////////////////////////////////////////

            //Replace the words in the song with the users words and adjectives


            // New Poem with replacements
            Console.WriteLine("\n******** NEW POEM ********");
            Console.WriteLine("The {0} sky whispers low,", noun1);
            Console.WriteLine("{0} Stars like lanterns start to glow {1},", adj1, noun2);
            Console.WriteLine("{0} Dreams are carried on the {1},", noun3, noun1);
            Console.WriteLine("Dancing {0} through the {1},", adj2, noun2);
            Console.WriteLine("Moonlight paints the {0} in {1},", noun3, adj3);
            Console.WriteLine("Guiding {0} throughout the {1},", noun1, adj1);
            Console.WriteLine("Till the {0} {1} appears,", adj3, noun2);
            Console.WriteLine("Chasing {0}, drying {1}.", noun1, noun3);
        }
    }
}
