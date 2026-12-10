using System;

namespace Day02_Quiz
{
    class Program_Quiz
    {
        static void Main(string[] args)
        {
            // 2일차 과제 : 정수 자료형의 Min~Max 값 출력하기
            Console.WriteLine("MinVal : " + sbyte.MinValue + " MaxVal : " + sbyte.MaxValue);
            Console.WriteLine("MinVal : " + byte.MinValue + " MaxVal : " + byte.MaxValue);
            Console.WriteLine("MinVal : " + short.MinValue + " MaxVal : " + short.MaxValue);
            Console.WriteLine("MinVal : " + int.MinValue + " MaxVal : " + int.MaxValue);
            Console.WriteLine("MinVal : " + long.MinValue + " MaxVal : " + long.MaxValue);
            Console.WriteLine("MinVal : " + ulong.MinValue + " MaxVal : " + ulong.MaxValue);
        }
    }
}