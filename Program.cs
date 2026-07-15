//Task2
// System.Console.WriteLine("Text:");
// var text = Console.ReadLine();
// System.Console.WriteLine("Likes:");
// var like= Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Comments:");
// var comment = Console.ReadLine();

// var post = new Post()
// {
//     Text = text,
//     Likes = like,
// };
// post.AddLikes();
// post.AddComments("Great!");
// post.AddComments("Super!");
// post.SetPost("It is post!");
// var info = post.GetInfo();
// System.Console.WriteLine(text);
// System.Console.WriteLine(like);
// System.Console.WriteLine(comment);
// System.Console.WriteLine(info);

//Task3
// System.Console.WriteLine("Name:");
// var name = Console.ReadLine();
// System.Console.WriteLine("Number:");
// var number = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Position:");
// var position = Console.ReadLine();
// System.Console.WriteLine("Team:");
// var team = Console.ReadLine();

// var player = new Player()
// {
//     Name = name,
//     Number = number,
//     Position = position,
//     Team = team
// };


// var info = player.GetInfo();
// System.Console.WriteLine(info);
// player.ScoreGoal();
// player.AssistGoal("Neymar");

// task4
// System.Console.WriteLine("Enter your FirstName: ");
// var first = Console.ReadLine();
// System.Console.WriteLine("Enter your LastName: ");
// var last = Console.ReadLine();
// System.Console.WriteLine("Enter your Age; ");
// var age = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Enter your Position: ");
// var position = Console.ReadLine();
// System.Console.WriteLine("Enter your Salary: ");
// var salary = Convert.ToInt32(Console.ReadLine());

// var employee = new Employee()
// {
//     FirstName = first,
//     LastName = last,
//     Age = age,
//     Position = position,
//     Salary = salary
// };

// var info = employee.GetInfo();
// System.Console.WriteLine(info);
// employee.SetSalary(5000);
// Console.Write("Set a new Salary: ");
// float newSalary = float.Parse(Console.ReadLine());
// employee.SetSalary(newSalary);

// System.Console.WriteLine("Enter your FirstName: ");
// var first = Console.ReadLine();
// System.Console.WriteLine("Enter your LastName: ");
// var last = Console.ReadLine();
// System.Console.WriteLine("Enter your Age; ");
// var age = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Enter your Address: ");
// var address = Console.ReadLine();
// var person = new Person()
// {
//     FirstName = first,
//     LastName = last,
//     Age = age,
//     Address = address
// };
// System.Console.WriteLine();
// System.Console.WriteLine($"My name is {person.GetFullName()}");
// System.Console.WriteLine($"My burth year is {person.GetBirthYear()}");

// System.Console.WriteLine("Width:");
// var width = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Height:");
// var height = Convert.ToInt32(Console.ReadLine());

// var restangle = new Restangle()
// {
//     Width = width,
//     Height = height
// };
// System.Console.WriteLine();
// System.Console.WriteLine($"Area: {restangle.Area()}");


// Student[] students = new Student[5]
// {
//     new Student { Name = "Shahrom Sharipov", GradeLevel = 9, Scores = new int[] { 80, 80, 80 } },
//     new Student { Name = "Abdulloh Abdulloev", GradeLevel = 10, Scores = new int[] { 75, 75, 75 } },
//     new Student { Name = "Nurullo Sulaymonov", GradeLevel = 11, Scores = new int[] { 95, 95, 95 } },
//     new Student { Name = "Alijoni Zabiri", GradeLevel = 12, Scores = new int[] { 90, 90, 90 } },
//     new Student { Name = "Olimjon Tojiev", GradeLevel = 9, Scores = new int[] { 85, 85, 85 } }
// };
// for (int i = 0; i < students.Length; i++)
// {
//     if (students[i].GetAverage() > 90)
//     {
//         System.Console.WriteLine(students[i].Name, "Your mark is good!");
//     }
//     else if (students[i].GetAverage() > 80)
//     {
//         System.Console.WriteLine(students[i].Name, "Your mark is normal!");
//     }
//     else
//     {
//         System.Console.WriteLine(students[i].Name, "Your mark is bad!");
//     }
//  }


