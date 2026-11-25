using System;
using UnityEngine;

namespace Environment.Tasks {
    public class Benchmark {
        public void Measure(string label, Action action) {
            int iterations = 1000;

            action();

            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
            for(int i = 0; i < iterations; i++) {
                action();
            }
            sw.Stop();

            double ms = sw.Elapsed.TotalMilliseconds / iterations;
            Debug.Log(label + ": " + ms.ToString("F5") + " ms avg over " + iterations + " runs");
        }
    }
}
