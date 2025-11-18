using UnityEngine;
using UnityEngine.XR;
using TMPro;
// using System.Numerics;
using Quaternion = UnityEngine.Quaternion;
using System;
using Vector3 = UnityEngine.Vector3;

[RequireComponent(typeof(InputData))]
public class DisplayInputData : MonoBehaviour
{
    public TextMeshProUGUI leftScoreDisplay;
    public TextMeshProUGUI rightScoreDisplay;

    public GameObject block;

    private InputData _inputData;

    public float smoothSpeed = 10f;

    public float max_translate = 0.2f;

    public float min_thrust = 2f;
    public float max_thrust = 12f;
    public float throttleSmoothing = 8f;

    public float maxPitch = 20f;
    public float maxRoll  = 20f;

    private float smoothThrottle = 0f;
    private Rigidbody rb;

    private Quaternion smoothedRot;

    private void Start()
    {
        _inputData = GetComponent<InputData>();
        smoothedRot = block.transform.rotation;

        rb = block.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // === 1. Read and smooth rotation ===
        if (_inputData._rightController.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rightRot))
        {
            Vector3 euler = ToSignedEuler(rightRot.eulerAngles);

            euler.x = Mathf.Clamp(euler.x, -maxPitch, maxPitch);
            euler.z = Mathf.Clamp(euler.z, -maxRoll, maxRoll);

            Quaternion targetRot = Quaternion.Euler(euler);

            smoothedRot = Quaternion.Slerp(smoothedRot, targetRot, Time.deltaTime * smoothSpeed);

            block.transform.rotation = smoothedRot;
        }

        if (_inputData._rightController.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
        {
            smoothThrottle = Mathf.Lerp(smoothThrottle, triggerValue, Time.fixedDeltaTime * throttleSmoothing);
        }

        float thrust = Mathf.Lerp(min_thrust, max_thrust, smoothThrottle);

        Vector3 thrustDirection = block.transform.up;

        rb.AddForce(thrustDirection * thrust, ForceMode.Force);
    }

    float NormalizeRotation(float rotationDeg, float thresholdDeg)
    {
        float normalized = Mathf.Clamp(rotationDeg / thresholdDeg, -1f, 1f);
        return normalized;
    }

    Vector3 RotationToTranslation(Quaternion rot)
    {
        Vector3 euler = ToSignedEuler(rot.eulerAngles);

        float x = NormalizeRotation(euler.x, 20f) * max_translate;   // forward/back
        float z = NormalizeRotation(euler.z, 25f) * max_translate;   // left/right

        return new Vector3(-z, 0, x);
    }



    Vector3 ToSignedEuler(Vector3 euler)
    {
        euler.x = (euler.x > 180f) ? euler.x - 360f : euler.x;
        euler.y = (euler.y > 180f) ? euler.y - 360f : euler.y;
        euler.z = (euler.z > 180f) ? euler.z - 360f : euler.z;
        return euler;
    }
}
