//int attendance = 78;
// if (attendance>=75)
// {
//     Console.WriteLine("Eligible for exam");
// }
// else
// {
//     Console.WriteLine("Attendance shortage");
// }

// string status = (attendance >= 75)?"Pass":"Detained";
// Console.WriteLine("you are" + status);

// string interpolation
// var name = "shreya";
// Console.WriteLine($"Hello {name}");

//for
// for(int i=1 ; i<=3 ; i++)
// {
//     Console.WriteLine($"Attempt{i}");
// }

//while
//  var battery = -10;
//  while(battery > 0)
//  {
//      Console.WriteLine($"your battery percentage is {battery}");
//      battery--;
//  }

//foreach
// string[] squads = {"quantum compilers" , "stark stack" , "binary marvels" , "vibranium core"};
// foreach (string squad in squads)
// {
//     Console.WriteLine(squad);

// }

//console i/o
// Console.Write("Enter your name:");
// string? name = Console.ReadLine();
// Console.Write("Enter your birth year:");
// int.TryParse(Console.ReadLine(), out int birthYear);

// //string interpolation($"")
// Console.WriteLine($"hi {name}, you are roughly {2026 - birthYear} years old.");

//#:property PublishAot=false

var attempt = 3;
start:
Console.WriteLine("Enter Your Name:");
string? name = Console.ReadLine();
if(string.IsNullOrEmpty(name))
{
    attempt--;
    if(attempt == 0)
    {
        goto attemptCompleted;
    } 
    else
    {
        Console.WriteLine($"You have {attempt} attempt remain.");
    }
    goto start;
}

year:
Console.Write("Enter your birth year(yyyy): ");
int.TryParse(Console.ReadLine(), out int birthYear);
//Interpolation
Console.WriteLine($"hey {name}, you are roughlyu {DateTime.Now.Year - birthYear} years old.");
attemptCompleted:
Console.WriteLine($"Your all attempts are over. Please try after some time. thank you.");