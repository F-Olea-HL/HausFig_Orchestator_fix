using UnityEngine;

public class SpinAndFloatSelective : MonoBehaviour {
    [Header("Rotación")]
    public Vector3 rotationSpeed = new Vector3(30f, 45f, 0f); // grados/segundo

    [Tooltip("Usar rotación global en eje X")]
    public bool globalX = false;
    [Tooltip("Usar rotación global en eje Y")]
    public bool globalY = false;
    [Tooltip("Usar rotación global en eje Z")]
    public bool globalZ = false;

    [Header("Flotación")]
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 1f;

    private Vector3 startPos;

    void Start() {
        startPos = transform.position;
    }

    void Update() {
        // Rotación por eje según configuración
        if (rotationSpeed.x != 0f) {
            RotateAxis(Vector3.right, rotationSpeed.x, globalX);
        }
        if (rotationSpeed.y != 0f) {
            RotateAxis(Vector3.up, rotationSpeed.y, globalY);
        }
        if (rotationSpeed.z != 0f) {
            RotateAxis(Vector3.forward, rotationSpeed.z, globalZ);
        }

        // Flotación senoidal en Y
        float newY = startPos.y + Mathf.Sin(Time.time * Mathf.PI * 2f * floatFrequency) * floatAmplitude;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void RotateAxis(Vector3 axis, float speed, bool useGlobal) {
        transform.Rotate(axis * speed * Time.deltaTime, useGlobal ? Space.World : Space.Self);
    }
}