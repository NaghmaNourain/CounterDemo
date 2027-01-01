Console.WriteLine("Hello, World!");
int counter = 0;

void Work()
{
    for (int i = 0; i < 100_00_00; i++)
    {
        counter++;
    }
}

Thread a = new Thread(Work);
Thread b = new Thread(Work);

a.Start();
b.Start();

a.Join();
b.Join();

Console.WriteLine(counter);