// // string name = "Bowser";

// int test = 5 / 2;

// Console.WriteLine(test);

// int hitpoints = 100 + 50 * 2;

// hitpoints = hitpoints + 100;
// hitpoints -= 150;

// Console.WriteLine(hitpoints);
// if (hitpoints < 200)
// {
//     Console.WriteLine("skadad");
// }

// Console.ReadLine();


using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

int points = 0;
Console.WriteLine("Hello! this is are you smarter than a 6th grader? and im your host steven hawkings!");
Console.WriteLine("Tell us your name contestant");
string name = Console.ReadLine();
Console.WriteLine($"In todays episode we are joined by {name}. Lets give him a warm welcome!");
Console.ReadLine();
Console.WriteLine("Now that we know who you are lets go onto the first question. Who painted the Starry night");
Console.WriteLine("Is it A. Claude monet B. Salvador dali or is it C. Vincent van gogh ");
string answer = Console.ReadLine().ToLower();


if (answer == "c")
{
    Console.WriteLine($"COOOONGRATULATIIONS {name} that is correct well done");
    Console.WriteLine("That gives you 10 points");
    points += 10;
}
else if (answer != "c")
{
    Console.WriteLine($"{name} you IMBECILE that is incorrect");
    Console.WriteLine("Because of your idiotic answer you lose 10 points");
    points -= 10;
}

Console.WriteLine($"Your now at {points} points");
Console.WriteLine("Now time for the second question.");
Console.ReadLine();
Console.WriteLine($"{name} Who wrote für elise");
Console.WriteLine("Is it A) Eren Yeager B) Wolfgang Mozart or is it C) Ludwig Beethoven");
string answer2 = Console.ReadLine().ToLower();
if (answer2 == "c")
{
    Console.WriteLine($"Congrats {name} that is absolutely correct");
    Console.WriteLine("that gives you another 10 points");
    points += 10;
}
else if (answer2 != "c")
{
    Console.WriteLine("oooooh unfortunate that is incorrect");
    Console.WriteLine("that is another -10");
    points -= 10;
}
Console.WriteLine("Now it's time for the final question");
Console.ReadLine();
Console.WriteLine("if there is a bowl in front of you with 7 apples and you take 4 apples, how many do you have?\n a) 7 b) 4 or is it c) 3");

string answer3 = Console.ReadLine().ToLower();
if (answer3 == "b")
{
    Console.WriteLine("Congratulations that is correct");
    points += 10;
}

else if (answer3 != "b")
{
    Console.WriteLine("That is not the correct answer unfortunatly");
    points -= 10;
}
Console.WriteLine("That was all we had time for today so now lets find out how you did");
Console.ReadLine();
Console.WriteLine($"You ended with {points} points");

if (points <= 10 && points >= -19)
{
    Console.WriteLine("Oh seems like you got a few wrong, better luck next time");
}

else if (points >= 30)
{
    Console.WriteLine($"That is amazing you got every question correct\nThat was all folks here we have your winner {name} good evening and good night");
}

else if (points <= -20)
{
    Console.WriteLine("How did you even manage to fail so hard\nYou sir have to go back to school because you are NOT smarter than a 6th grader");
}
















    Console.ReadLine();