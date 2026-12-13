using Unity.Burst.Intrinsics;
using UnityEngine;

public class FondoParadax : MonoBehaviour
{
    public float cantidadParadax;
    private Transform camara;
    private Vector3 ultimaPosicionCamara;
    void Start()
    {
        camara = Camera.main.transform;
        ultimaPosicionCamara = camara.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 movimientoFondo = camara.position - ultimaPosicionCamara;
        transform.position += new Vector3(movimientoFondo.x * cantidadParadax, movimientoFondo.y * cantidadParadax,0);
        ultimaPosicionCamara = camara.position;
    }
}
