using System;


public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool isBreatheIn = true;

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            if (isBreatheIn)
            {
                Console.Write("Breathe in... ");
                ShowCountDown(4);
            }
            else
            {
                Console.Write("Breathe out... ");
                ShowCountDown(6);
            }

            Console.WriteLine();
            isBreatheIn = !isBreatheIn;
        }

        DisplayEndingMessage();
    }
}