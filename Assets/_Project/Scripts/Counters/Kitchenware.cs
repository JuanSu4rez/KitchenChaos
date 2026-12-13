using System.Collections.Generic;
using UnityEngine;
using static KitchenObjectInteractionsManager;

namespace _Project.Scripts
{
    public abstract class Kitchenware : KitchenObject, ICanHoldIngredients
    {
        public void Awake() => IngredientsContainer = GetComponent<IngredientsContainer>();
 
        public IngredientsContainer IngredientsContainer { get; private set; }
        
        public List<Ingredient> GetIngredients() => IngredientsContainer.GetIngredients();
        
        public Transform GetParentingPoint() => IngredientsContainer.GetParentingPoint();
        
        protected bool HasAnyIngredients() => IngredientsContainer != null && IngredientsContainer.HasAnyIngredients();
    }
}