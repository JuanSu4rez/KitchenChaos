using System;
using UnityEngine;

namespace _Project.Scripts
{
    [Serializable]
    public abstract class CookingTask : KitchenTask
    {
        public event EventHandler<StageChangedEventArgs> OnCookingStageChangedEventHandler;
        
        public class StageChangedEventArgs : EventArgs
        {
            public CookingStages currentStage;
        }
        
        public enum CookingStages
        {
            Raw,
            Prepared,
            Burned,
            OnFire
        }
        
        private KitchenTaskTypes _type;
        private CookingStages _currentStage = CookingStages.Raw;

        public CookingTask(KitchenTaskTypes type) : base(type) => _type = type;
        
        public KitchenTaskTypes GetStepType() => _type;
        public CookingStages CurrentStage => _currentStage;

        public override void AddProgress(float amount)
        {
            // Debug.Log($"Still receiving heat");
            // base.AddProgress(amount);
            _progress += amount;
            NotifyProgressChanged();
            // NotifyProgressChanged();
            
            if(_progress >= _totalEffort)
            {
                if (_currentStage == CookingStages.Raw)
                {
                    _currentStage = CookingStages.Prepared;
                    OnCookingStageChangedEventHandler?.Invoke(this, new StageChangedEventArgs { currentStage = _currentStage });
                    Debug.Log("CookingTask - Cooked");
                }
            }
            
            if(_progress > _totalEffort * 2f)
            {
                if (_currentStage == CookingStages.Prepared)
                {
                    _currentStage = CookingStages.Burned;
                    OnCookingStageChangedEventHandler?.Invoke(this, new StageChangedEventArgs { currentStage = _currentStage });
                    Debug.Log("CookingTask - Burned");
                }
            }
            
            if(_progress > _totalEffort * 3f)
            {
                if (_currentStage == CookingStages.Burned)
                {
                    _currentStage = CookingStages.OnFire;
                    OnCookingStageChangedEventHandler?.Invoke(this, new StageChangedEventArgs { currentStage = _currentStage });
                    Debug.Log("CookingTask - On Fire");
                }
            }
            
        }
    }

    

}
