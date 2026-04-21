using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputFilePath = "input.txt";
        string outputFilePath = "output.txt";

        try
        {
            // Check if file exists
            if (!File.Exists(inputFilePath))
            {
                Console.WriteLine("Input file not found!");
                return;
            }

            // Read all text
            string fileContent = File.ReadAllText(inputFilePath);

            // Process data
            int lineCount = File.ReadAllLines(inputFilePath).Length;
            int wordCount = fileContent.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

            string processingResult = $"Lines: {lineCount}\nWords: {wordCount}";

            // Write to output file
            File.WriteAllText(outputFilePath, processingResult);

            Console.WriteLine("Processing complete!");
            Console.WriteLine(processingResult);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found exception occurred!");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"IO Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}