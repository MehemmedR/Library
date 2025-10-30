using Models;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee("Aysel", true, 500);
            Employee emp2 = new Employee("Elvin", false, 600);

            Assistant assistant = new Assistant();

            assistant.GetFeedback(emp1);
            assistant.GetFeedback(emp2);

            Console.WriteLine(emp1);
            Console.WriteLine(emp2);
        }
    }
}
