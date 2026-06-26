using UnityEngine;

public class StoveBurnFlashingBarUI : MonoBehaviour
{
    private const string IS_FLASHING = "IsFlashing";


    [SerializeField] private StoveCounter stoveCounter;

    
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        stoveCounter.onProgressChanged += StoveCounter_onProgressChanged;
        animator.SetBool(IS_FLASHING, false);
    }

    private void StoveCounter_onProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        float burnShowProgerssAmount = .5f;
        bool show = stoveCounter.IsFrying() && e.progressNormalized >= burnShowProgerssAmount;
        animator.SetBool(IS_FLASHING, show);
    }
}
