using UnityEngine;
using static _Project.Scripts.CookingTask;

namespace _Project.Scripts
{
    public abstract class Cookware : Kitchenware, IHasKitchenTask
    {
        ICanStartAFire heatSource;
        private void Start() => ((CookingTask)KitchenTask).OnCookingStageChangedEventHandler += OnCookingStageChanged;
        public virtual void AddHeat(float heatAmount, ICanStartAFire heatSource)
        {
            if (!HasAnyIngredients())
                return;
        
            KitchenTask.AddProgress(heatAmount);
            if (heatSource != null && this.heatSource != heatSource)
            {
                this.heatSource = heatSource;
            }
        }
        
        private void OnCookingStageChanged(object sender, StageChangedEventArgs e)
        {
            ReplaceCookedIngredient(IngredientsContainer.GetIngredients()[0], e.currentStage);
            if (e.currentStage == CookingStages.Burned)
            {
                heatSource?.StartFire();
            }
        } 

        private void ReplaceCookedIngredient(Ingredient getIngredient, CookingStages eCurrentStage) => 
            IngredientsContainer.ReplaceCookedIngredient(getIngredient, eCurrentStage);
        
        public KitchenTask KitchenTask { get; set; }
    }
}