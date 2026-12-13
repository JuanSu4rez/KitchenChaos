using System.Collections.Generic;
using _Project.Scripts;
using UnityEngine;
using UnityEngine.Serialization;

public class KitchenObjectInteractionsManager : MonoBehaviour
{
    // Ingredient containers (ingredients that can hold other ingredients) and cookware (pots, pans, etc.)
    [FormerlySerializedAs("allowedInteractions")] 
    [SerializeField] public List<IngredientContainerInteractionsRules> allowedIngredientContainerInteractions;
    
    // Counters that can process ingredients (chopping boards, stoves, etc.) and the ingredients they can process
    [SerializeField] public List<CounterInteractionsRules> allowedCounterInteractions;
    
    public static KitchenObjectInteractionsManager Instance { get; private set; }

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null)
        {
            Debug.Log("There is more than one IngredientsInteractionsManager instance");
        }
            
        Instance = this;
    }
    
    public static List<KitchenObjectSO> GetAllowedIngredientsPerCounter(BaseCounter counter)
    {
        var result = Instance.allowedCounterInteractions.Find(i => i.GetCounter() == counter);
        return result != null ? result.GetAllowedIngredients() : new List<KitchenObjectSO>();
    }
    
    public static List<KitchenObjectSO> GetAllowedIngredientsPerIngredientHolder(KitchenObjectSO ingredientHolder)
    {
        var result = Instance.allowedIngredientContainerInteractions.Find(i => i.GetIngredientHolder() == ingredientHolder);
        return result != null ? result.GetAllowedIngredients() : new List<KitchenObjectSO>();
    }
}