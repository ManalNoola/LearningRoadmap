public static class Day05ResultEntry
{
	public static void Run()
	{
		//Header
		Console.WriteLine("=================================================================");

		Console.WriteLine("                    CITY LAB - GLUCOSE RESULT ENTRY");
		Console.WriteLine("=================================================================");


		Console.Write("PatientName      :");
		string? patientName = Console.ReadLine();
		Console.Write("Age              :");

		string? strAge = Console.ReadLine();
		if (!int.TryParse(strAge, out int age))
		{
			Console.WriteLine("Invalid age ");
			return;
		}
		Console.Write("Glucose (mg/dL)  :");
		string? strResult = Console.ReadLine();
		if (!decimal.TryParse(strResult, out decimal result))
		{
			Console.WriteLine("Invalid Result ");
			return;
		}
		const decimal minRange = 70m;
		const decimal maxRange = 100m;
		const string unit = "mg/dL";



		Console.WriteLine("------------------------------------");

		Console.WriteLine($"Patient    : {patientName} ({age})");
		Console.WriteLine($"Glucose    : {result:F2} {unit}");
		Console.WriteLine($"Range      : {minRange} - {maxRange} {unit}");
		Console.WriteLine($"Noraml     : {result >= minRange && result <= maxRange}");
		Console.WriteLine($"Entered   : {DateTime.Now:yyyy-MM--dd HH:mm}");


	}
}

