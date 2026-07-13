using UnityEngine;

public class ControlPJ : MonoBehaviour
{
    public int velocidad;
    private int _velocidad;

    public Vector2 fuerzaSalto;

    private Transform miTransform;
    private Rigidbody2D miRigibody;

    private Animator miAnimator;
    private bool isGrounded;

    public LayerMask mascara;
    public Transform topLeftPos, bottomRightPos;

    public Transform posShuriken;
    public GameObject miPoolObject;

    public GameObject fuegos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;

        miTransform = this.transform;
        miRigibody = GetComponent<Rigidbody2D>();

        miAnimator = GetComponent<Animator>();
        isGrounded = true;
        miAnimator.SetBool("IsGrounded", isGrounded);
    }
    private void FixedUpdate()
    {
        if (miRigibody.linearVelocity.y < 0 || miRigibody.linearVelocity.y > 0)
        {
            isGrounded = Physics2D.OverlapArea(topLeftPos.position, bottomRightPos.position, mascara);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag.Equals("plataformamovil"))
        {
            if (GetComponent<SpriteRenderer>().bounds.min.y > collision.transform.position.y)
            {
                miTransform.parent = collision.transform;
            }

        }
        if (collision.transform.tag.Equals("castillo"))
        {
            velocidad = 0;
            fuegos.SetActive(true);
            fuegos.GetComponent<ParticleSystem>().Play();
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.tag.Equals("plataformamovil"))
        {
            miTransform.parent = null;
        }
        
    }
    

    // Update is called once per frame
    void Update()
    {
        checkInput();
        acciones();
        _velocidad = 0;
    }

    private void checkInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            miRigibody.AddForce(fuerzaSalto, ForceMode2D.Impulse);
        }

        if (Input.GetKey(KeyCode.A))
        {
            _velocidad = -velocidad;
            if (miTransform.localScale.x > 0)
            {
                miTransform.localScale = new Vector3(miTransform.localScale.x * -1, miTransform.localScale.y, miTransform.localScale.z);
            }
        }
        else if (Input.GetKey(KeyCode.D))
        {
            _velocidad = velocidad;
            if (miTransform.localScale.x < 0)
            {
                miTransform.localScale = new Vector3(miTransform.localScale.x * -1, miTransform.localScale.y, miTransform.localScale.z);

            }
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            miAnimator.SetTrigger("disparo");
        }
            updateAnimaciones();
    }

    private void acciones()
    {
        miTransform.Translate(Vector3.right * _velocidad * Time.deltaTime);
    }

    private void updateAnimaciones()
    {
        if (_velocidad < 0 || _velocidad > 0)
        {
            miAnimator.SetInteger("velocidad", 1);
        }
        else
        {
            miAnimator.SetInteger("velocidad", 0);

        }

        miAnimator.SetBool("IsGrounded", isGrounded);
    }

    public void Disparar()
    {
        if (miTransform.localScale.x<0)
        {
            miPoolObject.GetComponent<PoolObjectManager>().CrearShuriken(posShuriken.position, -1);

        }
        else
        {
            miPoolObject.GetComponent<PoolObjectManager>().CrearShuriken(posShuriken.position, 1);
        }
    }
}
