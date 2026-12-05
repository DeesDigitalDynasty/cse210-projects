using System;

// Exceeding requirements:
// I added a player level rank and progression calculated from the total score(leveling up the player after evry 500 points) The rank titles include Novice, Apprentice, Seasoned Seeker and Legend


class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}