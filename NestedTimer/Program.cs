using System;
using NestedTimer;

var timer = MyStopWatch.StartNew();
timer.StartSubTime();
long sum = 0;
for (int i = 1; i <= 100_000; i++)
    sum += i;
TimeSpan inner = timer.StopSubTime();
TimeSpan total = timer.Stop();

if (sum != 5_000_050_000L || total < inner || timer.Stop() != TimeSpan.Zero)
    throw new InvalidOperationException("Unexpected timer result.");
Console.WriteLine($"Sum of 1 through 100000 = {sum}");
Console.WriteLine($"Inner {inner.TotalMilliseconds:F3} ms, total {total.TotalMilliseconds:F3} ms");
