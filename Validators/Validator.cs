using System;

namespace SvuTicF24Ipg203_____HabitTracker.Validators
{
    public static class Validator
    {
        public static bool ValidateName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length >= 3;
        }

        public static bool ValidateStreak(int streak)
        {
            return streak >= 0;
        }
    }
}