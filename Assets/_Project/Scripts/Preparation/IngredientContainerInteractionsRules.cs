using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Project.Scripts
{
    [System.Serializable]
    public class IngredientContainerInteractionsRules
    {
        [FormerlySerializedAs("_ingredient")] 
        [SerializeField] private KitchenObjectSO _ingredientHolder;
        
        [SerializeField] private List<KitchenObjectSO> _allowedIngredients;
        
        public KitchenObjectSO GetIngredientHolder() => _ingredientHolder;
        public List<KitchenObjectSO> GetAllowedIngredients() => _allowedIngredients;
    }
}