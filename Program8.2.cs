using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Pract8._2
{
    public class Program
    {
        delegate string ColorNumber(int number);

        static string[] ColorNames =
       {
            "Red", "Orange", "Yellow", "Green", "Blue", "Dark blue", "Purple"
        };

        static string[] ColorRGB =
        {
            
           "#FF0000", "#FFA500", "#FFFF00", "#00FFFF","dcffff" ,"#4169E1", "#7F00FF"
        };

        static string GetColorInfo(int number)
        {
            int index = number - 1;

            if (index < 0 || index >= ColorNames.Length)
                return "";

            Console.WriteLine($"Method for {ColorNames[index]}");

            return $"Сolour name - {ColorNames[index]}. RGB code: {ColorRGB[index]}";
        }

        // Нижче приклад для декількох викликів делігатів, щоб виконати пункт в задачі. Я вирішила інакше зробити,
        // бо кожен метод вручну писати це довго та не економно по ресурсам.

        // Окремі методи для делегатів (можна використовувати універсальний GetColorInfo)
        /*static string Red(int number) => number == 1 ? GetColorInfo(1) : "";
        static string Yellow(int number) => number == 3 ? GetColorInfo(3) : "";
        static string Purple(int number) => number == 6 ? GetColorInfo(6) : "";*/
        static void Main(string[] args)
        {
            //приклад того як реалізується групове перетворення методів для їх виклику
            /*ColorNumber colors = Red;
            colors += Yellow;
            colors += Purple;*/

            /*foreach (ColorNumber colorMethod in colors.GetInvocationList())
            {
                string result = colorMethod(1); 
                if (!string.IsNullOrEmpty(result))
                    Console.WriteLine(result);
            }*/


            Console.Write("Enter the colour number (1–7): ");
            if (!int.TryParse(Console.ReadLine(), out int color) || color < 1 || color > 7)
            {
                Console.WriteLine("Incorrect entry.");
                return;
            }

            ColorNumber del = GetColorInfo;
            string result = del(color);
            Console.WriteLine(result);

        }
    }
}
