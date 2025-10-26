using SvuTicF24Ipg203_____HabitTracker.Abstracts;

namespace SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker
{
    public class ExerciseHabit : AbstractBase
    {
        public ExerciseHabit(string name) : base(name) { }

        public override string GetHabitType() => "Exercise";

        public override void CompleteDay()
        {
            base.CompleteDay();
         }
    }
}