using ExerciseClass;

namespace ExerciseConsole
{
    public class Program
    {
        static void Main(string[] args)
        {
            Exercise exercise1 = new Exercise("Hector", "Bench Press", 7, 4);
            Console.WriteLine(exercise1.ToString());
            Console.ReadLine();
        }
    }
}
