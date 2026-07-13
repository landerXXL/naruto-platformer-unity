using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PoolObjectManager : MonoBehaviour
{
    public GameObject shuriken;
    public GameObject itachi;
    public GameObject[] spawnItachi;
    public List<GameObject> listaShurikens;
    public List<GameObject> listaItachi;
    public int cantidad;
    public int cantidadItachi;
    private int cont = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        listaItachi = new List<GameObject>();
        listaShurikens = new List<GameObject>();
        for (int i = 0; i<cantidad; i++)
        {
            listaShurikens.Add(Instantiate(shuriken));
        }
        for(int i = 0; i < cantidadItachi; i++)
        {
            GameObject nuevoItachi = Instantiate(itachi);
            listaItachi.Add(nuevoItachi);
        }
        CrearItachi(spawnItachi[cont].transform.position);
        cont++;

    }
    void Update()
    {
        
    }

    public void cambiarSpawn()
    {
        CrearItachi(spawnItachi[cont].transform.position);
        cont++;
    }

    public void CrearItachi(Vector3 posicion)
    {
        GameObject colocarItachi = listaItachi[0];
        listaItachi.RemoveAt(0);
        colocarItachi.transform.position = posicion;
        colocarItachi.SetActive(true);
    }

    public void CrearShuriken(Vector3 pos, int orientacion)
    {
        GameObject shurikenColocar = listaShurikens[0];
        listaShurikens.RemoveAt(0);
        shurikenColocar.transform.position = pos;
        shurikenColocar.SetActive(true);
        shurikenColocar.GetComponent<MoverShuriken>()._velocidad.x = orientacion;
    }

    public void AnadirShuriken(GameObject shurikenAnadir)
    {
        listaShurikens.Add(shurikenAnadir);
    }

    public void AnadirItachi(GameObject itachiAnadir)
    {
        listaItachi.Add(itachiAnadir);
    }

    // Update is called once per frame
    
}
