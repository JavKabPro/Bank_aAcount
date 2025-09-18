using Practice.Encapsulation.Core;

var cuenta1 = new BankAccount("12345", 1000, "Juan");
Console.WriteLine(cuenta1);

var ahorro1 = new SavingsAccount("54321", 2000, "María", 0.02m);
ahorro1.ApplyMonthlyInterest();
Console.WriteLine(ahorro1);

var cuenta2 = new BankAccount("987654", 2000, "Jjosé");
Console.WriteLine(cuenta2);

var ahorro2 = new SavingsAccount("32145", 2800, "Lina", 0.02m);
ahorro2.ApplyMonthlyInterest();
Console.WriteLine(ahorro2);