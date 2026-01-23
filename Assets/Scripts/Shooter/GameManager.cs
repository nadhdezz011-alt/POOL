using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject panelReinicio;
    [SerializeField] private TextMeshProUGUI textoPuntos;

    [SerializeField] private Lata[] latas;   //  Se asignan en el inspector

    private int puntos = 0;
    private Vector3[] posicionesIniciales;
    private Quaternion[] rotacionesIniciales;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        posicionesIniciales = new Vector3[latas.Length];
        rotacionesIniciales = new Quaternion[latas.Length];

        for (int i = 0; i < latas.Length; i++)
        {
            posicionesIniciales[i] = latas[i].transform.position;
            rotacionesIniciales[i] = latas[i].transform.rotation;
        }
    }

    public void LataCayo()
    {
        puntos++;
        textoPuntos.text = "Puntos: " + puntos;

        if (puntos >= latas.Length)
        {
            panelReinicio.SetActive(true);
        }
    }

    public void ReiniciarJuego()
    {
        puntos = 0;
        textoPuntos.text = "Puntos: 0";
        panelReinicio.SetActive(false);

        for (int i = 0; i < latas.Length; i++)
        {
            Transform t = latas[i].transform;

            t.position = posicionesIniciales[i];
            t.rotation = rotacionesIniciales[i];

            // No usamos rb.velocity, así que reseteamos el rigidbody de otra forma:
            Rigidbody rb = latas[i].GetComponent<Rigidbody>();
            rb.Sleep();   //  Detiene el movimiento sin usar velocity
            rb.WakeUp();  //  Reactiva el rigidbody

            latas[i].Resetear();
        }
    }
}
