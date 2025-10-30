namespace Models
{
    public class Assistant : Manager
    {
        public void GetFeedback(Employee employee)
        {
            if (employee.IsSuccessfull)
            {
                GetPromotion(employee);
                Console.WriteLine($"{employee.Name} mükafat aldı! Yeni maaş: {employee.Salary}");
            }
            else
            {
                Console.WriteLine($"{employee.Name} hələ uğurlu deyil. Maaş dəyişməz qaldı.");
            }
        }
    }
}
