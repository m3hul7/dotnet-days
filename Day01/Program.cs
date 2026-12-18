
using System;

class Program
{
    static void Main(string[] args)
    {
        // Get employee details
        Console.Write("Enter employee name: ");
        string employeeName = Console.ReadLine() ?? "";

        Console.Write("Enter monthly salary: ");
        decimal monthlySalary = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Enter years of experience: ");
        int experience = Convert.ToInt32(Console.ReadLine());

        // Calculate bonus percentage
        decimal bonusPercentage;

        if (experience < 1)
        {
            bonusPercentage = 0;
        }
        else if (experience <= 3)
        {
            bonusPercentage = 5;
        }
        else
        {
            bonusPercentage = 10;
        }

        // Calculate salary
        decimal annualSalary = monthlySalary * 12;

        decimal bonusAmount = annualSalary * bonusPercentage / 100;

        decimal totalAnnualSalary = annualSalary + bonusAmount;

        // Display result
        Console.WriteLine("\n------ Employee Salary Details ------");
        Console.WriteLine($"Employee Name: {employeeName}");
        Console.WriteLine($"Monthly Salary: {monthlySalary:C}");
        Console.WriteLine($"Experience: {experience} years");
        Console.WriteLine($"Bonus Percentage: {bonusPercentage}%");
        Console.WriteLine($"Annual Salary: {annualSalary:C}");
        Console.WriteLine($"Bonus Amount: {bonusAmount:C}");
        Console.WriteLine($"Total Annual Salary: {totalAnnualSalary:C}");
    }
}
