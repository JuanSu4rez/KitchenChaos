using System;

namespace _Project.Scripts
{
    [Serializable]
    public enum KitchenTaskTypes
    {
        Boil,
        Chop,
        Fry,
        Mix,
        Wash,
        None //Means that the ingredient is ready to be served
    }
}