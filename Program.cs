using DemoG01.Data;
using static DemoG01.Data.ListGenerator;
using System.Linq;
using System.Threading;

namespace S1_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Restriction Operators
            #region Problem 1
            //var result = ProductList?.Where(P=>P.UnitsInStock ==0).ToList();
            //foreach(var item in result ?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 2
            //var result = ProductList?.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 3).ToList();
            //foreach(var item in result?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 3
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = Arr.Where((P, I) => P.Length < I);
            //foreach (var item in result ?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(Array.IndexOf(Arr, item));
            //} 
            #endregion
            #endregion

            #region Ordering Operators
            #region Problem 1
            //var result = ProductList?.OrderBy(P=>P.ProductName).ToList();
            //foreach(var item in result ?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 2
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.Order(StringComparer.OrdinalIgnoreCase);
            //foreach(var str in result ?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(str);
            //}
            #endregion

            #region Problem 3
            //var result = from P in ProductList
            //             orderby P.UnitsInStock descending
            //             select P;
            //foreach(var item in result?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 4
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = from I in Arr
            //             orderby I.Length, I
            //             select I;
            //foreach(var i in result?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Problem 5
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(W=> W.Length).ThenBy(W => W, StringComparer.OrdinalIgnoreCase);
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Problem 6
            //var result = from P in ProductList
            //             orderby P.Category, P.UnitPrice descending
            //             select P;
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(I => I.Length).ThenByDescending(I=>I, StringComparer.OrdinalIgnoreCase);
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 8
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(I => I[1] == 'i').ToList();
            //result.Reverse();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion

            #region Transformation Operators
            #region Problem 1
            //var result = ProductList?.Select(P => P.ProductName);
            //foreach (var item in result ?? Enumerable.Empty<object>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = from W in words
            //             select new
            //             {
            //                 UpperCase = W.ToUpper(),
            //                 LowerCase = W.ToLower(),
            //             };
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.UpperCase}, {item.LowerCase}");
            //}
            #endregion

            #region Problem 3
            //var result = from P in ProductList
            //             select new
            //             {
            //                 P.ProductID,
            //                 P.ProductName,
            //                 P.Category,
            //                 Price = P.UnitPrice,
            //                 P.UnitsInStock
            //             };
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //bool[] arr = new bool[Arr.Length];
            //var result = Arr.Where((P, I) => P == I);
            //foreach( var i in result)
            //{
            //    arr[i] = true;
            //}
            //foreach(var i in arr)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Problem 5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //for (int i = 0; i < numbersB.Length; i++)
            //{
            //    for (int j = 0; j < numbersB.Length; j++)
            //    {
            //        if (numbersA[i] < numbersB[j])
            //        {
            //            Console.WriteLine($"{numbersA[i]} is less than {numbersB[j]}");
            //        }
            //    }
            //}
            #endregion

            #region Problem 6
            //var result = CustomerList?.SelectMany(C => C.Orders, (Customer, Order) => Order.Total);
            //foreach (var item in result ?? Enumerable.Empty<Decimal>())
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Problem 7
            //var result = from C in CustomerList
            //             from O in C.Orders
            //             where O.OrderDate.Year >= 1998
            //             select O;
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #endregion
        }
    }
}
