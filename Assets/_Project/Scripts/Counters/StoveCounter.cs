using UnityEngine;

namespace _Project.Scripts
{
    public class StoveCounter : BaseCounter
    {
        private Flammable _flammable;

        //Initial cookware to spawn on the stove counter
        [SerializeField] private KitchenObjectSO kitchenObjectSo;

        //TODO - ADD A PROPER WAY TO SELECT A COOKWARE 
        public void Start() => SpawnFryingPan();
        
        private void SpawnFryingPan()
        {
            if (kitchenObjectSo is null)
                return;
            
            Transform kitchenObjectTransform = Instantiate(kitchenObjectSo.prefab, GetParentingPoint());
            kitchenObjectTransform.GetComponent<KitchenObject>().SetInteractableParent(this);
        }

        public override void Interact(Player interactor) => TransferKitchenObject(interactor);
        
        private void InductHeat(Cookware cookware) => cookware.AddHeat(0.12f * Time.deltaTime, _flammable);

        private void Awake() => _flammable = GetComponent<Flammable>();

        public void Update()
        {
            if (GetKitchenObject() is Cookware cookware)
                InductHeat(cookware);
        }
    }
}