using UnityEngine;

public class StoveBurnWarningUI : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;

    private void Start()
    {
        stoveCounter.onProgressChanged += StoveCounter_onProgressChanged;
        Hide();
    }

    private void StoveCounter_onProgressChanged(object sender, IHasProgress.OnProgressChangedEventArgs e)
    {
        float burnShowProgerssAmount = .5f;
        bool show = stoveCounter.IsFrying() && e.progressNormalized >= burnShowProgerssAmount;
        if (show)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
    
}
