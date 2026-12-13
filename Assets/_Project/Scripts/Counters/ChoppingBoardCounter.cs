using System;
using UnityEngine;
using UnityEngine.Serialization;
using static KitchenObjectInteractionsManager;
using static IngredientTransformationManager;


namespace _Project.Scripts
{
    public class ChoppingBoardCounter : BaseCounter, IAlternateInteractable, IHasKitchenTask
    {
        [FormerlySerializedAs("effortPerInteraction")] 
        [SerializeField] protected float effortPerChop = 0.13f;

        public void Awake()
        {
            KitchenTask = new ChoppingTask();
            KitchenTask.OnTaskCompleted += OnChoppingCompleted;
        }

        private void OnChoppingCompleted(object sender, EventArgs e) => ReplaceChoppedIngredient();

        private void ReplaceChoppedIngredient()
        {
            if(GetManuallyPreparedPrefab(GetKitchenObject().GetKitchenObjectSo(),  KitchenTask.Type) is not Transform outputPrefab) 
                return;
            
            GetKitchenObject().DestroySelf();
            var processedIngredient = Instantiate(outputPrefab, GetParentingPoint(), false);
            processedIngredient.GetComponent<KitchenObject>().SetInteractableParent(this);
        }

        public void AlternateInteract(Player interactor)
        {
            if (GetKitchenObject() is not Ingredient ingredient || !GetAllowedIngredientsPerCounter(this).Contains(ingredient.GetKitchenObjectSo()))
                return;
            
            Chop();
        }

        private void Chop() => KitchenTask.AddProgress(effortPerChop);
        
        public override void Interact(Player interactor)
        {
            if (KitchenTask.IsInProgress())
                return;
            
            TransferKitchenObject(interactor);
        }

        public KitchenTask KitchenTask { get; set; }
    }
}