using Phase1.Exercises;

Console.WriteLine("=== Phase 1 · Week 1 ===");
Console.WriteLine("1) Day01Basics");
Console.Write("Choose: ");

string? choice = Console.ReadLine();

switch (choice)
{
	case "1":
		Day01Basics.Run();
		break;
	default:
		Console.WriteLine("Unknown choice");
		break;
}
