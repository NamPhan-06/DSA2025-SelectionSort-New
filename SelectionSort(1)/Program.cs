using System;
using System.Collections.Generic;
using System.Diagnostics; // Dùng cho Stopwatch
using System.Linq;

public class SortableItem
{
    public int Value { get; set; }
    public char? Tag { get; set; } // Dùng '1', '2', '3'

    public override string ToString() => $"({Value}, '{Tag}')";
}

public static class Sorter
{
    // Phiên bản 1: Dùng cho SortableItem (Kiểm tra ổn định)
    public static void SelectionSort(List<SortableItem> list)
    {
        int n = list.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (list[j].Value < list[minIndex].Value) // Chỉ so sánh Value
                {
                    minIndex = j;
                }
            }
            SortableItem temp = list[minIndex];
            list[minIndex] = list[i];
            list[i] = temp;
        }
    }

    // Phiên bản 2: Dùng cho int (Đo hiệu năng)
    public static void SelectionSort(List<int> list)
    {
        int n = list.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (list[j] < list[minIndex])
                {
                    minIndex = j;
                }
            }
            int temp = list[minIndex];
            list[minIndex] = list[i];
            list[i] = temp;
        }
    }
}
public static class ListGenerator
{
    private static Random rand = new Random();

    // 1. Best Case: Mảng đã sắp xếp
    public static List<int> CreateSortedList(int size)
    {
        return Enumerable.Range(0, size).ToList();
    }

    // 2. Average Case: Mảng ngẫu nhiên
    public static List<int> CreateRandomList(int size)
    {
        return Enumerable.Range(0, size).Select(i => rand.Next(0, size * 10)).ToList();
    }

    // 3. Worst Case: Mảng sắp xếp ngược
    public static List<int> CreateReverseSortedList(int size)
    {
        return Enumerable.Range(0, size).Select(i => size - 1 - i).ToList();
    }
}

public class Program
{

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        RunStabilityCheck();

        RunPerformanceTest();
    }
    // Hàm phụ trợ để tìm và in 3 phần tử đặc biệt
    private static void PrintSpecialItems(List<SortableItem> list, int specialValue)
    {
        // Dùng LINQ để lọc ra các phần tử có Tag
        var specialItems = list.Where(item => item.Tag.HasValue && item.Value == specialValue);

        Console.WriteLine($"Thứ tự tìm thấy: [{string.Join(", ", specialItems)}]");
    }
    // Hàm phụ trợ để đo thời gian chạy
    private static void TestSortPerformance(string caseName, List<int> list)
    {
        Stopwatch stopwatch = new Stopwatch();

        Console.Write($"{caseName}: ");

        stopwatch.Start();
        Sorter.SelectionSort(list);
        stopwatch.Stop();

        Console.WriteLine($"{stopwatch.Elapsed.TotalMilliseconds:F2} ms");
    }
    public static void RunStabilityCheck()
    {
        const int TOTAL_ELEMENTS = 10000;
        // 1. Thêm các phần tử
        Random rand = new Random();
        var items = new List<SortableItem>();
        for (int i = 0; i < TOTAL_ELEMENTS - 3; i++) // Thêm 9997 phần tử ngẫu nhiên
        {
            items.Add(new SortableItem { Value = rand.Next(0, 1000), Tag = null});
        }
        //  Thêm 3 phần tử đặc biệt
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = 500, Tag = '1' });
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = 500, Tag = '2' });
        items.Insert(rand.Next(0, items.Count), new SortableItem { Value = 500, Tag = '3' });
        // Kiểm tra trạng thái trước sort
        Console.WriteLine($"Trạng thái ban đầu của các phần tử đặc biệt trước khi sort");
        PrintSpecialItems(items, 500);
        Console.WriteLine();

        // 2. Sắp xếp
        Sorter.SelectionSort(items);

        // 3. Kiểm tra kết quả
        Console.WriteLine($"Trạng thái của các phần tử đặc biệt sau khi sort");
        PrintSpecialItems(items, 500);
    }
    public static void RunPerformanceTest()
    {
        const int TOTAL_ELEMENTS = 10000;

        // 1. Best Case
        var bestCaseList = ListGenerator.CreateSortedList(TOTAL_ELEMENTS);
        TestSortPerformance("Best Case (Đã sắp xếp)", bestCaseList);

        // 2. Average Case
        var averageCaseList = ListGenerator.CreateRandomList(TOTAL_ELEMENTS);
        TestSortPerformance("Average Case (Ngẫu nhiên)", averageCaseList);

        // 3. Worst Case
        var worstCaseList = ListGenerator.CreateReverseSortedList(TOTAL_ELEMENTS);
        TestSortPerformance("Worst Case (Sắp xếp ngược)", worstCaseList);
    }
}
