using System;
using System.Text;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _remainingPrompts;
    private Random _random;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
        _remainingPrompts = new List<string>(_prompts);
    }

    private string GetNextPrompt()
    {
        if (_remainingPrompts.Count == 0)
        {
            _remainingPrompts.AddRange(_prompts);
        }

        int selectedIndex = _random.Next(_remainingPrompts.Count);
        string chosenPrompt = _remainingPrompts[selectedIndex];
        _remainingPrompts.RemoveAt(selectedIndex);
        return chosenPrompt;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses you can to the following prompt:");
        Console.WriteLine($" --- {GetNextPrompt()} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        List<string> userItems = new List<string>();
        DateTime activityEndTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < activityEndTime)
        {
            Console.Write("> ");
            StringBuilder currentLine = new StringBuilder();

            while (DateTime.Now < activityEndTime)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

                    if (keyInfo.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        string finishedItem = currentLine.ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(finishedItem))
                        {
                            userItems.Add(finishedItem);
                        }
                        break;
                    }
                    else if (keyInfo.Key == ConsoleKey.Backspace)
                    {
                        if (currentLine.Length > 0)
                        {
                            currentLine.Length--;
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(keyInfo.KeyChar))
                    {
                        currentLine.Append(keyInfo.KeyChar);
                        Console.Write(keyInfo.KeyChar);
                    }
                }
                else
                {
                    Thread.Sleep(25);
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {userItems.Count} items!");
        DisplayEndingMessage();
    }
}