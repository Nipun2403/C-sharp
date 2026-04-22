using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            Console.WriteLine("Starting tasks...\n");

            var fetchTasks = new List<Task<string>>
            {
                FetchData("Service A", 1500),
                FetchData("Service B", 2500),
                FetchData("Service C", 500)
            };

            while (fetchTasks.Count > 0)
            {
                // Get the first completed task
                Task<string> finishedTask = await Task.WhenAny(fetchTasks);

                // Print result immediately
                Console.WriteLine(await finishedTask);

                // Remove completed task
                fetchTasks.Remove(finishedTask);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task<string> FetchData(string sourceName, int delayInMilliseconds)
    {
        Console.WriteLine($"Fetching from {sourceName}...");

        await Task.Delay(delayInMilliseconds);

        return $"{sourceName} finished after {delayInMilliseconds}ms";
    }
}