using UnityEngine;
using static IngredientTransformationManager;

namespace _Project.Scripts
{
    public class FryingPan : Cookware
    {
        public void Awake()
        {
            base.Awake();
            KitchenTask = new FryingTask();
        }

        


        // protected void ReplaceCookedIngredient(Ingredient currentIngredient, CookingTask.CookingStages stage)
        // {
        //     //TODO - replace with GetCookedPrefab
        //     if(GetManuallyPreparedPrefab(currentIngredient.GetKitchenObjectSo(),  KitchenTask.Type) is not Transform outputPrefab) 
        //         return;
        //     
        //     currentIngredient.DestroySelf();
        //     var processedIngredient = Instantiate(outputPrefab, GetParentingPoint(), false);
        //     IngredientsContainer.GetIngredients().Add(processedIngredient.GetComponent<Ingredient>());
        //     processedIngredient.GetComponent<KitchenObject>().transform.parent = GetParentingPoint();
        // }
    }
}