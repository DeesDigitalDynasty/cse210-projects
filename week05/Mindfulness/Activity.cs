// using System;


// public class Activity
// {
//     private string _name;
//     private string _description;
//     private int _duration;

//     public Activity(string name, string description)
//     {
//         _name = name;
//         _description = description;
//         _duration = 0;
//     }

//     public int GetDuration()
//     {
//         return _duration;
//     }

//     public void DisplayStartingMessage()
//     {
//         Console.Clear();
//         Console.WriteLine($"Welcome to the {_name}.");
//         Console.WriteLine();
//         Console.WriteLine(_description);
//         Console.WriteLine();
//         Console.Write("How long, in seconds, would you like for your session? ");
//         _duration = int.Parse(Console.ReadLine() ?? "30");

//         Console.Clear();
//         Console.WriteLine("Get ready...");
//         ShowSpinner(3);
//     }

//     public void DisplayEndingMessage()
//     {
//         Console.WriteLine();
//         Console.WriteLine("Well done!!");
//         ShowSpinner(3);
//         Console.WriteLine();
//         Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
//         ShowSpinner(4);
//     }

//     public void ShowSpinner(int seconds)
//     {
//         List<string> spinnerFrames = new List<string> { "|", "/", "-", "\\" };
//         DateTime endTime = DateTime.Now.AddSeconds(seconds);
//         int frameIndex = 0;

//         while (DateTime.Now < endTime)
//         {
//             string currentFrame = spinnerFrames[frameIndex];
//             Console.Write(currentFrame);
//             Thread.Sleep(250);
//             Console.Write("\b \b");

//             frameIndex = (frameIndex + 1) % spinnerFrames.Count;
//         }
//     }

//     public void ShowCountDown(int seconds)
//     {
//         for (int remaining = seconds; remaining > 0; remaining--)
//         {
//             Console.Write(remaining);
//             Thread.Sleep(1000);
//             Console.Write("\b \b");
//         }
//     }
// }


using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
        _duration = 0;
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine() ?? "20");

        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }

    public void ShowSpinner(int seconds)
    {
        DateTime fallbackEnd = DateTime.Now.AddSeconds(seconds);
        ShowSpinnerUntil(fallbackEnd);
    }

    // Stops early if the activity deadline is reached first
    public void ShowSpinnerUntil(DateTime activityEndTime)
    {
        List<string> spinnerFrames = new List<string> { "|", "/", "-", "\\" };
        int frameIndex = 0;

        while (DateTime.Now < activityEndTime)
        {
            string currentFrame = spinnerFrames[frameIndex];
            Console.Write(currentFrame);

            DateTime stepEnd = DateTime.Now.AddMilliseconds(250);
            while (DateTime.Now < stepEnd && DateTime.Now < activityEndTime)
            {
                Thread.Sleep(25);
            }

            Console.Write("\b \b");
            frameIndex = (frameIndex + 1) % spinnerFrames.Count;
        }
    }

    public void ShowCountDown(int seconds)
    {
        DateTime fallbackEnd = DateTime.Now.AddSeconds(seconds);
        ShowCountDownUntil(seconds, fallbackEnd);
    }

    // Counts down second by second, stopping immediately at activityEndTime
    public void ShowCountDownUntil(int maxSeconds, DateTime activityEndTime)
    {
        for (int remaining = maxSeconds; remaining > 0; remaining--)
        {
            if (DateTime.Now >= activityEndTime)
            {
                break;
            }

            Console.Write(remaining);

            DateTime secondEnd = DateTime.Now.AddSeconds(1);
            while (DateTime.Now < secondEnd && DateTime.Now < activityEndTime)
            {
                Thread.Sleep(50);
            }

            Console.Write("\b \b");
        }
    }
}