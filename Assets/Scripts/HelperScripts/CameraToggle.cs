using UnityEngine;

public class CameraToggle : MonoBehaviour
{
    [SerializeField] private Vector3 FirstPos;
    [SerializeField] private Vector3 SecondPos;
    [SerializeField] private Vector3 ThirdPos;

    private Quaternion firstRot;
    private Quaternion secondRot;
    private Quaternion thirdRot;

    private int count;
    private Vector3 targetPos;
    private Quaternion targetRot;
    private float smoothSpeed = 5f;

    void Awake()
    {
        FirstPos = transform.localPosition;
        SecondPos = new Vector3(0, 0.02f, -0.035f);
        ThirdPos = new Vector3(0, 0.04f, -0.05f);

        firstRot = Quaternion.Euler(0f, 0f, 0f);
        secondRot = Quaternion.Euler(0f, 0f, 0f);
        thirdRot = Quaternion.Euler(25f, 0f, 0f);

        targetPos = FirstPos;
        targetRot = firstRot;

        count = 1;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            ToggleCamera();
        }


        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * smoothSpeed);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRot, Time.deltaTime * smoothSpeed);
    }

    void ToggleCamera()
    {
        count++;

        if (count == 1)
        {
            targetPos = FirstPos;
            targetRot = firstRot;
        }
        else if (count == 2)
        {
            targetPos = SecondPos;
            targetRot = secondRot;
        }
        else if (count == 3)
        {
            targetPos = ThirdPos;
            targetRot = thirdRot;
            count = 0;
        }
    }
}
