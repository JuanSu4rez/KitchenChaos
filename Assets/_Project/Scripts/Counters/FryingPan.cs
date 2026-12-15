
using System;
using UnityEngine;

namespace _Project.Scripts
{
    public class FryingPan : Cookware
    {
        [SerializeField] private ParticleSystem sizzlingParticles;
        
        public void Awake()
        {
            base.Awake();
            KitchenTask = new FryingTask();
            sizzlingParticles.gameObject.SetActive(false);
            sizzlingParticles.Stop();
        }
        
        // public override void AddHeat(float heatAmount, ICanStartAFire heatSource)
        // {
        //     if (!HasAnyIngredients())
        //         return;
        //
        //     if (!sizzlingParticles.gameObject.activeSelf)
        //     {
        //         sizzlingParticles.gameObject.SetActive(true);
        //         sizzlingParticles.Play();
        //     }
        //     
        //     base.AddHeat(heatAmount, heatSource);
        // }

    }
}