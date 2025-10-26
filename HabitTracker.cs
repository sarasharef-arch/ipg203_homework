using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SvuTicF24Ipg203_____HabitTracker.Abstracts;
using SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker;

namespace SvuTicF24Ipg203_____HabitTracker.Services
{
    public class HabitTracker
    {
        public List<AbstractBase> list = new List<AbstractBase>();
        public static int total = 0;
        string datafile;

        public HabitTracker()
        {
            datafile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data.txt");
            Load();
        }

        public void Add(AbstractBase h)
        {
            list.Add(h);
            total = list.Count;
        }

        public bool RemoveAt(int i)
        {
            if (i < 0 || i >= list.Count) return false;
            list.RemoveAt(i);
            total = list.Count;
            return true;
        }

        public AbstractBase GetByIndex(int i)
        {
            if (i < 0 || i >= list.Count) return null;
            return list[i];
        }

        public void ShowAll()
        {
            for (int i = 0; i < list.Count; i++)
            {
                var h = list[i];
                var last = "never";
                try { if (h.LastCompleted != DateTime.MinValue) last = h.LastCompleted.ToString("yyyy-MM-dd"); } catch { last = "never"; }
                Console.WriteLine("[" + i + "] " + h.GetHabitType() + " - " + h.Name + " - S:" + h.Streak + " - L:" + last);
            }
        }

        public void Save()
        {
            try
            {
                using (var w = new StreamWriter(datafile))
                {
                    foreach (var h in list)
                    {
                        var ticks = 0L;
                        try { ticks = h.LastCompleted.Ticks; } catch { ticks = 0; }
                        w.WriteLine(h.GetHabitType() + "|" + h.Id + "|" + h.Name + "|" + h.Streak + "|" + h.BestStreak + "|" + h.TotalDays + "|" + ticks);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("save error: " + e.Message);
            }
        }

        public void Load()
        {
            list.Clear();
            if (!File.Exists(datafile)) return;
            try
            {
                var lines = File.ReadAllLines(datafile);
                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i];
                    var p = line.Split('|');
                    if (p.Length < 6) continue;
                    var type = p[0];
                    Guid id = Guid.NewGuid();
                    try { Guid.TryParse(p[1], out id); } catch { id = Guid.NewGuid(); }
                    var name = p[2];
                    int streak = 0; int best = 0; int totald = 0;
                    try { int.TryParse(p[3], out streak); int.TryParse(p[4], out best); int.TryParse(p[5], out totald); } catch { }

                    long ticks = 0;
                    if (p.Length > 6)
                    {
                        try { long.TryParse(p[6], out ticks); } catch { ticks = 0; }
                    }
                    DateTime last = DateTime.MinValue;
                    try { if (ticks > 0) last = new DateTime(ticks); } catch { last = DateTime.MinValue; }

                    AbstractBase h = null;
                    if (type == "Exercise") h = new ExerciseHabit(name);
                    else if (type == "Reading") h = new ReadingHabit(name);
                    else if (type == "Meditation") h = new MeditationHabit(name);
                    else h = new ExerciseHabit(name);

                    if (h != null)
                    {
                        h.Id = id;
                        h.Streak = streak;
                        h.BestStreak = best;
                        h.TotalDays = totald;
                        h.LastCompleted = last;
                        list.Add(h);
                    }
                }
                total = list.Count;
            }
            catch (Exception e)
            {
                Console.WriteLine("load error: " + e.Message);
            }
        }

        public void Stats()
        {
            if (list.Count == 0) { Console.WriteLine("no items"); return; }
            var top = list.OrderByDescending(x => x.BestStreak).First();
            var tot = 0;
            try { tot = list.Sum(x => x.TotalDays); } catch { tot = 0; }
            Console.WriteLine("count: " + list.Count);
            Console.WriteLine("top best: " + top.Name + " (" + top.BestStreak + ")");
            Console.WriteLine("total days all: " + tot);
        }
    }
}