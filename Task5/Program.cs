using System;

class Employee
{
   
    public string EmployeeName;
    public decimal BasicSalary;
    public decimal HRA, DA, GrossPay, Tax, NetPay;
    public Employee(string name, decimal basicSalary)
    {
        EmployeeName = name;
        BasicSalary = basicSalary;
    }

    public void CalculateNetPay()
    {
        HRA = BasicSalary * 0.15m; 
        DA = BasicSalary * 0.10m; 
        GrossPay = BasicSalary + HRA + DA;
        Tax = GrossPay * 0.08m; 
        NetPay = GrossPay - Tax;
    }

    public void Display()
    {
        Console.WriteLine("----- Employee Salary Details -----");
        Console.WriteLine("Employee Name : " + EmployeeName);
        Console.WriteLine("Basic Salary : " + BasicSalary);
        Console.WriteLine("HRA (15%) : " + HRA);
        Console.WriteLine("DA (10%) : " + DA);
        Console.WriteLine("Gross Pay : " + GrossPay);
        Console.WriteLine("Tax (8%) : " + Tax);
        Console.WriteLine("Net Pay : " + NetPay);
    }
}

class Program
{
    static void Main()
    {
  
        Employee emp = new Employee("Lokii", 50000);
        emp.CalculateNetPay();
        emp.Display();
    }
}