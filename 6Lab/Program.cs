using System;
using System.Collections.Generic;
using System.Linq;

namespace _6Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n=== СИСТЕМА СОТРУДНИКОВ ===");

                if (employees.Count > 0)
                {
                    Console.WriteLine("\nСписок сотрудников:");
                    foreach (var e in employees)
                    {
                        Console.WriteLine($"\nID: {e.Id} | {e.GetInfo()} | ЗП: {e.CalculateSalary():F2} руб.");
                    }
                }
                else
                {
                    Console.WriteLine("\nСписок сотрудников пуст.");
                }

                Console.WriteLine("\n1. Добавить сотрудника");
                Console.WriteLine("2. Удалить сотрудника по ID");
                Console.WriteLine("3. Добавить знание английского");
                Console.WriteLine("4. Добавить ученую степень");
                Console.WriteLine("5. Перевести в Газпромбанк");
                Console.WriteLine("6. Перевести в Сбербанк");
                Console.WriteLine("0. Выход");
                Console.Write("Выбери действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите имя: ");
                        string name = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Ошибка: Имя не может быть пустым!"); break; }

                        double salary;
                        while (true)
                        {
                            Console.Write("Введите базовую зарплату: ");
                            if (double.TryParse(Console.ReadLine(), out salary) && salary > 0) break;
                            Console.WriteLine("Ошибка: Введите число больше нуля!");
                        }

                        Console.Write("Выберите банк (1 - Сбербанк, 2 - Газпромбанк): ");
                        string bankChoice = Console.ReadLine();
                        IBankService bank;
                        if (bankChoice == "2") bank = new Gazprombank();
                        else bank = new Sberbank();

                        Console.WriteLine("Выберите должность (1 - Инженер, 2 - Менеджер, 3 - Ученый): ");
                        string roleChoice = Console.ReadLine();

                        Employee newEmp;
                        if (roleChoice == "2") newEmp = new Manager(name, salary, bank);
                        else if (roleChoice == "3") newEmp = new Scientist(name, salary, bank);
                        else newEmp = new Engineer(name, salary, bank);

                        employees.Add(newEmp);
                        Console.WriteLine($"\nСотрудник {name} добавлен (ID: {newEmp.Id})!");
                        break;

                    case "2":
                        Console.Write("Введите ID сотрудника для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            var toRemove = employees.FirstOrDefault(e => e.Id == deleteId);
                            if (toRemove != null)
                            {
                                employees.Remove(toRemove);
                                RenumberIds(employees); 
                                Console.WriteLine("Сотрудник удален. ID обновлены.");
                            }
                            else Console.WriteLine("Сотрудник с таким ID не найден.");
                        }
                        else Console.WriteLine("Ошибка: ID должен быть числом.");
                        break;

                    case "3":
                        var engEmp = GetEmployeeById(employees);
                        if (engEmp == null) break;

                        Console.Write("Введите название сертификата: ");
                        string exam = Console.ReadLine();

                        int year;
                        while (true)
                        {
                            Console.Write("Введите год получения: ");
                            if (int.TryParse(Console.ReadLine(), out year) && year > 1900 && year <= 2100) break;
                            Console.WriteLine("Ошибка: Введите реальный год!");
                        }

                        var wrappedEng = new IntermediateEnglish(engEmp, exam, year);
                        ReplaceEmployee(employees, engEmp, wrappedEng);
                        Console.WriteLine("\nДобавлен английский!");
                        break;

                    case "4":
                        var degEmp = GetEmployeeById(employees);
                        if (degEmp == null) break;

                        Console.Write("Введите тему диссертации: ");
                        string title = Console.ReadLine();

                        Console.Write("Введите область науки: ");
                        string area = Console.ReadLine();

                        int degreeYear;
                        while (true)
                        {
                            Console.Write("Введите год защиты: ");
                            if (int.TryParse(Console.ReadLine(), out degreeYear) && degreeYear > 1900 && degreeYear <= 2100) break;
                            Console.WriteLine("Ошибка: Введите реальный год!");
                        }

                        var wrappedDeg = new AcademicDegree(degEmp, title, area, degreeYear);
                        ReplaceEmployee(employees, degEmp, wrappedDeg);
                        Console.WriteLine("\nДобавлена ученая степень!");
                        break;

                    case "5":
                        var bankEmp = GetEmployeeById(employees);
                        if (bankEmp == null) break;

                        if (bankEmp.BankService is Gazprombank)
                        {
                            Console.WriteLine("Ошибка: Сотрудник уже в Газпромбанке!");
                            break;
                        }

                        bankEmp.BankService = new Gazprombank();
                        Console.WriteLine("\nСотрудник переведен в Газпромбанк!");
                        break;

                    case "6":
                        var bankEmpty = GetEmployeeById(employees);
                        if (bankEmpty == null) break;

                        if (bankEmpty.BankService is Sberbank)
                        {
                            Console.WriteLine("Ошибка: Сотрудник уже в Сбербанке!");
                            break;
                        }

                        bankEmpty.BankService = new Sberbank();
                        Console.WriteLine("\nСотрудник переведен в Сбербанк!");
                        break;


                    case "0":
                        return;
                }
                Console.WriteLine("\nНажми Enter для продолжения...");
                Console.ReadLine();
            }
        }

        static void RenumberIds(List<Employee> employees)
        {
            for (int i = 0; i < employees.Count; i++)
            {
                employees[i].Id = i + 1;
            }
            Employee._nextId = employees.Count + 1; 
        }

        static Employee GetEmployeeById(List<Employee> employees)
        {
            Console.Write("Введите ID сотрудника: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var emp = employees.FirstOrDefault(e => e.Id == id);
                if (emp != null) return emp;
                Console.WriteLine("Сотрудник с таким ID не найден.");
                return null;
            }
            Console.WriteLine("Ошибка: ID должен быть числом.");
            return null;
        }

        static void ReplaceEmployee(List<Employee> employees, Employee oldEmp, Employee newEmp)
        {
            int index = employees.IndexOf(oldEmp);
            if (index != -1)
            {
                employees[index] = newEmp;
            }
        }
    }
}