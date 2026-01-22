 // using ExceptionTask.Models;
 //
 // Human human = new Human();
 // human.Name = "John";
 // human.Surname = "Doe";
 //
 //
 // try
 // {
 //     human.Age = -7;
 //     Console.WriteLine($"{human.Name} is {human.Age}");
 // }
 //
 // catch (Exception ex)
 // {
 //     Console.WriteLine(ex.Message);
 // }

 using System.Globalization;
 using ExceptionTask.Models;

 MyList<string> names = new MyList<string>();
 names.Add("John");
 names.Add("Jane");
 names.Add("David");
 names.Remove("John");
 names.Clear();

 Console.WriteLine(names.Contains("David"));


 
 foreach (var item in names.numbers)
 {
     Console.WriteLine(item);
 }