namespace CounterDemo;

public class ThreadDemo
{

}
public class OrderProcessor
{
    public void ProcessOrders()
    {
        Console.WriteLine($"Processing on thread {Thread.CurrentThread.ManagedThreadId}");
        // Process orders...
    }
}

// Method 1: Named method
var processor = new OrderProcessor();
var thread = new Thread(processor.ProcessOrders);
thread.Name = "OrderProcessor";
thread.Start();

// Method 2: Using new ThreadStart explicitly
var thread = new Thread(new ThreadStart(processor.ProcessOrders));
thread.Start();