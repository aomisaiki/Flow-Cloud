using UnityEngine;

public class CubeRotation : MonoBehaviour
{
    private float rotationSpeed = 30f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
    public void SetIndex(int index)
    {
        MainManager.Instance.cubeIndex = index;
    }
}
