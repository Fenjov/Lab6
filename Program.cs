using System;
using System.Collections.Generic;

namespace OOPApp
{
    public interface IRefuelable
    {
        void Refill();
    }

    public abstract class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }

        public Vehicle(string brand, int speed)
        {
            Brand = brand;
            Speed = speed;
        }

        public abstract void Move();
    }

    public class Car : Vehicle, IRefuelable
    {
        public Car(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Автомобіль {Brand} їде по трасі зі швидкістю {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"   -> Автомобіль {Brand} заправляється бензином.");
        }
    }

    public class Bicycle : Vehicle
    {
        public Bicycle(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Велосипед {Brand} рухається по велодоріжці зі швидкістю {Speed} км/год.");
        }
    }

    public class Airplane : Vehicle, IRefuelable
    {
        public Airplane(string brand, int speed) : base(brand, speed) { }

        public override void Move()
        {
            Console.WriteLine($"Літак {Brand} летить у небі зі швидкістю {Speed} км/год.");
        }

        public void Refill()
        {
            Console.WriteLine($"   -> Літак {Brand} заправляється авіаційним паливом.");
        }
    }

    public abstract class Employee
    {
        public string Name { get; set; }
        public decimal BaseSalary { get; set; }

        public Employee(string name, decimal baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public abstract decimal CalculateSalary();
    }

    public class Manager : Employee
    {
        public decimal ManagementBonus { get; set; }

        public Manager(string name, decimal baseSalary, decimal managementBonus) : base(name, baseSalary)
        {
            ManagementBonus = managementBonus;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + ManagementBonus;
        }
    }

    public class Developer : Employee
    {
        public decimal ProjectBonus { get; set; }

        public Developer(string name, decimal baseSalary, decimal projectBonus) : base(name, baseSalary)
        {
            ProjectBonus = projectBonus;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + ProjectBonus;
        }
    }

    public class Intern : Employee
    {
        public Intern(string name, decimal baseSalary) : base(name, baseSalary) { }

        public override decimal CalculateSalary()
        {
            return BaseSalary;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Vehicle> vehicles = new List<Vehicle>
            {
                new Car("Toyota", 120),
                new Bicycle("Kellys", 25),
                new Airplane("Boeing", 850)
            };

            Console.WriteLine("--- Демонстрація поліморфізму: Транспорт ---\n");

            foreach (var vehicle in vehicles)
            {
                vehicle.Move();

                if (vehicle is IRefuelable refuelableVehicle)
                {
                    refuelableVehicle.Refill();
                }

                Console.WriteLine();
            }

            List<Employee> employees = new List<Employee>
            {
                new Manager("Олена", 20000m, 5000m),
                new Developer("Іван", 25000m, 3000m),
                new Intern("Антон", 8000m)
            };

            Console.WriteLine("--- Демонстрація поліморфізму: Співробітники ---\n");

            foreach (var employee in employees)
            {
                decimal totalSalary = employee.CalculateSalary();
                Console.WriteLine($"Співробітник: {employee.Name}, Посада: {employee.GetType().Name}, До виплати: {totalSalary} грн");
            }

            Console.WriteLine();
        }
    }
}