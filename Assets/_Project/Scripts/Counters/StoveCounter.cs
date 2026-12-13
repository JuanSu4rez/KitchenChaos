using System;
using UnityEngine;

namespace _Project.Scripts
{
    public class StoveCounter : BaseCounter
    {
        //Initial cookware to spawn on the stove counter
        [SerializeField] private KitchenObjectSO kitchenObjectSo;

        //TODO - ADD A PROPER WAY TO SELECT A COOKWARE 
        public void Start() => SpawnFryingPan();
        
        private void SpawnFryingPan()
        {
            if (GetKitchenObject() != null)
                return;
            
            if(kitchenObjectSo.prefab.GetComponent(typeof(Cookware)) == null)
                throw new Exception("Prefab is not a Cookware");
            
            Transform kitchenObjectTransform = Instantiate(kitchenObjectSo.prefab, GetParentingPoint());
            kitchenObjectTransform.GetComponent<KitchenObject>().SetInteractableParent(this);
        }

        public override void Interact(Player interactor) => TransferKitchenObject(interactor);
        
        private void InductHeat(Cookware cookware) => cookware.AddHeat(0.12f * Time.deltaTime, this);

        public void Update()
        {
            if (GetKitchenObject() is Cookware cookware)
            {
                InductHeat(cookware);
                
            }
        }
    }
}