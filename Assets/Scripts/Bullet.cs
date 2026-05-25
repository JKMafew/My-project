using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private int dano = 0;
    public bool enemyShooted = false;
    private void Start()
    {
        Destroy(this.gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            Destroy(this.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            Player playerScript = other.GetComponent<Player>();
            Debug.Log($"Deu {dano} de dano no {other.name}");
            playerScript.GetDamage(dano);
        }
        if (other.gameObject.tag == "Enemy" & !enemyShooted)
        {
            Debug.Log("ACertou o inimigo");
            Destroy(other.gameObject);
        }
    }
}
