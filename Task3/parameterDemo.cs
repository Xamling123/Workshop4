using System;

public class ParameterDemo
{
    // Method using ref parameter
    public void Increase(ref int number)
    {
        number += 10; // increased the number by 10
    }

    // Method using out parameter
    public void GetFullName(out string fullname)
    {
        fullname = "ALAN";  
    }

    // Method using params to sum all numbers
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}