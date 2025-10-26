using System;
using SvuTicF24Ipg203_____HabitTracker.Services;
using SvuTicF24Ipg203_____HabitTracker.Validators;
using SvuTicF24Ipg203_____HabitTracker.Abstracts;
using SvuTicF24Ipg203_____HabitTracker.ModelsHabitTracker;

namespace SvuTicF24Ipg203_____HabitTracker.UI
{
    // simple beginner-style console UI
    public class ConsoleUI
    {
        private HabitTracker mgr;

        public ConsoleUI(HabitTracker manager)
        {
            mgr = manager;
        }

        public void Run()
        {
            while (true)
            {
                ShowMenu();
                var raw = Console.ReadLine();
                var o = (raw ?? "").Trim().ToLower();
                if (o == "0" || o == "exit")
                {
                    mgr.Save();
                    Console.WriteLine("bye");
                    break;
                }

                if (o == "1" || o == "show")
                {
                    mgr.ShowAll();
                    continue;
                }

                if (o == "2" || o == "add")
                {
                    DoAdd();
                    continue;
                }

                if (o == "3" || o == "do" || o == "complete")
                {
                    DoComplete();
                    continue;
                }

                if (o == "4" || o == "miss")
                {
                    DoMiss();
                    continue;
                }

                if (o == "5" || o == "remove")
                {
                    DoRemove();
                    continue;
                }

                if (o == "6" || o == "stats")
                {
                    mgr.Stats();
                    continue;
                }

                if (o == "7" || o == "save")
                {
                    mgr.Save();
                    Console.WriteLine("saved");
                    continue;
                }

                if (o == "8" || o == "rename")
                {
                    DoRename();
                    continue;
                }

                if (o == "9" || o == "details")
                {
                    DoDetails();
                    continue;
                }

                if (o == "l" || o == "load")
                {
                    mgr.Load();
                    Console.WriteLine("loaded");
                    continue;
                }

                if (o == "r" || o == "reset")
                {
                    DoReset();
                    continue;
                }

                Console.WriteLine("unknown command");
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1 show");
            Console.WriteLine("2 add");
            Console.WriteLine("3 do (complete)");
            Console.WriteLine("4 miss");
            Console.WriteLine("5 remove");
            Console.WriteLine("6 stats");
            Console.WriteLine("7 save");
            Console.WriteLine("8 rename");
            Console.WriteLine("9 details");
            Console.WriteLine("L load");
            Console.WriteLine("R reset stats");
            Console.WriteLine("0 exit");
            Console.Write("choose: ");
        }

        private void DoAdd()
        {
            Console.Write("type 1 ex 2 rd 3 med: ");
            var t = Console.ReadLine();
            Console.Write("name: ");
            var name = Console.ReadLine();
            if (!Validator.ValidateName(name))
            {
                Console.WriteLine("bad name");
                return;
            }

            AbstractBase h = null;
            if (t == "1")
            {
                h = new ExerciseHabit(name);
            }
            else if (t == "2")
            {
                h = new ReadingHabit(name);
            }
            else if (t == "3")
            {
                h = new MeditationHabit(name);
            }
            else
            {
                Console.WriteLine("bad type");
                return;
            }

            mgr.Add(h);
            Console.WriteLine("added");
        }

        private int AskIndex()
        {
            mgr.ShowAll();
            Console.Write("idx: ");
            var s = Console.ReadLine();
            int.TryParse(s, out int idx);
            return idx;
        }

        private void DoComplete()
        {
            var idx = AskIndex();
            var h = mgr.GetByIndex(idx);
            if (h == null)
            {
                Console.WriteLine("no");
                return;
            }

            h.CompleteDay();
            Console.WriteLine("done " + h.Name);
        }

        private void DoMiss()
        {
            var idx = AskIndex();
            var h = mgr.GetByIndex(idx);
            if (h == null)
            {
                Console.WriteLine("no");
                return;
            }

            h.MissDay();
            Console.WriteLine("missed " + h.Name);
        }

        private void DoRemove()
        {
            var idx = AskIndex();
            if (mgr.RemoveAt(idx))
            {
                Console.WriteLine("removed");
            }
            else
            {
                Console.WriteLine("err");
            }
        }

        private void DoRename()
        {
            var idx = AskIndex();
            var h = mgr.GetByIndex(idx);
            if (h == null)
            {
                Console.WriteLine("no");
                return;
            }

            Console.Write("new name: ");
            var newName = Console.ReadLine();
            if (!Validator.ValidateName(newName))
            {
                Console.WriteLine("bad name");
                return;
            }

            h.Name = newName;
            Console.WriteLine("renamed");
        }

        private void DoDetails()
        {
            var idx = AskIndex();
            var h = mgr.GetByIndex(idx);
            if (h == null)
            {
                Console.WriteLine("no");
                return;
            }

            h.DisplayInfo();
        }

        private void DoReset()
        {
            var idx = AskIndex();
            var h = mgr.GetByIndex(idx);
            if (h == null)
            {
                Console.WriteLine("no");
                return;
            }

            h.ResetStats();
            Console.WriteLine("reset");
        }
    }
}
