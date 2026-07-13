using UnityEngine;

public class MoverShuriken : MonoBehaviour
{
    private Transform mi_transform;
    public int velocidad;
    public Vector3 _velocidad;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mi_transform = this.transform;
        InvokeRepeating("reiniciar",5,5);
    }

    // Update is called once per frame
    void Update()
    {
        mi_transform.Translate(_velocidad * velocidad * Time.deltaTime); //Multiplicamos por el tiempo para que sea independiente de los frames
    }

    public void reiniciar()
    {
        this.gameObject.SetActive(false);
        GameObject.Find("PoolObjectManager").GetComponent<PoolObjectManager>().AnadirShuriken(this.gameObject);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag.Equals("itachi"))
        {
            collision.gameObject.GetComponent<MoverItachi>().impactoShuriken();
            this.reiniciar();
        }
    }
}
