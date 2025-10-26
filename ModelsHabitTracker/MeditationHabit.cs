using SvuTicF24Ipg203_____HabitTracker.Abstracts;

namespace SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker
{
    public class MeditationHabit : AbstractBase
    {
        public MeditationHabit(string name) : base(name) { }

        public override string GetHabitType() => "Meditation";

        public override void CompleteDay()
        {
            base.CompleteDay(); 
        }
    }
}