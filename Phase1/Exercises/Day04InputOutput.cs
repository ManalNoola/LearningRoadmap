internal class Day04InputOutput
{
	internal static void Run()
	{


		Console.WriteLine("PatientName :");
		string patientName = Console.ReadLine();
		Console.WriteLine("Age :");

		string strAge = Console.ReadLine();
		if (!int.TryParse(strAge, out int age))
		{ Console.WriteLine("Invalid age "); }
		Console.WriteLine("Result :");

		string strResult = Console.ReadLine();
		if (!decimal.TryParse(strResult, out decimal result))
		{ Console.WriteLine("Invalid Result "); }


		Console.WriteLine("=============================Patient Info.=============================");

		Console.WriteLine($"PatientName  : {patientName}");
		Console.WriteLine($"Age          : {age}");
		Console.WriteLine($"Result       : {result:F2}");
		Console.WriteLine($"RegisterTime : {DateTime.Now:yyyy0MM--dd HH:mm}");
	}
}

