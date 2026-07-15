// public class Post
// {
//     public string Text;
//     public int Likes;
//     public List<string> Comments = new List<string>();
//     public void SetPost(string text)
//     {
//         Text = text;
//     }
//     public void AddLikes()
//     {
//         Likes++;
//     }
//     public void AddComments(string comment)
//     {
//         Comments.Add(comment);
//     }
//     public string GetInfo()
//     {
//         string comments = string.Join("\n ", Comments);
//         return $@"
// Text: {Text}
// Likes: {Likes}";
//     }

// }



// class Player
// {
//     public string? Name;
//     public int Number;
//     public string? Position;
//     public string? Team;
//     public void ScoreGoal()
//     {
//         System.Console.WriteLine($"{Name} scored a goal!");

//     }
//     public void AssistGoal(string playerNmae)
//     {
//         System.Console.WriteLine($"{Name} assisted a goal for {playerNmae}!");
//     }
//     public string GetInfo()
//     {
//         return $@"
// Name: {Name}
// Number: {Number}
// Position: {Position}
// Team: {Team}";
//     }
// }

// class Employee
// {
//     public string? FirstName;
//     public string? LastName;
//     public int Age;
//     public string? Position;
//     public decimal Salary;
//     public void SetSalary(float salary)
//     {
//         Salary = (decimal)salary;
//     }
//     public float GetSalary()
//     {
//         return (float)Salary;
//     }
//     public string GetInfo()
//     {
//         return $@"
// FirstNmae: {FirstName}
// LastName: {LastName}
// Age: {Age}
// Position: {Position}
// Salary: {Salary}";
//     }
// }

// //HomeWork
// class Person
// {
//     public string? FirstName;
//     public string? LastName;
//     public int Age;
//     public string? Address;
//     public string GetFullName()
//     {
//         return $"{FirstName} {LastName}";
//     }
//     public int GetBirthYear()
//     {
//         return DateTime.Now.Year - Age;
//     }
// }

// class Restangle
// {
//     public double Width;
//     public double Height;
//     public double Area()
//     {
//         return Width * Height;
//     }
// }

class Student
{
    public string? Name;
    public int GradeLevel;
    public int[] Scores;
    public double GetAverage()
    {
       return Scores.Average();
    }
}

// class Car
// {
//     public string? Make;
//     public string? Model;
//     public int Year;
//     public double Mileage;
//     public double Fuel;
//     public void Drive(double miles)
//     {
//         if (Fuel <= 0)
//         {
//             System.Console.WriteLine("Not enough fuel to drive.");
//             return;
//         }

//         double fuelNeeded = miles / 25; // Assuming 25 miles per gallon
//         if (fuelNeeded > Fuel)
//         {
//             System.Console.WriteLine("Not enough fuel to drive the requested distance.");
//             return;
//         }

//         Mileage += miles;
//         Fuel -= fuelNeeded;
//         System.Console.WriteLine($"Drove {miles} miles. Remaining fuel: {Fuel} gallons.");
//     }
//     public void AddFuel(double gallons)
//     {
//         Fuel += gallons;
//         System.Console.WriteLine($"Added {gallons} gallons of fuel. Total fuel: {Fuel} gallons.");
//     }
    
// }