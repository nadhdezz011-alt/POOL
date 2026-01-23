using UnityEngine;

public class Lata : MonoBehaviour
{
    private bool yaContada = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (!yaContada && collision.collider.CompareTag("Suelo"))
        {
            yaContada = true;
            GameManager.Instance.LataCayo();
        }
    }

    public void Resetear()
    {
        yaContada = false;
    }
}
