
public static class LabInfo
{
	public static void Run()
	{
		// Patient & test data
		string patientName = "Ahmed";
		int age = 23;
		string testName = "Hemoglobin";
		string unit = "g/dL";
		decimal result = 16.5m;
		 result = 12.5m;
 result = 12.5m; // to check diff between merge and rebease
		// Reference range
		decimal minVal = 12m;
		decimal maxVal = 16m;

		// 1) Decide
		string status;
		if (result >= minVal && result <= maxVal)
		{
			status = "Normal";
		}
		else
		{
			status = "Abnormal";
		}

		// 2) Display
		Console.WriteLine($"Patient : {patientName}");
		Console.WriteLine($"Age     : {age}");
		Console.WriteLine($"Test    : {testName}");
		Console.WriteLine($"Result  : {result} {unit}");
		Console.WriteLine($"Range   : {minVal} - {maxVal} {unit}");
		Console.WriteLine($"Status  : {status}");
	}
}
