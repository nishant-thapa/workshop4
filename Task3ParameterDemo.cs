using System;

namespace Workshop4
{
    public class ParameterDemo
    {
        // Method using ref parameter
        public void Increase(ref int number)
        {
            number += 10;
        }
        
        // Method using out parameter
        public void GetFullName(out string fullname)
        {
            fullname = "John Doe"; // Replace with your actual full name
        }
        
        // Method using params parameter
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int number in numbers)
            {
                sum += number;
            }
            return sum;
        }
    }
}