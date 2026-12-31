public static class Day06IfElse
{
	public static void Run()
	{
		Console.Write("Enter Glucose Result:");
		string? strResult = Console.ReadLine();
		if (!decimal.TryParse(strResult, out decimal result))
		{
			Console.WriteLine("Invalide value");
			return;
		}
		bool isCritical = false;

		string status;

		if (result < 50)
		{
			status = "CRITICAL LOW";
			isCritical = true;
		}
		else if (result < 70)
		{
			status = "Low";
		}
		else if (result <= 100)
		{
			status = "Normal";
		}
		else if (result <= 400)
		{
			status = "High";
		}
		else
		{
			status = "CRITICAL HIGH";
			isCritical = true;
		}

		Console.WriteLine($"Glucose {result} mg/dL -> {status}");
		if (isCritical)
		{

			Console.WriteLine("!!! Notify the doctor immediately");
		}

		Console.Write("Enter Gender (F/M)):");
		string? genderCode = Console.ReadLine();
		string? gender;
		if (genderCode == "F")
		{
			gender = "Female";
		}
		else
		{
			gender = "Male";
		}
		string gender2 = genderCode == "F" ? "Female" : "Male";
		Console.WriteLine($"Gender : {gender2} ");

	}
}

