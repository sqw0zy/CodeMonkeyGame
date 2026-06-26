using NUnit.Framework.Internal.Commands;
using System;
using UnityEngine;

public class TrashCounter : BaseCounter
{
    public static event EventHandler OnAnyObjectTrashed;
    new public static void ResetStaticData()
    {
        OnAnyObjectTrashed = null;
    }
    public override void Interact(Player player)
    {
        if (player.HasKitchenObject())
        {
            player.KitchenObject.DestroySelf();
            player.KitchenObject = null;

            OnAnyObjectTrashed?.Invoke(this, EventArgs.Empty);
        }
    }
}
