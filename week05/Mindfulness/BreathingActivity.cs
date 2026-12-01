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

        DateTime activityEndTime = DateTime.Now.AddSeconds(GetDuration());
        bool isBreatheIn = true;

        while (DateTime.Now < activityEndTime)
        {
            Console.WriteLine();
            if (isBreatheIn)
            {
                AnimateBreathPhase("Breathe in...", 4, activityEndTime, true);
            }
            else
            {
                AnimateBreathPhase("Breathe out...", 6, activityEndTime, false);
            }

            Console.WriteLine();
            isBreatheIn = !isBreatheIn;
        }

        DisplayEndingMessage();
    }

    // Grows a visual bar/dots quickly at first and slows down toward the end of the breath
    private void AnimateBreathPhase(string label, int phaseSeconds, DateTime activityEndTime, bool isExpanding)
    {
        int totalSteps = 12;
        DateTime phaseStart = DateTime.Now;
        DateTime phaseEnd = phaseStart.AddSeconds(phaseSeconds);

        Console.Write($"{label} ");

        for (int step = 1; step <= totalSteps; step++)
        {
            if (DateTime.Now >= activityEndTime || DateTime.Now >= phaseEnd)
            {
                break;
            }

            // Ease-out curve (0.0 to 1.0): fast progress early, slow progress near the end
            double progress = (double)step / totalSteps;
            double easedProgress = 1.0 - Math.Pow(1.0 - progress, 2.0);

            int maxSymbols = 10;
            int symbolCount = isExpanding
                ? Math.Max(1, (int)Math.Round(easedProgress * maxSymbols))
                : Math.Max(1, (int)Math.Round((1.0 - easedProgress) * maxSymbols));

            string visualMeter = new string('~', symbolCount);
            Console.Write($"\r{label} [{visualMeter.PadRight(maxSymbols)}]   ");

            // Target time for this step using an ease-in schedule so steps get slower toward the end
            double stepFraction = (double)step / totalSteps;
            double targetOffsetSeconds = phaseSeconds * Math.Pow(stepFraction, 1.5);
            DateTime stepTargetTime = phaseStart.AddSeconds(targetOffsetSeconds);
            DateTime stopAt = stepTargetTime < activityEndTime ? stepTargetTime : activityEndTime;

            while (DateTime.Now < stopAt)
            {
                Thread.Sleep(25);
            }
        }
    }
}