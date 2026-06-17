using OL_HW;

class Program
{
    static void Main(string[] args)
    {

        //////////////////// task 1 
        string word = "Education";


        Console.WriteLine("Vowels Count: " + word.CountVowels());


        ///////////// task 2 

        Student student = new Student();

        student.Name = "Levan";

        student.Age = 18;

        student.Display();


        //////////////task 3 

        Console.Write("Enter Temperature: ");


        double temp;

        while (!double.TryParse(Console.ReadLine(), out temp))
        {
            Console.WriteLine("Please Enter a Valid Number: ");
        }

        Console.WriteLine("Enter C Or F: ");

        string Choice = Console.ReadLine().ToUpper();

        if (Choice == "C")
        {

            Console.WriteLine($"Fahrenhet: {TemperatureConverter.CelsiusToFahrenheit(temp)}");
        }
        else if (Choice == "F") {

            Console.WriteLine($"celsius: {TemperatureConverter.FahrenheitToCelsius(temp)}");        
        } else
        {
            Console.WriteLine("Please enter only C or F");
        }

    }
}
