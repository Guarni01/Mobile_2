using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Renderer))]
public class TestCubeBehaviour : MonoBehaviour
{
    public float RotationSpeed = 100;
    Renderer myRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRenderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetMouseButton(0))
        {
            transform.Rotate(0, RotationSpeed * Time.deltaTime, 0);
        }
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            float rValue = Random.Range(0f, 1f);
            float gValue = Random.Range(0f, 1f);
            float bValue = Random.Range(0f, 1f);

            myRenderer.material.color = new Color(rValue, gValue, bValue);
        }
    }
}
