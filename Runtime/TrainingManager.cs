using System;
using UnityEngine;
using UnityEngine.Events;

namespace Gonekar.Training
{
    public sealed class TrainingManager : MonoBehaviour
    {
        public TextAsset lesson;
        public bool hindi;
        public UnityEvent changed = new UnityEvent();
        public UnityEvent completed = new UnityEvent();
        public Session State { get; private set; }
        public string Prompt => hindi ? State.Current.hi : State.Current.en;
        public string[] Choices => hindi ? State.Current.answersHi : State.Current.answers;
        void Start() { if (State == null) Restart(); }
        public void Restart()
        {
            if (!lesson) throw new InvalidOperationException("Assign a lesson JSON asset.");
            State = new Session(JsonUtility.FromJson<Lesson>(lesson.text) ??
                throw new ArgumentException("Empty lesson"));
            changed.Invoke();
        }
        public void ToggleLanguage() { hindi = !hindi; changed.Invoke(); }
        public void Select(string id) { State.Select(id); changed.Invoke(); }
        public void Answer(int index) { State.Answer(index); changed.Invoke(); }
        public void Previous() { if (State.Previous()) changed.Invoke(); }
        public void Next()
        {
            if (!State.Next()) return;
            bool done = State.Finished;
            changed.Invoke();
            if (done) completed.Invoke();
        }
    }
}
