using UnityEngine;

public class RadioController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            RoomManager.Instance.walkToRadio = true;
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            RoomManager.Instance.walkToRadio = false;
            
        }
            
    }
}
