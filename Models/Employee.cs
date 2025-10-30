namespace Models
{
    public class Employee
    {
        public string Name { get; set; }
        public bool IsSuccessfull { get; set; }
        public int Salary { get; internal set; }

        public Employee(string name, bool isSuccessfull, int salary)
        {
            Name = name;
            IsSuccessfull = isSuccessfull;
            Salary = salary;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Success: {IsSuccessfull}, Salary: {Salary}";
        }
    }
}
