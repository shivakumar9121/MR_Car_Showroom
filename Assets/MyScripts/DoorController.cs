using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;
    public Transform frontHood;

    public float doorOpenAngle = 70f;
    public float hoodOpenAngle = 45f;
    public float speed = 2f;

    private bool leftOpen = false;
    private bool rightOpen = false;
    private bool hoodOpen = false;

    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;
    private Quaternion hoodClosedRot;

    private Quaternion leftOpenRot;
    private Quaternion rightOpenRot;
    private Quaternion hoodOpenRot;

    void Start()
    {
        if (leftDoor != null)
        {
            leftClosedRot = leftDoor.localRotation;
            leftOpenRot = leftClosedRot * Quaternion.Euler(0f, 70f, 0f);
        }

        if (rightDoor != null)
        {
            rightClosedRot = rightDoor.localRotation;
            rightOpenRot = rightClosedRot * Quaternion.Euler(0f, -70f, 0f);
        }

        if (frontHood != null)
        {
            hoodClosedRot = frontHood.localRotation;
            hoodOpenRot = hoodClosedRot * Quaternion.Euler(-45f, 0f, 0f);
        }
    }

    void Update()
    {
        if (leftDoor != null)
        {
            Quaternion target = leftOpen ? leftOpenRot : leftClosedRot;
            leftDoor.localRotation = Quaternion.Lerp(leftDoor.localRotation, target, Time.deltaTime * speed);
        }

        if (rightDoor != null)
        {
            Quaternion target = rightOpen ? rightOpenRot : rightClosedRot;
            rightDoor.localRotation = Quaternion.Lerp(rightDoor.localRotation, target, Time.deltaTime * speed);
        }

        if (frontHood != null)
        {
            Quaternion target = hoodOpen ? hoodOpenRot : hoodClosedRot;
            frontHood.localRotation = Quaternion.Lerp(frontHood.localRotation, target, Time.deltaTime * speed);
        }
    }

    public void ToggleLeftDoor()
    {
        leftOpen = !leftOpen;
    }

    public void ToggleRightDoor()
    {
        rightOpen = !rightOpen;
    }

    public void ToggleFrontHood()
    {
        hoodOpen = !hoodOpen;
    }
}