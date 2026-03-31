using System;

public class program
{
    public class Pemoresesandata
    {
        public static T DapatkanNilaiterbesar<T>(T x, T y, T z)
        {
            dynamic x1 = (dynamic)x;
            dynamic y1 = (dynamic)y;
            dynamic z1 = (dynamic)z;

            dynamic temp = (dynamic)x1;

            if (temp < y1)
            {
                temp = y1;
            }
            if (temp > z1)
            {
                temp = z1;

            }

            return temp;
        }
    }

    public class main
    {
        static void Main (string[] args)
        {
            // 103022400060
            Pemoresesandata.DapatkanNilaiterbesar<dynamic>(10, 30, 22);
        }
    }
}