using System.Collections.Generic;
using UnityEngine;
using static IngredientTransformationManager;
using static KitchenObjectInteractionsManager;

namespace _Project.Scripts
{
    public class IngredientsContainer : MonoBehaviour
    {
        [SerializeField] private int maxIngredients = 1;
        [SerializeField] private Transform ingredientParentingPoint;
        private readonly List<KitchenObjectSO> allowedIngredients = new();
        private readonly List<Ingredient> Ingredients = new();
        private KitchenObject parent;

        private void Awake() => parent = GetComponent<KitchenObject>();

        private void Start()
        {
            if (parent == null || parent.GetKitchenObjectSo() == null)
                return;

            LoadAllowedIngredients(GetAllowedIngredientsPerIngredientHolder(parent.GetKitchenObjectSo()));
        }

        public void LoadAllowedIngredients(List<KitchenObjectSO> ingredients) => allowedIngredients.AddRange(ingredients);
        
        
        public void ReplaceCookedIngredient(Ingredient currentIngredient, CookingTask.CookingStages stage)
        {
            //TODO - replace with "GetCookedPrefab"
            if(GetManuallyPreparedPrefab(currentIngredient.GetKitchenObjectSo(),  KitchenTaskTypes.Fry) is not Transform outputPrefab) 
                return;
            
            var processedIngredient = Instantiate(outputPrefab, GetParentingPoint(), false);
            Ingredients[0] = processedIngredient.GetComponent<Ingredient>();
            currentIngredient.DestroySelf();
        }
        
        public bool TryAddIngredient(Ingredient ingredient)
        {
            if (!CanIngredientBeAdded(ingredient)) 
                return false;
            
            ingredient.MoveIntoContainer(ingredientParentingPoint);
            Ingredients.Add(ingredient);
            return true;
        }
         
        private bool CanIngredientBeAdded(Ingredient ingredient)
        {
            if(Ingredients.Count >= maxIngredients) 
                return false;
            
            var ingredientPrefab = ingredient.GetKitchenObjectSo().prefab;
            return allowedIngredients.Exists(allowedIngredient => allowedIngredient.prefab == ingredientPrefab);
        } 
        
        public bool HasAnyIngredients() => Ingredients.Count > 0;
        
        public List<Ingredient> GetIngredients() => Ingredients;
        public Transform GetParentingPoint() => ingredientParentingPoint;
    }
}