using System;

class Counter
{
    public delegate void ThresholdReachedHandler(int count);

    public event ThresholdReachedHandler OnThresholdReached;

    private int _count = 0;
    private int _threshold;

    public Counter(int threshold)
    {
        _threshold = threshold;
    }

    public void Increment()
    {
        _count++;
        Console.WriteLine($"Counter: {_count}");

        if (_count == _threshold)
        {
            OnThresholdReached?.Invoke(_count);
        }
    }
}

class Program
{
    static void Main()
    {
        Counter counter = new Counter(10);

        counter.OnThresholdReached += NotifyUser;
        counter.OnThresholdReached += LogMessage;

        for (int i = 0; i < 12; i++)
        {
            counter.Increment();
        }
    }

    static void NotifyUser(int count)
    {
        Console.WriteLine($"🚨 Threshold reached at {count}!");
    }

    static void LogMessage(int count)
    {
        Console.WriteLine($"[LOG] Counter hit {count}");
    }
}