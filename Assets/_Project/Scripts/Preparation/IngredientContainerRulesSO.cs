using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientContainerRulesSO", menuName = "MY SCRIPTABLE OBJECTS/IngredientContainerRulesSO")]
public class IngredientContainerRulesSO : ScriptableObject
{
    [SerializeField]
    public List<KitchenObjectsInteractionRules> IngredientsAndContainersRules;
}