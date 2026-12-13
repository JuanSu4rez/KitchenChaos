using System;

namespace _Project.Scripts
{
    public class ChoppingTask : KitchenTask
    {
        public event EventHandler OnChoppingCompletedEvent;
        public ChoppingTask(float f = 1f) : base(KitchenTaskTypes.Chop) { }

        public override void AddProgress(float amount)
        {
            base.AddProgress(amount);
            NotifyProgressChanged();
            
            if(IsCompleted())
            {
                OnChoppingCompletedEvent?.Invoke(this, EventArgs.Empty);
                Reset();
            }
        }
        
        private void Reset()
        {
            _progress = 0f;
        }
    }
}