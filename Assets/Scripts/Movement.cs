using UnityEngine;
using UnityEngine.InputSystem;


public class Movement : MonoBehaviour
{
    public float speed=10f;

    public Vector2 direction; //���⼺�� ���� ���� wasd
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float xOffset = direction.x * 10f * Time.deltaTime;
        float yOffset = direction.y * 10f * Time.deltaTime;

        transform.position += new Vector3(xOffset, yOffset, 0);
    }
    public void OnMove(InputValue value) {
        direction = value.Get<Vector2>();
    }
}