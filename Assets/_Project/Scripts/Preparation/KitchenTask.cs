using System;
using UnityEngine;

namespace _Project.Scripts
{
    public abstract class KitchenTask
    {
        protected readonly float _totalEffort = 1f;
        protected float _progress;
        private KitchenTaskTypes _Type;
        
        public event EventHandler<ProgressChangedEventArgs> OnProgressChanged;
        public event EventHandler OnTaskCompleted;
        
        public class ProgressChangedEventArgs : EventArgs { public float progressNormalized; }
        
        public KitchenTaskTypes Type => _Type;
        public KitchenTask(KitchenTaskTypes type) => _Type = type;
        
        public float ProgressNormalized => _progress / _totalEffort;

        public bool IsCompleted() => !IsInProgress();
        
        public bool IsInProgress() => _progress > 0f && _progress < _totalEffort;
        
        public virtual void AddProgress(float amount)
        {
            _progress += amount;
            NotifyProgressChanged();
            if (_progress >= _totalEffort)
            {
                _progress = _totalEffort;
                NotifyTaskCompleted();
            }
        }

        public void NotifyProgressChanged() => 
            OnProgressChanged?.Invoke(this, new ProgressChangedEventArgs { progressNormalized = ProgressNormalized });
        
        public void NotifyTaskCompleted() => 
            OnTaskCompleted?.Invoke(this, EventArgs.Empty);
        
    }
}