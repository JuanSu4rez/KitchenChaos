
using System.Collections.Generic;
using _Project.Scripts;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

public class IngredientTransformationManager : MonoBehaviour
{
    public static IngredientTransformationManager Instance { get; private set; }
    
    [FormerlySerializedAs("ingredientsTransformationList")] [FormerlySerializedAs("ingredientPreparationVisualsList")] 
    [SerializeField] private List<IngredientPreparationSO> ingredientsTransformations;
    private void Awake()
    {
        if (Instance != null)
        {
            Debug.Log("There is more than one IngredientTransformationManager instance");
        }
            
        Instance = this;
    }

    [CanBeNull]
    public static Transform GetManuallyPreparedPrefab(KitchenObjectSO ingredient, KitchenTaskTypes stepType)
    {   
        var outputPrefabIngredient = Instance.ingredientsTransformations
            .Find( SO => SO.ingredientInput == ingredient.prefab && SO.stepType == stepType)?.ingredientOutput;
        
        if(outputPrefabIngredient is not Transform)
            Debug.LogError($"Output not found in IngredientPreparationSO for the input ingredient: {ingredient.name} and stepType: {stepType}");
        
        return outputPrefabIngredient;
    }
    
    
    [CanBeNull]
    public static Transform GetCookedPrefab(KitchenObjectSO ingredient, KitchenTaskTypes stepType, CookingTask.CookingStages stage)
    {   
        var outputPrefabIngredient = Instance.ingredientsTransformations
            .Find( SO => SO.ingredientInput == ingredient.prefab && SO.stepType == stepType)?.ingredientOutput;
        
        if(outputPrefabIngredient is not Transform)
            Debug.LogError($"Output not found in IngredientPreparationSO for the input ingredient: {ingredient.name} and stepType: {stepType}");
        
        return outputPrefabIngredient;
    }
    
}