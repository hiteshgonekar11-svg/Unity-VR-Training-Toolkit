using UnityEngine;

namespace Gonekar.Training
{
    public sealed class TrainingTarget : MonoBehaviour
    {
        public TrainingManager manager;
        public string targetId;
        // Bind a Button click or XR Select Entered event to this method.
        public void Activate()
        {
            if (manager && manager.State != null) manager.Select(targetId);
        }
    }
}
