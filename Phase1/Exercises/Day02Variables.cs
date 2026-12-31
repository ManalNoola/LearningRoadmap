public static class Day02Variables
{
	public static void Run()
	{
		string patientName = "Mona Ali";
		int age = 35;
		char gender = 'F';
		string testName = "Glucose";
		decimal result = 95.5m;
		string unit = "mg/dL";
		const decimal MinGlucose = 70m;
		const decimal MaxGlucose = 100m;
		bool isUrgent = false;
		DateTime collectionDateTime = DateTime.Now;


		Console.WriteLine("=================================================================");

		Console.Write("                    CITY LAB - SAMPLE");
		Console.WriteLine("");
		Console.WriteLine("=================================================================");
		// PAtient and sampleinfo
		Console.WriteLine($"Patient  : {patientName}");
		Console.WriteLine($"Age      : {age}");
		if (gender == 'F')
		{
			Console.WriteLine("Gender    : Female");
		}
		else if (gender == 'M')
		{
			Console.WriteLine("Gender    : Male");
		}
		Console.WriteLine($"Test     : {testName}");

		Console.WriteLine($"Result   : {result} {unit}");
		Console.WriteLine($"Range    : {MinGlucose} - {MaxGlucose} {unit}");

		Console.WriteLine($"Collected:{collectionDateTime}");
		if (isUrgent)
		{
			Console.WriteLine("Urgent !!!!!!!");
		}


		//Footer
		Console.WriteLine("=================================================================");
	}



}

