using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] scores = { 85, 90, 78, 92, 88 };


            //int fristNumber = scores[2];
            //Console.WriteLine(fristNumber);

            //scores[1] = 435;
            //Console.WriteLine(scores[1]);

            int[] arr = { 1, 2, 3, 4, 5 };
            //Console.WriteLine(arr.Length); 


            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}

            foreach(int arrs in arr)
            {
                Console.WriteLine(arrs);
            }

        }
    }
}
