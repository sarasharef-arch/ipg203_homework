using System;
using SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker;
using SvuTicF24Ipg203_____HabitTracker.Services;
using SvuTicF24Ipg203_____HabitTracker.Validators;
using SvuTicF24Ipg203_____HabitTracker.Abstracts;
using SvuTicF24Ipg203_____HabitTracker.UI;

namespace SvuTicF24Ipg203_____HabitTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var mgr = new HabitTracker();

            if (mgr.list.Count == 0)
            {
                var e = new ExerciseHabit("Run");
                var r = new ReadingHabit("Book");
                e.Streak = 5; e.BestStreak = 5; e.TotalDays = 5; e.LastCompleted = DateTime.Today;
                r.Streak = 3; r.BestStreak = 3; r.TotalDays = 3; r.LastCompleted = DateTime.Today.AddDays(-1);
                mgr.Add(e); mgr.Add(r);
            }

            var ui = new ConsoleUI(mgr);
            ui.Run();
        }
    }
}
