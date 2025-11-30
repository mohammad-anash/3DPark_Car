using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody player;

    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float turnSpeed = 60f;
    [SerializeField] private float maxSpeed = 10f;

    private Parking parking;
    private AudioSource audiosource;
    [SerializeField] private AudioClip HornSound;
    [SerializeField] private AudioClip Crash;

    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Visual Wheels")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Car Settings for Wheel Colliders")]
    public float maxMotorTorque = 500f;
    public float maxSteeringAngle = 30f;
    public float maxBrakeTorque = 500;
    public float coastBrakeTorque = 1000f;

    private float currentMotorTorque;
    private float currentSteeringAngle;
    private float currentBrakeTorque;

    void Awake()
    {
        player = GetComponent<Rigidbody>();
        audiosource = GetComponent<AudioSource>();
        parking = GameObject.FindGameObjectWithTag("Parking").GetComponent<Parking>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            Horn();
        }

        if (transform.position.y < -2)
        {
            RestartGame();
        }

        UpdateVisualWheels();
    }

    void Horn()
    {
        audiosource.PlayOneShot(HornSound);
    }

    void FixedUpdate()
    {
        if (!parking.isCarParked)
        {
            Invoke("Movement_WheelCollider", 1f);
        }
    }

    void Movement_WheelCollider()
    {
        float accelerationInput = Input.GetAxis("Vertical");
        currentSteeringAngle = maxSteeringAngle * Input.GetAxis("Horizontal");

        bool isAccelerating = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);

        if (Input.GetKey(KeyCode.Space))
        {
            currentBrakeTorque = maxBrakeTorque;
            currentMotorTorque = 0f;
        }
        else
        {
            if (!isAccelerating && player.linearVelocity.magnitude > 0.1f)
            {
                currentBrakeTorque = coastBrakeTorque;
                currentMotorTorque = 0f;
            }
            else
            {
                currentBrakeTorque = 0f;
                currentMotorTorque = accelerationInput * maxMotorTorque;
            }
        }

        HandleMotor();
        HandleSteering();
        HandleBraking();
    }

    void HandleMotor()
    {
        rearLeftWheel.motorTorque = currentMotorTorque;
        rearRightWheel.motorTorque = currentMotorTorque;
        frontLeftWheel.motorTorque = 0f;
        frontRightWheel.motorTorque = 0f;
    }

    void HandleSteering()
    {
        frontLeftWheel.steerAngle = currentSteeringAngle;
        frontRightWheel.steerAngle = currentSteeringAngle;
    }

    void HandleBraking()
    {
        frontLeftWheel.brakeTorque = currentBrakeTorque;
        frontRightWheel.brakeTorque = currentBrakeTorque;
        rearLeftWheel.brakeTorque = currentBrakeTorque;
        rearRightWheel.brakeTorque = currentBrakeTorque;
    }

    void UpdateVisualWheels()
    {
        UpdateWheel(frontLeftWheel, frontLeftMesh);
        UpdateWheel(frontRightWheel, frontRightMesh);
        UpdateWheel(rearLeftWheel, rearLeftMesh);
        UpdateWheel(rearRightWheel, rearRightMesh);
    }

    void UpdateWheel(WheelCollider collider, Transform visualMesh)
    {
        if (visualMesh == null) return;

        Vector3 position;
        Quaternion rotation;

        collider.GetWorldPose(out position, out rotation);

        visualMesh.position = position;
        visualMesh.rotation = rotation;
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnCollisionEnter(Collision target)
    {
        if (target.gameObject.CompareTag("Obstacle"))
        {
            audiosource.PlayOneShot(Crash);
            Invoke(nameof(RestartGame), 1f);
        }
    }
}