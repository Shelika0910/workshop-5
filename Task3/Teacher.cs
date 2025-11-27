public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    public void SalaryInfo()   // Not overridable (no virtual/override keyword)
    {
        Console.WriteLine("Teacher receives monthly salary.");
    }
}
