using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    private Transform miTransform;
    public float velocidad;
    public string direccion;
    public float tiempo;
    private float tiempoActual;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miTransform = this.transform;
        tiempoActual = 0;
    }

    // Update is called once per frame
    void Update()
    {
        tiempoActual += Time.deltaTime;
        if (direccion.Equals("Horizontal"))
        {
            miTransform.Translate(Vector3.right * velocidad * Time.deltaTime);
        }
        else
        {
            miTransform.Translate(Vector3.up * velocidad * Time.deltaTime);
        }

        if(tiempoActual>= tiempo)
        {
            tiempoActual = 0;
            velocidad *= -1;
        }
    }
}
