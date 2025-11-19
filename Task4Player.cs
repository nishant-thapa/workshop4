using System;

namespace Workshop4
{
    public class Player
    {
        // Instance fields
        public string PlayerName;
        public int Level;
        public int Health;
        
        // Default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }
        
        // Parameterized constructor
        public Player(string playerName, int level, int health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }
    }
}