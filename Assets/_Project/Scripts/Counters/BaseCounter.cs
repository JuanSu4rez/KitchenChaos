using System;
using UnityEngine;
using static _Project.Scripts.KitchenObjectInteractionResolver;

namespace _Project.Scripts
{
    public abstract class BaseCounter : MonoBehaviour, IInteractable, IKitchenObjectParent, ICanStartAFire
    {
        [SerializeField] private Transform attachmentPoint;
        [SerializeField] private KitchenObject kitchenObject;
        [SerializeField] private ParticleSystem fireParticles;
        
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

        public KitchenObject GetKitchenObject() => kitchenObject;

        public virtual void ClearKitchenObject() => SetKitchenObject(null);
        
        public bool HasAnObject() => kitchenObject != null;

        public abstract void Interact(Player interactor);

        public void StartFire()
        {
            fireParticles.gameObject.SetActive(true);
            fireParticles.Play();
        } 
        
        public void StopFire() => fireParticles.Stop();
        
    }
}
