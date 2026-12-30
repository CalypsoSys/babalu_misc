using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NestedTimer
{
    class MyStopWatch
    {
        private Stack<Stopwatch> _stopWatches = new Stack<Stopwatch>();

        public static void TestStopWatch()
        {
            MyStopWatch sw = MyStopWatch.StartNew();

            Thread.Sleep(1000);
            for (int index = 0; index < 10; index++)
            {
                sw.StartSubTime();
                Thread.Sleep(100);
                Console.WriteLine(sw.StopSubTime());
            }

            Console.WriteLine(sw.Stop());
        }

        public static MyStopWatch StartNew()
        {
            return new MyStopWatch();
        }

        private MyStopWatch()
        {
            _stopWatches.Push(Stopwatch.StartNew());
        }

        public void StartSubTime()
        {
            _stopWatches.Push(Stopwatch.StartNew());
        }

        public TimeSpan StopSubTime()
        {
            if (_stopWatches.Count > 0)
            {
                var stopwatch = _stopWatches.Pop();
                stopwatch.Stop();
                return stopwatch.Elapsed;
            }

            return TimeSpan.Zero;
        }

        public TimeSpan Stop()
        {
            TimeSpan time = TimeSpan.Zero;
            while (_stopWatches.Count > 0)
            {
                time += StopSubTime();
            }

            return time;
        }
    }
}
