using System;
using UnityEngine;

public class LoopPath : MonoBehaviour
{
    private enum Path_type
    {
        Loop
        
    }

    [SerializeField] private Path_type _pathtype = default;

    private int _index = -1;
    private int _direction = 1;

    public Action onComplete = null;
    public Vector3 NextPosition()
    {
        _index += _direction;

        if (_index == transform.childCount)
        {
            switch (_pathtype)
            {
                case Path_type.Loop:
                    _index = 0;
                    break;

                
            }
        }

        if (_index == -1) _index = _direction = 1;

        return transform.GetChild(_index).position;
    }

    private void OnDrawGizmos()
    {
        int childCount = transform.childCount;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < childCount; i++)
        {
            if (_pathtype == Path_type.Loop || i != childCount - 1)
            {
                Vector3 next = transform.GetChild(i == childCount - 1 ? 0 : i + 1).position;
                Gizmos.DrawLine(transform.GetChild(i).position, next);
            }
        }

        Gizmos.color = Color.red;
        for (int i = 0; i < childCount; i++)
        {
            Gizmos.DrawSphere(transform.GetChild(i).position, 0.1f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            RoomManager.Instance.mosquitoPath = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            RoomManager.Instance.mosquitoPath = false;
        }
    }
}
