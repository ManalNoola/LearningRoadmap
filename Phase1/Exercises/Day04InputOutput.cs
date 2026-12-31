internal class Day04InputOutput
{
	public static void Run()
	{


		Console.Write("PatientName :");
		string? patientName = Console.ReadLine();
		Console.Write("Age :");

		string? strAge = Console.ReadLine();
		if (!int.TryParse(strAge, out int age))
		{
			Console.WriteLine("Invalid age ");
			return;
		}
		Console.Write("Test name   :");
		string? testName = Console.ReadLine();
		Console.Write("Result :");

		string? strResult = Console.ReadLine();
		if (!decimal.TryParse(strResult, out decimal result))
		{
			Console.WriteLine("Invalid Result ");
			return;
		}


		Console.WriteLine("=============================Patient Info.=============================");

		Console.WriteLine($"PatientName  : {patientName}");
		Console.WriteLine($"Test Name    : {testName}");
		Console.WriteLine($"Age          : {age}");
		Console.WriteLine($"Result       : {result:F2}");
		Console.WriteLine($"RegisterTime : {DateTime.Now:yyyy-MM--dd HH:mm}");
	}
}

