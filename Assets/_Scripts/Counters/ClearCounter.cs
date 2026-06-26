using UnityEngine;

public class ClearCounter : BaseCounter
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    public override void Interact(Player player)
    {
        if (!HasKitchenObject())
        {
            //clearcounter is empty
            if (player.HasKitchenObject())
            {
                //player is carrying sometings
                player.KitchenObject.KitchenObjectParent = this;
            }
            else
            {
                //player not carrying anything
            }
        }
        else
        {
            //counter is not empty
            if (player.HasKitchenObject())
            {
                //player is carrying something
                if (player.KitchenObject.TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    //player holding plate
                    if (plateKitchenObject.TryAddIngredient(KitchenObject.GetKitchenObjectSO()))
                    {
                        KitchenObject.DestroySelf();
                        KitchenObject = null;
                    }
                }
                else
                {
                    //player is not carrying plate but sth else
                    if (KitchenObject.TryGetPlate(out plateKitchenObject))
                    {
                        //counter is holding a Plate
                        if (plateKitchenObject.TryAddIngredient(player.KitchenObject.GetKitchenObjectSO()))
                        {
                            player.KitchenObject.DestroySelf();
                            player.KitchenObject = null;
                        }
                    }
                }
            }
            else
            {
                //player is not carrying anything
                KitchenObject.KitchenObjectParent = player;
            }
        }
    }
}
