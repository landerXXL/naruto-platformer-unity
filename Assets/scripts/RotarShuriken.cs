using UnityEngine;

public class RotarShuriken : MonoBehaviour
{
    private Transform mi_transform;
    public float rotacionPorSegundo = -720f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mi_transform = this.transform;
    }

    // Update is called once per frame
    void Update()
    {
        float rotacion = rotacionPorSegundo * Time.deltaTime;
        float rotacionActual = mi_transform.localRotation.eulerAngles.z;
        mi_transform.localRotation= Quaternion.Euler(new Vector3(0,0, rotacionActual+rotacion));
    }
}
