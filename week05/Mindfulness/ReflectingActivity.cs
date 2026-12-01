using System;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _remainingPrompts;
    private List<string> _questions;
    private List<string> _remainingQuestions;
    private Random _random;

    public ReflectingActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life."
        )
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };
        _remainingPrompts = new List<string>(_prompts);

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
        _remainingQuestions = new List<string>(_questions);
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

    private string GetNextQuestion()
    {
        if (_remainingQuestions.Count == 0)
        {
            _remainingQuestions.AddRange(_questions);
        }

        int selectedIndex = _random.Next(_remainingQuestions.Count);
        string chosenQuestion = _remainingQuestions[selectedIndex];
        _remainingQuestions.RemoveAt(selectedIndex);
        return chosenQuestion;
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {GetNextPrompt()} ---");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.Clear();

        DateTime activityEndTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < activityEndTime)
        {
            Console.Write($"> {GetNextQuestion()} ");

            DateTime questionPauseEnd = DateTime.Now.AddSeconds(8);
            DateTime effectivePauseEnd = questionPauseEnd < activityEndTime ? questionPauseEnd : activityEndTime;
            ShowSpinnerUntil(effectivePauseEnd);

            Console.WriteLine();
        }

        DisplayEndingMessage();
    }
}