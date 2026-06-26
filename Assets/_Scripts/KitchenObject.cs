using UnityEngine;

public class KitchenObject : MonoBehaviour
{
    [SerializeField] private KitchenObjectSO kitchenObjectSO;

    private IKitchenObjectParent kitchenObjectParent;
    public IKitchenObjectParent KitchenObjectParent
    {
        get { return kitchenObjectParent; }
        set
        {
            if (value != null)
            {
                if (kitchenObjectParent != null)
                {
                    kitchenObjectParent.KitchenObject = null;
                }

                kitchenObjectParent = value;

                if (kitchenObjectParent.HasKitchenObject())
                {
                    Debug.LogError("kitchenobjectparent already has a kitchenobject");
                }
                kitchenObjectParent.KitchenObject = this;

                transform.parent = kitchenObjectParent.GetKitchenObjectFollowTransform();
                transform.localPosition = Vector3.zero;
            }
            else
            {
                kitchenObjectParent = value;
            }
        }
    }

    public KitchenObjectSO GetKitchenObjectSO()
    {
        return kitchenObjectSO;
    }
    public void DestroySelf()
    {
        KitchenObjectParent = null;
        Destroy(gameObject);
        
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if (this is PlateKitchenObject)
        {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        } else
        {
            plateKitchenObject = null;
            return false;
        }
    }

    public static KitchenObject SpawnKitchenObject(KitchenObjectSO kitchenObjectSO, IKitchenObjectParent kitchenObjectParent)
    {
        Transform kitchenObjectTransform = Instantiate(kitchenObjectSO.prefab);
        KitchenObject kitchenObject = kitchenObjectTransform.GetComponent<KitchenObject>();
        kitchenObject.KitchenObjectParent = kitchenObjectParent;
        return kitchenObject;
    }
}
