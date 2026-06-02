// See https://aka.ms/new-console-template for more information
using orokles;

Console.WriteLine("Hello, World!");

Dog kutyu = new Dog() { name = "Buksi", age = 10, breed = "Németjuhász" };
kutyu.Kiirat();
Auto auto = new Auto { brand = "BMW", speed = 200, DoorNumber = 4 };
Console.WriteLine(auto.SpeedingFine());
Teacher tan = new Teacher("Dencsi", 300000, "Matek");
tan.RaiseSalary(100000);
Console.WriteLine(tan.GetSalary());
Console.WriteLine(tan.Introduction());
Focista focista = new Focista("Vndel", 21, 211, 21);
Console.WriteLine(focista.GetPontszam);

