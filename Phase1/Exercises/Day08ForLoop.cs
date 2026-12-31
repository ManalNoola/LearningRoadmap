namespace Phase1.Exercises
{
	internal class Day08ForLoop
	{
		public static void Run()
		{


			decimal min = 0;
			decimal max = 0;
			Console.Write("How many readings? ");
			if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
			{
				Console.WriteLine("Invalid count");
				return;
			}
			decimal sum = 0;
			for (int i = 1; i <= count; i++)
			{
				Console.WriteLine($"Label: S-{1000 + i}");
				Console.Write($"Reading {i}: ");
				string? reading = Console.ReadLine();
				if (decimal.TryParse(reading, out decimal readingValue))
				{

					sum += readingValue;
				}

				if (i == 1)
				{
					min = readingValue;
					max = readingValue;
				}
				else
				{
					if (readingValue > max) { max = readingValue; }
					if (readingValue < min) { min = readingValue; }

				}
			}
			decimal average = sum / count;
			Console.WriteLine($"Sum     : {sum}");
			Console.WriteLine($"Average : {average:F2}");
			Console.WriteLine($"Min     : {min}");
			Console.WriteLine($"Max     : {max}");
		}
	}
}
