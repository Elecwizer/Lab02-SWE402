using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Public variables so you can adjust them in the Inspector
    [SerializeField] float _speed = 5.0f;
    [SerializeField] float _rotationSpeed = 5.0f;

    Rigidbody _rb;
    float _moveInput;
    float _rotateInput;

    void Start()
    {
        // Get the Rigidbody component attached to this character
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Read input from WASD or Arrow keys
        _moveInput = Input.GetAxis("Vertical");
        _rotateInput = Input.GetAxis("Horizontal");

        if(_moveInput != 0 )
        {
            _rb.AddForce(new Vector3(0f, 0f, _moveInput * _speed));
        }
        
        if(_rotateInput != 0 )
        {
            _rb.AddForce(new Vector3(_rotateInput * _rotationSpeed, 0f , 0f));
        }
    }

    // FixedUpdate is used for physics calculations
    void FixedUpdate()
    {

    }
}
