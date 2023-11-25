using UnityEngine;

public class Trail : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject starTip;
    [SerializeField] private GameObject starBase;
    [SerializeField] private GameObject trailMesh;
    [Header("Values")]
    [SerializeField] private int trailFrameLength;
    private Mesh mesh;
    private Vector3[] vertices;
    private int[] triangles;
    private int frameCount;
    private Vector3 previousTipPos;
    private Vector3 previousBasePos;

    private const int NUM_VERTICES = 12; 

    void Start()
    {
        trailMesh.transform.position = Vector3.zero;
        mesh = new Mesh();
        trailMesh.GetComponent<MeshFilter>().mesh = mesh;
        vertices = new Vector3[NUM_VERTICES * trailFrameLength];
        triangles = new int[vertices.Length];

        previousTipPos = starTip.transform.position;
        previousBasePos = starBase.transform.position;
    }

    void LateUpdate()
    {
        if (frameCount == (trailFrameLength * NUM_VERTICES))
        {
            frameCount = 0;
        }
        vertices[frameCount] = starBase.transform.position;
        vertices[frameCount + 1] = starTip.transform.position;
        vertices[frameCount + 2] = previousTipPos;

        vertices[frameCount + 3] = starBase.transform.position;
        vertices[frameCount + 4] = previousTipPos;
        vertices[frameCount + 5] = starTip.transform.position;

        vertices[frameCount + 6] = previousTipPos;
        vertices[frameCount + 7] = starBase.transform.position;
        vertices[frameCount + 8] = previousBasePos;

        vertices[frameCount + 9] = previousTipPos;
        vertices[frameCount + 10] = previousBasePos;
        vertices[frameCount + 11] = starBase.transform.position;

        for (int i = 0; i < NUM_VERTICES; i++)
        {
            triangles[frameCount + i] = frameCount + i;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        previousTipPos =  starTip.transform.position;
        previousBasePos = starBase.transform.position;

        frameCount += NUM_VERTICES;
    }
}
