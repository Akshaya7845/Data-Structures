using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ElectionDPApp.Models;

namespace ElectionDPApp.Controllers
{
    public class ElectionController
    {
        public List<VoterRecord> Voters { get; private set; } = new List<VoterRecord>();

        public void LoadData(string filePath)
        {
            var lines = File.ReadAllLines(filePath).Skip(1);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                var v = new VoterRecord
                {
                    VoterID = int.Parse(parts[0]),
                    Age = int.Parse(parts[1]),
                    Gender = parts[2],
                    PartySupported = parts[3],
                    VotesCast = int.Parse(parts[4]),
                    Region = parts[5],
                    CampaignSpending = double.Parse(parts[6]),
                    PollingStation = parts[7]
                };
                Voters.Add(v);
            }
        }

        public int Knapsack(double budget)
        {
            int n = Voters.Count;
            int maxBudget = (int)Math.Floor(budget);
            int[] votes = Voters.Select(v => v.VotesCast).ToArray();
            int[] costs = Voters.Select(v => (int)v.CampaignSpending).ToArray();

            int[,] dp = new int[n + 1, maxBudget + 1];

            for (int i = 1; i <= n; i++)
            {
                for (int w = 0; w <= maxBudget; w++)
                {
                    if (costs[i - 1] <= w)
                    {
                        dp[i, w] = Math.Max(dp[i - 1, w],
                                            votes[i - 1] + dp[i - 1, w - costs[i - 1]]);
                    }
                    else
                    {
                        dp[i, w] = dp[i - 1, w];
                    }
                }
            }

            return dp[n, maxBudget];
        }
        public int LCS(string a, string b)
        {
            int m = a.Length, n = b.Length;
            int[,] dp = new int[m + 1, n + 1];

            for (int i = 1; i <= m; i++)
            {
                for (int j = 1; j <= n; j++)
                {
                    if (a[i - 1] == b[j - 1])
                        dp[i, j] = dp[i - 1, j - 1] + 1;
                    else
                        dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
                }
            }

            return dp[m, n];
        }
    }
}
