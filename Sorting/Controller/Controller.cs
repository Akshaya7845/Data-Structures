using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using DataSortingApp.Entities;

namespace DataSortingApp.Controllers
{
    public class TransactionManager
    {
        public List<SaleRecord> LoadSaleRecords(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            var records = new List<SaleRecord>();

            for (int i = 1; i < lines.Length; i++)
            {
                var columns = lines[i].Split(',');

                records.Add(new SaleRecord
                {
                    TransactionId = int.Parse(columns[0]),
                    UserName = columns[1],
                    Age = int.Parse(columns[2]),
                    Country = columns[3],
                    ProductCategory = columns[4],
                    PurchaseAmount = double.Parse(columns[5]),
                    PaymentMethod = columns[6],
                    TransactionDate = DateTime.Parse(columns[7])
                });
            }
            return records;
        }

        public (List<SaleRecord>, long) BubbleSortByTransactionDate(List<SaleRecord> records)
        {
            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < records.Count - 1; i++)
            {
                for (int j = 0; j < records.Count - i - 1; j++)
                {
                    if (records[j].TransactionDate > records[j + 1].TransactionDate)
                    {
                        (records[j], records[j + 1]) = (records[j + 1], records[j]);
                    }
                }
            }

            stopwatch.Stop();
            return (records, stopwatch.ElapsedMilliseconds);
        }

        public (List<SaleRecord>, long) QuickSortByPurchaseAmount(List<SaleRecord> records)
        {
            var stopwatch = Stopwatch.StartNew();
            QuickSort(records, 0, records.Count - 1);
            stopwatch.Stop();
            return (records, stopwatch.ElapsedMilliseconds);
        }

        private void QuickSort(List<SaleRecord> records, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(records, low, high);
                QuickSort(records, low, pivotIndex - 1);
                QuickSort(records, pivotIndex + 1, high);
            }
        }

        private int Partition(List<SaleRecord> records, int low, int high)
        {
            double pivot = records[high].PurchaseAmount;
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (records[j].PurchaseAmount < pivot)
                {
                    i++;
                    (records[i], records[j]) = (records[j], records[i]);
                }
            }
            (records[i + 1], records[high]) = (records[high], records[i + 1]);
            return i + 1;
        }

        public (List<SaleRecord>, long) MergeSortByUserName(List<SaleRecord> records)
        {
            var stopwatch = Stopwatch.StartNew();
            records = MergeSort(records);
            stopwatch.Stop();
            return (records, stopwatch.ElapsedMilliseconds);
        }

        private List<SaleRecord> MergeSort(List<SaleRecord> records)
        {
            if (records.Count <= 1)
                return records;

            int mid = records.Count / 2;
            var left = MergeSort(records.GetRange(0, mid));
            var right = MergeSort(records.GetRange(mid, records.Count - mid));

            return Merge(left, right);
        }

        private List<SaleRecord> Merge(List<SaleRecord> left, List<SaleRecord> right)
        {
            var merged = new List<SaleRecord>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].UserName, right[j].UserName, StringComparison.Ordinal) <= 0)
                    merged.Add(left[i++]);
                else
                    merged.Add(right[j++]);
            }

            merged.AddRange(left.GetRange(i, left.Count - i));
            merged.AddRange(right.GetRange(j, right.Count - j));
            return merged;
        }

        public (List<SaleRecord>, long) HeapSortByCountry(List<SaleRecord> records)
        {
            var stopwatch = Stopwatch.StartNew();
            int n = records.Count;

            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(records, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                (records[0], records[i]) = (records[i], records[0]);
                Heapify(records, i, 0);
            }

            stopwatch.Stop();
            return (records, stopwatch.ElapsedMilliseconds);
        }

        private void Heapify(List<SaleRecord> records, int n, int i)
        {
            int largest = i;
            int leftChild = 2 * i + 1;
            int rightChild = 2 * i + 2;

            if (leftChild < n && string.Compare(records[leftChild].Country, records[largest].Country, StringComparison.Ordinal) > 0)
                largest = leftChild;

            if (rightChild < n && string.Compare(records[rightChild].Country, records[largest].Country, StringComparison.Ordinal) > 0)
                largest = rightChild;

            if (largest != i)
            {
                (records[i], records[largest]) = (records[largest], records[i]);
                Heapify(records, n, largest);
            }
        }
    }
}