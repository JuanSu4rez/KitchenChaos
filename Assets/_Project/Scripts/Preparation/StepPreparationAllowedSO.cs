using System.Collections.Generic;
using _Project.Scripts;
using UnityEngine;

[CreateAssetMenu(fileName = "StepPreparationAllowedSO", menuName = "MY SCRIPTABLE OBJECTS/StepPreparationAllowedSO")]
public class StepPreparationAllowedSO : ScriptableObject
{
    [SerializeField]
    public List<IngredientContainerInteractionsRules> allowedInteractions;
}