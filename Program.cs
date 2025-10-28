using System;
using System.Text.Json;

namespace Json_hard1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //🎓 1.Studentregister med JSON
            //Skapa en klass Student med Name och Grade.
            //Låt användaren lägga till studenter i en lista
            //Spara listan till students.json
            //Läs tillbaka och visa alla studenter
            // 💡 Använd try/catch när du läser filen.

            string filePath = "students.json";
            List<Student> students = new List<Student>();

            try
            {
                if (File.Exists(filePath))
                {
                    string jsonFromFile = File.ReadAllText(filePath);
                    students = JsonSerializer.Deserialize<List<Student>>(jsonFromFile);
                    Console.WriteLine("Tidigare studenter laddades in!\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid läsning av fil: {ex.Message}");
            }

            // 🧍‍♂️ Låter användaren lägga till nya studenter
            while (true)
            {
                Console.Write("Ange studentens namn (eller tryck ENTER för att avsluta): ");
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                    break;

                Console.Write("Ange studentens betyg (t.ex. A, B, C): ");
                string grade = Console.ReadLine();

                students.Add(new Student { Name = name, Grade = grade });
                Console.WriteLine("Student tillagd!\n");
            }

            // 💾 Spara listan till JSON-fil
            try
            {
                string jsonToSave = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, jsonToSave);
                Console.WriteLine("\nStudentlistan har sparats till students.json!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sparning: {ex.Message}");
            }

            // 📖 Läs tillbaka och visa alla studenter
            Console.WriteLine("\n Alla studenter i registret:");
            try
            {
                string json = File.ReadAllText(filePath);
                var allStudents = JsonSerializer.Deserialize<List<Student>>(json);

                foreach (var s in allStudents)
                {
                    Console.WriteLine($"Namn: {s.Name}, Betyg: {s.Grade}");
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Filen students.json hittades inte!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid visning: {ex.Message}");
            }
        }

    }
}

