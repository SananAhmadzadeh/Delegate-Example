
internal class Program
{
    private static void Main(string[] args)
    {
        Emeliyyat<int, int,int > emeliyyat = delegate (int x, int y) { return x + y ; };
        Console.WriteLine(emeliyyat(10,20));
        //EvenOrOdd myDelegate1 = isEven;
        //Console.WriteLine($"Cutdur: {myDelegate1.Invoke(10)}");

        //EvenOrOdd myDelegate2 = isOdd;
        //Console.WriteLine($"Tekdir: {myDelegate2.Invoke(9)}");
    }
    //public static bool isEven(int x) => x % 2 == 0;

    //public static bool isOdd(int x) => x % 2 != 0;

    //public delegate bool EvenOrOdd(int x);

    public delegate T3 Emeliyyat<T1, T2, T3>(T1 a, T2 b);

}