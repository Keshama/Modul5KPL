// See https://aka.ms/new-console-template for more information
using System.Runtime.CompilerServices;

public class SimpleDataBase<T>
{
    List<T> storeData;
    List<DateTime> inputDates;

    public SimpleDataBase()
    {
        storeData= new List<T>();
        inputDates= new List<DateTime>();
    }

    public void AddNewData(T d)
    {
        storeData.Add(d);
        DateTime currentTime = DateTime.Now;
        inputDates.Add(currentTime);
    }
    public void printAlldata()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Data {i+1} berisi: { storeData[i]}, yang disimpan pada waktu UTC { inputDates[i]}" );
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        SimpleDataBase<int> data = new SimpleDataBase<int>();
        data.AddNewData(10);
        data.AddNewData(30);
        data.AddNewData(22);
        data.printAlldata();
    }
}

