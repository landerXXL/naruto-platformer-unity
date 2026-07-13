using UnityEngine;

public class MoverItachi : MonoBehaviour
{
    private Transform miTransform;
    public int velocidad;
    private int _velocidad;

    private bool dentroPlataforma;

    public LayerMask mascara;
    public Transform topLeftPos, bottomRightPos;

    private Animator miAnimator;
    private bool parado;
    private float crono;

    public float distanciaMinima;

    public GameObject bolaFuego;
    public GameObject posDisparo;

    private bool estadodisparo = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        miTransform = this.transform;
        miAnimator = GetComponent<Animator>();
        parado = false;
        crono = 0;
        _velocidad = velocidad;
        miAnimator.SetInteger("velocidad", 1);
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(this.transform.position, GameObject.Find("naruto").transform.position);
        if (distance > distanciaMinima)
        {
            miTransform.Translate(Vector3.right * _velocidad * Time.deltaTime);
            dentroPlataforma = Physics2D.OverlapArea(topLeftPos.position, bottomRightPos.position, mascara);
            if (!dentroPlataforma && !parado)
            {
                parar();
            }
            if (parado)
            {
                crono += Time.deltaTime;
                if (crono >= 2)
                {

                    arrancar();
                    crono = 0;
                }
            }
        }
        else
        {
            parar();
            disparar();
        }

        /*if (!dentroPlataforma)
        {

            velocidad = -velocidad;
            miTransform.localScale = new Vector3(miTransform.localScale.x * -1, 1, 1);
            dentroPlataforma = true;
        }
        miAnimator.SetInteger("velocidad", 1);*/
    }

    private void parar()
    {
        parado = true;
        _velocidad = 0;
        miAnimator.SetInteger("velocidad", 0);
        this.velocidad *= -1;
    }

    private void arrancar()
    {
        parado=false;
        _velocidad = velocidad;
        miAnimator.SetInteger("velocidad", 1);
        miTransform.localScale = new Vector3(miTransform.localScale.x * -1, 1, 1);
        dentroPlataforma=true;
    }

    private void disparar()
    {
        miAnimator.SetTrigger("disparar");
        estadodisparo = true;
        if (GameObject.Find("naruto").transform.position.x > miTransform.position.x)
        {
            miTransform.localScale = new Vector3(1,1,1);
        }
        else
        {
            miTransform.localScale = new Vector3(-1, 1, 1);

        }
    }

    public void fuego()
    {
        GameObject disparo = Instantiate(bolaFuego);
        disparo.transform.position=posDisparo.transform.position;
        estadodisparo = false;
        if (miTransform.localScale.x < 0)
        {
            disparo.GetComponent<MoverDisparo>().velocidad *= -1;
            disparo.transform.localScale = new Vector3(disparo.transform.localScale.x * -1, disparo.transform.localScale.y, disparo.transform.localScale.x);
        }
    }

    public void impactoShuriken()
    {
        miAnimator.SetTrigger("muerte");
    }

    public void desapareceritachi()
    {
        this.gameObject.SetActive(false);
        GameObject.Find("PoolObjectManager").GetComponent<PoolObjectManager>().AnadirItachi(this.gameObject);
        GameObject.Find("PoolObjectManager").GetComponent<PoolObjectManager>().cambiarSpawn();
    }
}
