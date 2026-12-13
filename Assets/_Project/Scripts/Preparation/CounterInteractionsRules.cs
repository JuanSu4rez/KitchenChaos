using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Project.Scripts
{
    [System.Serializable]
    public class CounterInteractionsRules
    {
        [SerializeField] private BaseCounter _interactionCounter;
        
        [SerializeField] private List<KitchenObjectSO> _allowedIngredients;
        
        public BaseCounter GetCounter() => _interactionCounter;
        public List<KitchenObjectSO> GetAllowedIngredients() => _allowedIngredients;
    }
}