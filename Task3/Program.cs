class Program
{
    static void Main(string[] args)
    {
        // ===== Method Overloading Demo =====
        Printer p = new Printer();
        p.Print("Hello World");
        p.Print(123);
        p.Print("Repeated Message", 3);

        Console.WriteLine("\n=== Teacher Inheritance Demo ===");

        // Nepali teacher object
        NepaliTeacher npTeacher = new NepaliTeacher();
        npTeacher.Name = "Mr. Hari";
        Console.WriteLine("Name: " + npTeacher.Name);
        npTeacher.Teaching();
        npTeacher.SalaryInfo();

        Console.WriteLine();

        // English teacher object
        EnglishTeacher enTeacher = new EnglishTeacher();
        enTeacher.Name = "Mrs. Lisa";
        Console.WriteLine("Name: " + enTeacher.Name);
        enTeacher.Teaching();  // uses base class method
        enTeacher.SalaryInfo();

        Console.ReadLine();
    }
}
