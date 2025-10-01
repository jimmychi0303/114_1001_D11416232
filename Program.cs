using System;
using System.Collections.Generic;

// C# 變數與資料類型的 50 個範例
partial class Program
{
    static void Main(string[] args)
    {
        // 1. byte 型別 (0 到 255)
        byte age = 25;
        // 2. sbyte 型別 (-128 到 127)
        sbyte temperature = -10;
        // 3. short 型別 (-32,768 到 32,767)
        short population = 30000;
        // 4. ushort 型別 (0 到 65,535)
        ushort score = 65535;
        // 5. int 型別 (-2,147,483,648 到 2,147,483,647)
        int quantity = 1000000;
        // 6. uint 型別 (0 到 4,294,967,295)
        uint items = 4000000000;
        // 7. long 型別 (非常大的數字)
        long worldPopulation = 8000000000L;
        // 8. ulong 型別 (最大的整數類型)
        ulong maxNumber = 18446744073709551615UL;

        // 9. float 型別 (7位數精度)
        float pi = 3.14159f;
        // 10. double 型別 (15-17位數精度)
        double e = 2.71828;
        // 11. decimal 型別 (金融計算用，28-29位數精度)
        decimal money = 1234.56m;

        // 12. char 型別 (單一字元)
        char grade = 'A';
        // 13. string 型別 (文字字串)
        string name = "小明";
        
        // 14. bool 型別 (true 或 false)
        bool isStudent = true;
        // 15. bool 型別的另一個例子
        bool isPassed = false;

        // 16. DateTime 型別 (日期和時間)
        DateTime today = DateTime.Now;
        // 17. DateOnly 型別 (只有日期)
        DateOnly birthDate = new DateOnly(2000, 1, 1);
        // 18. TimeOnly 型別 (只有時間)
        TimeOnly classTime = new TimeOnly(14, 30);

        // 19. 整數陣列
        int[] numbers = { 1, 2, 3, 4, 5 };
        // 20. 字串陣列
        string[] fruits = { "蘋果", "香蕉", "橘子" };
        
        // 21. 可空整數
        int? nullableNumber = null;
        // 22. 可空布林值
        bool? nullableBool = null;
        // 23. 可空日期時間
        DateTime? nullableDate = null;

        // 24. 常量不可變
        const double TAX_RATE = 0.05;
        // 25. 字串常量
        const string COMPANY_NAME = "範例公司";

        // 26. 整數值
        int intValue = 42;
        // 27. 隱式轉換
        double doubleValue = intValue;
        // 28. 浮點數
        float floatValue = 3.14f;
        // 29. 顯式轉換
        int roundedValue = (int)floatValue;

        // 30. 元組 (Tuple)
        var point = (X: 10, Y: 20);
        // 31. 匿名類型
        var person = new { Name = "小華", Age = 25 };

        // 32. List集合
        List<int> numberList = new List<int> { 1, 2, 3 };
        // 33. 字典集合
        Dictionary<string, int> ages = new Dictionary<string, int>();
        
        // 34. 圓的半徑
        double radius = 5.0;
        // 35. 圓面積計算
        double area = Math.PI * radius * radius;
        // 36. 平方根
        double sqrt = Math.Sqrt(16);
        // 37. 次方
        double power = Math.Pow(2, 3);

        // 38. 字串變量
        string firstName = "小";
        // 39. 另一個字串變量
        string lastName = "明";
        // 40. 字串連接
        string fullName = firstName + lastName;

        // 41. 正無限大
        double infinity = double.PositiveInfinity;
        // 42. 最小值
        double minValue = double.MinValue;
        // 43. 最大值
        double maxValue = double.MaxValue;
        
        // 44. Int32 是 int 的別名
        Int32 aliasInt = 100;
        // 45. String 是 string 的別名
        String aliasString = "文字";

        // 46. 二進制
        int binary = 0b1010;
        // 47. 十六進制
        int hex = 0xFF;
        // 48. 八進制
        int octal = Convert.ToInt32("744", 8);

        // 49. 逐字字符串
        string path = @"C:\Program Files";
        // 50. 多行字符串
        string multiLine = @"第一行
第二行";

        // 輸出一些範例結果
        Console.WriteLine($"1. byte 範例: {age}");
        Console.WriteLine($"13. string 範例: {name}");
        Console.WriteLine($"24. 常量範例: {TAX_RATE}");
        Console.WriteLine($"40. 完整姓名: {fullName}");
        Console.WriteLine($"50. 多行字符串範例:\n{multiLine}");
    }
}
