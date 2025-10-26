using SvuTicF24Ipg203_____HabitTracker.Interfaces;
using System;

namespace SvuTicF24Ipg203_____HabitTracker.Abstracts
{
    public abstract class AbstractBase : IBase
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Streak { get; set; }
        public int BestStreak { get; set; }
        public int TotalDays { get; set; }
        public DateTime LastCompleted { get; set; }

        public AbstractBase()
        {
            Id = Guid.NewGuid();
            Name = "";
            Streak = 0;
            BestStreak = 0;
            TotalDays = 0;
            LastCompleted = DateTime.MinValue;
        }

        protected AbstractBase(string name) : this()
        {
            Name = name;
        }

        public virtual void CompleteDay()
        {
            // very simple/rough logic, written like a beginner
            var td = DateTime.Today;
            if (LastCompleted != DateTime.MinValue && LastCompleted.Date == td)
            {
                Console.WriteLine("Already done today -> " + Name);
                return;
            }

            int days = 9999;
            try { days = (td - LastCompleted.Date).Days; } catch { days = 9999; }

            if (LastCompleted == DateTime.MinValue || days != 1)
            {
                Streak = 1; // reset or start
            }
            else
            {
                Streak = Streak + 1; // continue
            }

            TotalDays = TotalDays + 1;
            if (Streak > BestStreak) BestStreak = Streak;

            LastCompleted = DateTime.Now;

            if (Streak > 0 && Streak % 7 == 0)
            {
                Console.WriteLine("*** woo! " + Name + " 7 days! ***");
            }
        }

        public void MissDay()
        {
            // crude reset
            Streak = 0;
        }

        public void ResetStats()
        {
            Streak = 0; BestStreak = 0; TotalDays = 0; LastCompleted = DateTime.MinValue;
        }

        public abstract string GetHabitType();

        public virtual void DisplayInfo()
        {
            var last = LastCompleted == DateTime.MinValue ? "never" : LastCompleted.ToString("yyyy-MM-dd");
            Console.WriteLine("[" + GetHabitType() + "] " + Name + " id:" + Id + " S:" + Streak + " B:" + BestStreak + " T:" + TotalDays + " L:" + last);
        }
    }
}