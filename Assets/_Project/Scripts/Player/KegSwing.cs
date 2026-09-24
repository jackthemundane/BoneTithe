using UnityEngine;

public class KegSwing : MonoBehaviour
{
    [SerializeField] private float swingAngle = 8f;
    [SerializeField] private float swingSpeed = 10f;
    [SerializeField] private float settleSpeed = 6f;
    [SerializeField] private Vector3 swingAxis = Vector3.forward;

    private Quaternion baseRotation;
    private Vector3 lastPosition;
    private float swingAmount;

    void Awake()
    {
        baseRotation = transform.localRotation;
    }

    void OnEnable()
    {
        lastPosition = transform.position;
        swingAmount = 0f;
    }

    void Update()
    {
        if (Time.deltaTime <= 0f)
        {
            return;
        }

        float speed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;

        float target = speed > 0.1f ? 1f : 0f;
        swingAmount = Mathf.MoveTowards(swingAmount, target, settleSpeed * Time.deltaTime);

        float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle * swingAmount;
        transform.localRotation = baseRotation * Quaternion.AngleAxis(angle, swingAxis);
    }
}