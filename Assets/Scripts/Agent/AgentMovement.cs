using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AgentMovement : MonoBehaviour
{
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float turnTorque = 5f;


    private Rigidbody _rb;

    private float _moveInput;
    private float _turnInput;
    

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }


    public void SetAction(float move, float turn)
    {
        _moveInput = Mathf.Clamp(move, -1f, 1f);
        _turnInput = Mathf.Clamp(turn, -1f, 1f);
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 forwardForce = transform.forward * _moveInput * moveForce;
        Vector3 turningForce = Vector3.up * _turnInput * turnTorque;

        _rb.AddForce(forwardForce, ForceMode.Force);
        _rb.AddTorque(turningForce, ForceMode.Force);
    }


    public void ResetVelocity()
    {
        _moveInput = 0f;
        _turnInput = 0f;

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
    }
}
