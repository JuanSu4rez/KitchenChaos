using System;
using UnityEngine;

namespace _Project.Scripts
{
    [Serializable]
    public class Ingredient : KitchenObject
    {
        public void MoveIntoContainer(Transform parentingPoint)
        {
            ReleaseFromParent();
            transform.parent = parentingPoint;
            transform.localPosition = Vector3.zero;
        }
    }
}
