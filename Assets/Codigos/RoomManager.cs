using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [SerializeField] private GameObject prefabRadio;
    [SerializeField] private bool activeSound = true;

    public static RoomManager Instance;
    public bool walkToRadio = false;
    public bool mosquitoPath = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }


    void Update()
    {
        if (walkToRadio && Input.GetKeyDown(KeyCode.F))
        {
            activeSound = !activeSound;
            prefabRadio.gameObject.GetComponent<AudioSource>().enabled = activeSound;
            
        }
    }
}
