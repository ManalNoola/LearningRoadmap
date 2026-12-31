
using Phase1.Exercises;

Console.WriteLine("=== Phase 1 · Week 1 ===");
Console.WriteLine("1) Day01Basics");
Console.WriteLine("2) Day02Variables");
Console.WriteLine("3) Day03Operators");
Console.WriteLine("4) Day04InputOutput");
Console.WriteLine("5) Day05ResultEntry");
Console.WriteLine("6) Day06IfElse");
Console.WriteLine("7) Day07Switch");
Console.WriteLine("8) Day08ForLoop");
Console.Write("Choose: ");

string? choice = Console.ReadLine();

switch (choice)
{
	case "1":
		Day01Basics.Run();
		break;
	case "2":
		Day02Variables.Run();
		break;
	case "3":
		Day03Operators.Run();
		break;
	case "4":
		Day04InputOutput.Run();
		break;
	case "5":
		Day05ResultEntry.Run();
		break;
	case "6":
		Day06IfElse.Run();
		break;

	case "7":
		Day07Switch.Run();
		break;
	case "8":
		Day08ForLoop.Run();
		break;

	default:
		Console.WriteLine("Unknown choice");
		break;
}
