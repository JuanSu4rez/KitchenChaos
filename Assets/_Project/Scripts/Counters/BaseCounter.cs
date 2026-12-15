using System;
using NUnit.Framework;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using static _Project.Scripts.KitchenObjectInteractionResolver;

namespace _Project.Scripts
{
    public abstract class BaseCounter : MonoBehaviour, IInteractable, IKitchenObjectParent, ICanStartAFire
    {
        [SerializeField] private Transform attachmentPoint;
        [SerializeField] private KitchenObject kitchenObject;
        [SerializeField] private ParticleSystem fireParticles;
        [SerializeField] private float firePropagationDelay = 5f;
        private float TimeOfFireStart;
        [SerializeField] private bool isOnFire;
        public bool IsOnFire { get => isOnFire; set => isOnFire = value; }

        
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

        public KitchenObject GetKitchenObject() => kitchenObject;

        public virtual void ClearKitchenObject() => SetKitchenObject(null);
        
        public bool HasAnObject() => kitchenObject != null;

        public abstract void Interact(Player interactor);

        public void StartFire()
        {
            IsOnFire = true;
            TimeOfFireStart = Time.time;
            fireParticles.gameObject.SetActive(true);
            fireParticles.Play();
        } 
        
        // TODO - Call when implementing the fire extinguishing mechanic
        public void StopFire()
        {
            IsOnFire = false;
            fireParticles.Stop();
            fireParticles.gameObject.SetActive(false);
        }
        
        public void PropagateFire()
        {
            Debug.Log("Propagating fire");
            //TODO - After some time, the fire will propagate to the counters around,
            // raycasting to find the counters around and start their fire as well
            
            const float interactionDistance = 2f;
            RaycastHit[] hitsOnRight = Physics.RaycastAll(transform.position, transform.right, interactionDistance);
            foreach (var hitOnRight in hitsOnRight)
            {
                if (hitOnRight.transform == transform)
                {
                    continue;
                }
                if (hitOnRight.transform.TryGetComponent(out BaseCounter counter))
                {
                    if(counter.TryGetComponent(out ICanStartAFire fireStarter))
                        fireStarter.StartFire();
                }
            }
            RaycastHit[] hitsOnLeft = Physics.RaycastAll(transform.position, -transform.right, interactionDistance);
            foreach (var hitOnLeft in hitsOnLeft)
            {
                if (hitOnLeft.transform == transform)
                {
                    continue;
                }
                if (hitOnLeft.transform.TryGetComponent(out BaseCounter counter))
                {
                    if(counter.TryGetComponent(out ICanStartAFire fireStarter))
                        fireStarter.StartFire();
                }
            }
            Debug.Log("Propagating fire END");
        }

        public void Update()
        {
            if(!IsOnFire)
                return;
            
            Debug.Log("Waiting to propagate fire...");
            if (Time.time >= TimeOfFireStart + firePropagationDelay)
                PropagateFire();
        }
    }
}
