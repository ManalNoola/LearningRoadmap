
public static class Day07Switch
{

	public static void Run()
	{
		string testName;
		string tubeColor;
		string unit;

		Console.Write("Enter TestCode : ");
		string? testCode = Console.ReadLine();
		switch (testCode?.ToUpper())
		{
			case "K":
				testName = "Potassium";
				tubeColor = "Green";
				unit = "mmol/L";
				break;

			case "HB":
				testName = "Hemoglobin";
				tubeColor = "Purple";
				unit = "g/dL";

				break;

			case "GLU":
				testName = "Glucose";
				tubeColor = "Grey";
				unit = "mg/dL";

				break;

			default:
				testName = "unknown Test";
				tubeColor = "";
				unit = "";

				break;
		}

		if (testName == "unknown Test")
		{
			Console.WriteLine("Unknown test code");
			return;
		}
		else
		{
			Console.WriteLine($"Test : {testName}");
			Console.WriteLine($"Unit : {unit}");
			Console.WriteLine($"Tube : {tubeColor}");


		}
		string code = testCode?.ToUpper() ?? "";

		string testName2 = code switch
		{
			"GLU" => "Glucose",
			"HB" => "Hemoglobin",
			"K" => "Potassium",
			_ => "unknown Test"
		};

		string unit2 = code switch
		{

			"GLU" => "mg/dL",
			"HB" => "g/dL",
			"K" => "mmol/L",
			_ => ""
		};


		string tube2 = code switch
		{

			"GLU" => "Grey",
			"HB" => "Purple",
			"K" => "Green",
			_ => ""
		};

		if (testName2 == "unknown Test")
		{
			Console.WriteLine("Unknown test code");
			return;
		}
		else
		{
			Console.WriteLine($"Test : {testName2}");
			Console.WriteLine($"Unit : {unit2}");
			Console.WriteLine($"Tube : {tube2}");


		}

	}



}


