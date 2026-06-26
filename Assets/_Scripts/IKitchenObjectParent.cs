using UnityEngine;

public interface IKitchenObjectParent
{
    public Transform GetKitchenObjectFollowTransform();
    public bool HasKitchenObject();
    public KitchenObject KitchenObject { get; set; }
}
