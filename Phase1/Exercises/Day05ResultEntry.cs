public static class Day05ResultEntry
{
	public static void Run()
	{
		// Settings (constants)
		const decimal MinGlucose = 70m;
		const decimal MaxGlucose = 100m;
		const decimal CriticalLow = 50m;
		const decimal CriticalHigh = 400m;
		const decimal MgDlToMmolL = 18m;
		const string Unit = "mg/dL";

		// Header
		Console.WriteLine("====================================");
		Console.WriteLine("   CITY LAB - GLUCOSE RESULT ENTRY");
		Console.WriteLine("====================================");

		// Input
		Console.Write("Patient name    : ");
		string? patientName = Console.ReadLine();

		Console.Write("Age             : ");
		string? ageText = Console.ReadLine();
		if (!int.TryParse(ageText, out int age))
		{
			Console.WriteLine("Invalid age");
			return;
		}

		Console.Write("Glucose (mg/dL) : ");
		string? resultText = Console.ReadLine();
		if (!decimal.TryParse(resultText, out decimal result))
		{
			Console.WriteLine("Invalid result");
			return;
		}

		// 1) Decide / calculate
		decimal resultMmolL = Math.Round(result / MgDlToMmolL, 2);
		bool isNormal = result >= MinGlucose && result <= MaxGlucose;
		bool isCritical = result < CriticalLow || result > CriticalHigh;

		// 2) Display
		Console.WriteLine("------------------------------------");
		Console.WriteLine($"Patient  : {patientName} ({age})");
		Console.WriteLine($"Glucose  : {result:F2} {Unit}  =  {resultMmolL:F2} mmol/L");
		Console.WriteLine($"Range    : {MinGlucose} - {MaxGlucose} {Unit}");
		Console.WriteLine($"Normal   : {isNormal}");
		Console.WriteLine($"Critical : {isCritical}");
		Console.WriteLine($"Entered  : {DateTime.Now:yyyy-MM-dd HH:mm}");
		Console.WriteLine("====================================");
	}
}
