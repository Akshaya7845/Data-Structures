using System;
using System.Collections.Generic;
using TitanicDataArray.Model;

namespace TitanicDataArray.Controller
{
    public static class FrequencyAnalyzer
    {
        public static void AnalyzeSurvivalByClassGender(List<Passenger> passengers)
        {                             //key (pclass,gender)//value(survived rate,total)
            var freq = new Dictionary<(int, string), (int survived, int total)>();

            foreach (var p in passengers)
            {
                var key = (p.Pclass, p.Sex.ToLower());

                if (!freq.ContainsKey(key))
                    freq[key] = (0, 0);//at initial stage set as 0,0

                var current = freq[key];
                current.total += 1;
                if (p.Survived == 1)
                    current.survived += 1;
                freq[key] = current;
            }

            Console.WriteLine("Survival Rates by Class and Gender:");
            foreach (var entry in freq)
            {
                double rate = (double)entry.Value.survived / entry.Value.total * 100;
                Console.WriteLine($"Class {entry.Key.Item1}, Gender: {entry.Key.Item2} => Survival Rate: {rate:F2}%");
            }
        }
    }
}
