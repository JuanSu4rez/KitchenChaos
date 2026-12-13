using UnityEngine;

namespace _Project.Scripts
{
    public class KitchenObjectInteractionResolver
    {
        public static void ResolveInteraction(KitchenObject target, KitchenObject origin)
        {
            // Implement the logic to resolve interaction between two kitchen objects
            // This could involve combining ingredients, transferring items, etc.
            
            if (origin is Ingredient ingredient && target.TryGetComponent(out IngredientsContainer container))
            {
                if (container.TryAddIngredient(ingredient))
                {
                    return;
                }
            }
            if (target is Ingredient ingredient2 && origin.TryGetComponent(out IngredientsContainer container2))
            {
                if (container2.TryAddIngredient(ingredient2))
                {
                    return;
                }
            }
            if(target is Kitchenware kitchenware1 && origin is Kitchenware kitchenware2)
            {
                Debug.Log("Kitchenware interaction not implemented yet.");
            }
        }
    }
}