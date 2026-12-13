using System.Collections.Generic;
using _Project.Scripts;
using UnityEngine;
using UnityEngine.Serialization;

[System.Serializable]
public class KitchenObjectsInteractionRules
{
    [FormerlySerializedAs("_ingredientsContainer")] 
    [SerializeField] private KitchenObjectSO _container;
    [SerializeField] private List<KitchenObjectSO> _allowedIngredients;
    
    public List<KitchenObjectSO> GetAllowedIngredients() => _allowedIngredients;
}