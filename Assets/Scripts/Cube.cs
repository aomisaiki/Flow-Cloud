using System.Collections;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public float speed = 2f;
    private float time;
    private float fallingTime = 1.5f;

    void Start()
    {
        StartCoroutine(RotateCube());
    }

    void Update()
    {
        transform.position += Time.deltaTime * transform.forward * speed;
        time += Time.deltaTime;
        if (time < fallingTime)
            transform.Translate(Vector3.down * Time.deltaTime * 3, Space.World);
    }

    IEnumerator RotateCube()
    {
        Quaternion startRotation = transform.rotation;
        int numRotations = Random.Range(3, 8);
        float targetAngle = numRotations * 90f;
        float currentAngle = 0f;

        while (time <= fallingTime)
        {
            float rotationAmount = targetAngle / fallingTime * Time.deltaTime;
            currentAngle += rotationAmount;
            transform.rotation = startRotation * Quaternion.Euler(0f, 0f, currentAngle);
            yield return null;
        }
        transform.rotation = startRotation * Quaternion.Euler(0f, 0f, targetAngle);
    }
}
