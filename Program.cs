
using LINQ.DataSources;

namespace LINQ_Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1

            //var result = Source.ProductList.Where(x => x.Category == "Seafood");

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            //==========================================================================

            //var result = from p in Source.ProductList where p.Category ==  "Seafood" select p;

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}


            #endregion`

            #region Q2

            //var result = Source.ProductList.Select(x => x.ProductName);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //==========================================================================

            //var result = from p in Source.ProductList select p.ProductName;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q3

            //var result = Source.ProductList.OrderBy(x => x.UnitPrice);

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            //==========================================================================

            //var result = from p in Source.ProductList orderby p.UnitPrice select p;

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            #endregion

            #region Q4

            //var result = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);


            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            //==========================================================================


            //var result = from p in Source.ProductList where p.UnitPrice >= 10 && p.UnitPrice <= 30 select p;

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}




            #endregion

            #region Q5


            //var result = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}


            //==========================================================================


            //var result = from p in Source.ProductList
            //             where p.UnitsInStock > 0 && p.Category == "Condiments"
            //             select p;

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            #endregion

            #region Q6

            //var result = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});

            //==========================================================================

            //var result = from p in Source.ProductList
            //             select new
            //             {
            //                 Name = p.ProductName,
            //                 Price = p.UnitPrice,
            //                 StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
            //}

            #endregion

            #region Q7

            //var result = Source.ProductList.Select((p, index) => new
            //{
            //    Position = index + 1,
            //    Name = p.ProductName
            //});

            //==========================================================================

            //var result = Source.ProductList
            //     .Select((p, index) => new
            //        {
            //            Position = index + 1,
            //            Name = p.ProductName
            //        });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Position}. {item.Name}");
            //}

            #endregion

            #region Q8

            //var result = Source.ProductList
            //    .OrderBy(p => p.Category)
            //    .ThenByDescending(p => p.UnitPrice);



            //==========================================================================

            //var result = from p in Source.ProductList orderby p.Category, p.UnitPrice descending select p;

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} -{item.Category} - {item.UnitPrice}");
            //}

            #endregion

            #region Q9

            //var result = Source.ProductList
            //    .Where(p => p.Category == "Beverages")
            //    .OrderByDescending(p => p.UnitsInStock);

            //==========================================================================

            //var result = from p in Source.ProductList
            //             where p.Category == "Beverages"
            //             orderby p.UnitsInStock descending
            //             select p;


            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}

            #endregion

            #region Q10

            //var result = Source.CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate >= new DateTime(1997, 1, 1));



            //==========================================================================

            //var result = from c in Source.CustomerList
            //             from o in c.Orders
            //             where o.OrderDate >= new DateTime(1997, 1, 1)
            //             select o;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q11

            //var result = Source.ProductList.Select((p, index) => new
            //{
            //    index,
            //    p.ProductName
            //});
            //==========================================================================

            //var result = Source.ProductList.Select((p, index) => new
            //{
            //    index,
            //    p.ProductName
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.index}");
            //}

            #endregion

            #region Q12
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //==========================================================================

            //var result = from w in Arr
            //             orderby w.Length, w.ToLower()
            //             select w;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion

            #region Q13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits
            //    .Where(d => d[1] == 'i')
            //    .Reverse();

            //==========================================================================

            //var result = (from d in digits
            //              where d[1] == 'i'
            //              select d).Reverse();

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

        }
    }
}
