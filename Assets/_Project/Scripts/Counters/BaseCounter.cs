using System;
using UnityEngine;
using static _Project.Scripts.KitchenObjectInteractionResolver;

namespace _Project.Scripts
{
    public abstract class BaseCounter : MonoBehaviour, IInteractable, IKitchenObjectParent
    {
        [SerializeField] private Transform attachmentPoint;
        [SerializeField] private KitchenObject kitchenObject;
        private Flammable _flammable;
        
        public void TransferKitchenObject(Player interactor)
        {
            //PLayer takes the object from the counter
            if (!interactor.HasAnObject())
            {
                if (HasAnObject())
                {
                    GetKitchenObject().SetInteractableParent(interactor);
                }
                return;
            }

            //Counter takes the object from the player
            if (!HasAnObject())
            {
                if(IsOnFire)
                    return;
                
                interactor.GetKitchenObject().SetInteractableParent(this);
                return;
            }
            
            ResolveInteraction(GetKitchenObject(), interactor.GetKitchenObject());
        }

        public Transform GetParentingPoint() => attachmentPoint;

        public virtual void SetKitchenObject(KitchenObject obj)
        {
            if (kitchenObject == obj)
                return;

            kitchenObject = obj;
        }
        
        public bool IsOnFire => (_flammable ??= GetComponent<Flammable>()) is not null && _flammable.IsOnFire;

        public KitchenObject GetKitchenObject() => kitchenObject;

        public virtual void ClearKitchenObject() => SetKitchenObject(null);
        
        public bool HasAnObject() => kitchenObject != null;

        public abstract void Interact(Player interactor);
    }
}
