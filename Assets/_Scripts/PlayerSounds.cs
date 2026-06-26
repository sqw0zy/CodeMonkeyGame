using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private float footstepsVolume = 1f;
    private Player player;
    private float footstepTimer;
    private float footstepTimerMax = .1f;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        footstepTimer -= Time.deltaTime;
        if (footstepTimer <= 0 )
        {
            if (player.IsWalking())
            {
                footstepTimer = footstepTimerMax;

                SoundManager.Instance.PlayFootstepsSound(player.transform.position, footstepsVolume);
            }
        }
    }
}
