using System;
using System.Collections.Generic;
using System.Linq;
using MyApp.Models;
using MyApp.Views;
using MyApp.Algorithms;

namespace MyApp.Controllers
{
	public class CustomerController
	{
		private CustomerRepository _repo;
		private CustomerView _view;

		public CustomerController(CustomerRepository repo, CustomerView view)
		{
			_repo = repo;//to load data from the csv file
			_view = view;//to display user input in console
		}

		private Comparison<Customer> GetComparisonByColumn(string columnName)
		{
			return columnName switch//for modern and clean aproach
			{
				"customer_id" => (a, b) => string.Compare(a.CustomerId, b.CustomerId),
				"customer_unique_id" => (a, b) => string.Compare(a.CustomerUniqueId, b.CustomerUniqueId),
				"customer_zip_code_prefix" => (a, b) => string.Compare(a.CustomerZipCodePrefix, b.CustomerZipCodePrefix),
				"customer_city" => (a, b) => string.Compare(a.CustomerCity, b.CustomerCity),
				"customer_state" => (a, b) => string.Compare(a.CustomerState, b.CustomerState),
				_ => null
			};
		}

		private Comparison<Customer> GetComparisonByTwoColumns(string col1, string col2)
		{
			var cmp1 = GetComparisonByColumn(col1);
			var cmp2 = GetComparisonByColumn(col2);

			if (cmp1 == null || cmp2 == null)
				return null;

			return (a, b) =>
			{
				int res = cmp1(a, b);
				return res != 0 ? res : cmp2(a, b);
			};
		}

		public void Run(string csvPath)
		{
			_repo.LoadFromCsv(csvPath);

			while (true)
			{
				_view.ShowMenu();
				int opt = _view.PromptForOption();

				switch (opt)
				{
					case 1:
						_view.DisplayCustomers(_repo.Customers);
						break;

					case 2: // merge sort
						{
							var (col1, col2) = _view.PromptForTwoSortColumns();
							var cmp = GetComparisonByTwoColumns(col1, col2);

							if (cmp == null)
							{
								Console.WriteLine("Invalid column name(s).");
								break;
							}

							var (start, end) = _view.PromptForRange();
							var list = new List<Customer>(_repo.Customers);//it takes original data in csv after getting range and
					       //then list we compare to not affect the origina data
							SortAlgorithms.MergeSort(list, cmp);

							var ranged = list.Skip(start - 1).Take(end - start + 1); //skip first 4 records if start = 5
							//if start = 5, end = 10 → Take(6) records
							_view.DisplayCustomers(ranged);
							break;
						}

					case 3: // quick sort
						{
							var (col1, col2) = _view.PromptForTwoSortColumns();
							var cmp = GetComparisonByTwoColumns(col1, col2);

							if (cmp == null)
							{
								Console.WriteLine("Invalid column name(s).");
								break;
							}

							var (start, end) = _view.PromptForRange();
							var list = new List<Customer>(_repo.Customers);
							SortAlgorithms.QuickSort(list, cmp);

							var ranged = list.Skip(start - 1).Take(end - start + 1);
							_view.DisplayCustomers(ranged);
							break;
						}

					case 4: // binary search
						{
							var list = new List<Customer>(_repo.Customers);
							SortAlgorithms.MergeSort(list, (a, b) => string.Compare(a.CustomerId, b.CustomerId));

							Customer key = _view.PromptForSearchKey();
							int idx = SortAlgorithms.BinarySearch(list, key, (a, b) => string.Compare(a.CustomerId, b.CustomerId));
							if (idx >= 0)
								_view.ShowSearchResult(list[idx]);
							else
								_view.ShowSearchResult(null);
							break;
						}

					case 5:
						return;

					default:
						Console.WriteLine("Invalid option.");
						break;
				}
			}
		}
	}
}
