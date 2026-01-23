using UnityEngine;
using UnityEngine.InputSystem;
public class Lanzador : MonoBehaviour
{
    private AccionesJuego controles;

    //[SerializeField] AudioClip sonidoDisparo;
    //[SerializeField] ParticleSystem efectoDisparo;
    [SerializeField]GameObject proyectil;
    [SerializeField] float shootingForce;
    [SerializeField] float distanceDirection;

    private void Awake()
    {
        controles = new AccionesJuego();
    }

    private void OnEnable()
    {
        controles.Enable();
        controles.ShootingActions.Disparar.performed += JugadorDispara;

    }
    private void OnDisable()
    {
        controles.Disable();
        controles.ShootingActions.Disparar.performed -= JugadorDispara;
    }
void JugadorDispara(InputAction.CallbackContext context)
    {
        Vector2 posicionClick = controles.ShootingActions.Posicion.ReadValue<Vector2>();
        Vector3 puntoOrigen = Camera.main.ScreenToWorldPoint(posicionClick);
        Vector3 puntoDestino = Camera.main.ScreenToWorldPoint(new Vector3(posicionClick.x, posicionClick.y, distanceDirection));

        Vector3 direccionDisparo = (puntoDestino - puntoOrigen).normalized;

        GameObject proyectilDisparado = Instantiate(proyectil);
        proyectilDisparado.transform.rotation = Quaternion.LookRotation(direccionDisparo);
        proyectilDisparado.transform.position = puntoOrigen;
        proyectilDisparado.GetComponent<Rigidbody>().AddForce(direccionDisparo * shootingForce, ForceMode.Impulse);
       // AudioSource.PlayClipAtPoint(sonidoDisparo, puntoOrigen);
       // efectoDisparo.transform.position = puntoOrigen;

    }
    
    void Update()
    {

    }
}
