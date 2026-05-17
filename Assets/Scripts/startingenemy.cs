using UnityEngine;

public class startingenemy : MonoBehaviour
{
    public float rotateSpeed = 50f;
    public player Player;
    public AudioClip Exceptionsoundd;
    public AudioSource audiosoundd;
    public spawnfoe Spawnfoes;

    void Start()
    {
        Spawnfoes = GameObject.Find("Spawnfoe").GetComponent<spawnfoe>();
        audiosoundd = GetComponent<AudioSource>();
        Player = GameObject.Find("Player").GetComponent<player>();
    }

    void Update()
    {

        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("pplayer"))
        {

            Player.lives--;
            Animator animation = other.GetComponent<Animator>();
            // animation.SetBool("IsDead", true);
           
            // Destroy(this.gameObject, 2f);
            
            Spawnfoes.startspawn = true;
            audiosoundd.PlayOneShot(Exceptionsoundd);
        }
    }
}
