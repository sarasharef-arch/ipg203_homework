using SvuTicF24Ipg203_____HabitTracker.Abstracts;

namespace SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker
{
    public class ReadingHabit : AbstractBase
    {
        public ReadingHabit(string name) : base(name) { }

        public override string GetHabitType() => "Reading";

        public override void CompleteDay()
        {
            base.CompleteDay(); 
        }
    }
}