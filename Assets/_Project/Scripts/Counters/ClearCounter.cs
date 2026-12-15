using UnityEngine;

namespace _Project.Scripts
{

    public class ClearCounter : BaseCounter
    {
        [SerializeField] private KitchenObjectSO kitchenObjectSo;
        
        public void Start() => SpawnKitchenObject();

        private void SpawnKitchenObject()
        {
            if (kitchenObjectSo is null)
                return;
            
            Transform kitchenObjectTransform = Instantiate(kitchenObjectSo.prefab, GetParentingPoint());
            kitchenObjectTransform.GetComponent<KitchenObject>().SetInteractableParent(this);
        }

        public override void Interact(Player interactor)
        {
            TransferKitchenObject(interactor);
        }
    }
}
