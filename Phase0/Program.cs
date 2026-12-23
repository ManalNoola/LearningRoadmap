Console.WriteLine("=== Phase 0 Exercises ===");
Console.WriteLine("1) HelloLab");
Console.WriteLine("2) LabInfo");
Console.Write("Choose: ");

string? choice = Console.ReadLine();

switch (choice)
{
	case "1":
		HelloLab.Run();
		break;
	case "2":
		LabInfo.Run();
		break;
	default:
		Console.WriteLine("Unknown choice");
		break;
}