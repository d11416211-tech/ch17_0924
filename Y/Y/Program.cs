using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("請輸入身高（公分）：");
        string heightInput = Console.ReadLine();
        Console.Write("請輸入體重（公斤）：");
        string weightInput = Console.ReadLine();

        // 轉換輸入字串為數字
        double heightCm = double.Parse(heightInput);
        double weight = double.Parse(weightInput);

        // 先把身高從公分轉成公尺
        double heightM = heightCm / 100;

        // 計算BMI = 體重 / (身高*身高)
        double bmi = weight / (heightM * heightM);

        Console.WriteLine("您的BMI值是：" + bmi.ToString("F2"));
        Console.Read();
    }
}
