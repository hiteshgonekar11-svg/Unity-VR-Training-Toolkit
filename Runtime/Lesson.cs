using System;

namespace Gonekar.Training
{
    [Serializable]
    public class Step
    {
        public string en, hi, target;
        public string[] answers, answersHi;
        public int correctOneBased;
        public bool Quiz => answers != null && answers.Length > 0;
        public bool Interaction => !string.IsNullOrWhiteSpace(target);
    }

    [Serializable]
    public class Lesson
    {
        public Step[] steps;
        public void Validate()
        {
            if (steps == null || steps.Length == 0) throw new ArgumentException("Lesson needs steps");
            for (int i = 0; i < steps.Length; i++)
            {
                var s = steps[i];
                void Require(bool valid, string field)
                {
                    if (!valid) throw new ArgumentException($"Step {i+1}: check {field}");
                }
                Require(s != null && !string.IsNullOrWhiteSpace(s.en) && !string.IsNullOrWhiteSpace(s.hi), "en and hi");
                if (!s.Quiz)
                {
                    Require(s.correctOneBased == 0 && !(s.answersHi?.Length > 0), "missing answers");
                    continue;
                }
                Require(!s.Interaction, "remove target from quiz");
                Require(s.answers.Length >= 2 && s.answersHi?.Length == s.answers.Length, "answer counts");
                Require(!Array.Exists(s.answers, string.IsNullOrWhiteSpace) &&
                    !Array.Exists(s.answersHi, string.IsNullOrWhiteSpace), "empty choices");
                Require(s.correctOneBased >= 1 && s.correctOneBased <= s.answers.Length, "correctOneBased");
            }
        }
    }

    public sealed class Session
    {
        readonly Step[] steps;
        readonly bool[] passed, attempted;
        public int Index { get; private set; }
        public int Count => steps.Length;
        public Step Current => steps[Index];
        public int Score { get; private set; }
        public int Total { get; }
        public bool Finished { get; private set; }
        public bool Ready => passed[Index] || (!Current.Quiz && !Current.Interaction);
        public bool Retry => attempted[Index] && !Ready;
        public Session(Lesson lesson)
        {
            lesson.Validate();
            steps = lesson.steps;
            passed = new bool[Count];
            attempted = new bool[Count];
            foreach(var s in steps) if(s.Quiz) Total++;
        }
        public bool Select(string id)
        {
            if (Finished || Ready || !Current.Interaction) return false;
            attempted[Index] = true;
            return passed[Index] = Current.target == id;
        }
        public bool Answer(int zeroBased)
        {
            if (Finished || Ready || !Current.Quiz || zeroBased < 0 || zeroBased >= Current.answers.Length) return false;
            bool correct = zeroBased + 1 == Current.correctOneBased;
            if (!attempted[Index] && correct) Score++;
            attempted[Index] = true;
            return passed[Index] = correct;
        }
        public bool Next()
        {
            if (Finished || !Ready) return false;
            if (Index == Count - 1) Finished = true;
            else Index++;
            return true;
        }
        public bool Previous()
        {
            if (Finished || Index == 0) return false;
            Index--;
            return true;
        }
    }
}
