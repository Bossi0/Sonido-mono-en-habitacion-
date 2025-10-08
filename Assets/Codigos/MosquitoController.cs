using UnityEngine;

public class MosquitoController : MonoBehaviour
{
    [SerializeField] private LoopPath LoopPath = null;
    [SerializeField] private Mosquito_type _mosquitoType = default;

    private Transform _transform = null;
    private Vector3 _target = Vector3.zero;
    private Vector3 _transform_start = Vector3.zero;
    
    private bool _stop = false;
    private bool _changeDirection = true;


    private void Awake()
    {
        _transform = transform;
    }

    private enum Mosquito_type
    {
        no_approach,
        approach
    }

    private void Start()
    {
        
        _transform.position = LoopPath.NextPosition();

        NewTarget();

        _transform_start = _transform.position;
        _target = GameObject.Find("Player").transform.position;
    }

    private void Update()
    {
        if (_stop) return;

        _transform.position = Vector3.MoveTowards(_transform.position, _target, 5 * Time.deltaTime);
        _transform.LookAt(_target);

        if (_transform.position == _target)
        {
            switch (_mosquitoType)
            {
                case Mosquito_type.no_approach:
                    NewTarget();
                    break;

                case Mosquito_type.approach:

                    if (RoomManager.Instance.mosquitoPath) ChangeDirection();
                    else NewTarget();
                    break;
            }
        }
    }

    private void ChangeDirection()
    {
        _changeDirection = _changeDirection ? false : true;
        _target = _changeDirection ? _transform_start : GameObject.Find("Player").transform.position;
    }

    private void NewTarget()
    {
        _target = LoopPath.NextPosition();
        
    }
}
