using Unity.VisualScripting;
using UnityEngine;

public class foe : MonoBehaviour
{
    public float foespeed = 2;
    public player Playerr;
    public AudioClip Explosionsound;
    public AudioSource audiosource;
    public Spawnmanager spawnmanager;
     public GameObject thruster;
    public GameObject thruster2;
    public spawnfoe spawnfoe;

    void Start()
    {
        spawnfoe = GameObject.Find("Spawnfoe").GetComponent<spawnfoe>();
          audiosource = GetComponent<AudioSource>();
        Playerr = GameObject.Find("Player").GetComponent<player>();
        spawnmanager = GameObject.Find("spawnmanager").GetComponent<Spawnmanager>();
    }
    void Update()
    {
        if (Playerr != null && Playerr.gameObject.activeInHierarchy)

        {
            transform.Translate(Vector3.down * foespeed * Time.deltaTime);

        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //is condition ka matlib hai enemy game object ky sath jo game object takrya hai.
        // kya os ka tag pplayer hai.agr tag pplayer hai to compare tag fun return kray ga true 
        // or player dedtroy ho jay ga.agr false hova to phir kush ni ho ga.
        if (other.CompareTag("pplayer"))
        {

            //player player = other.GetComponent<player>();
            Playerr.lives--;
          
            audiosource.PlayOneShot(Explosionsound);
             Animator animator = GetComponent<Animator>();
            animator.SetBool("IsDead", true);
            spawnfoe.foeinthescene.Remove(this.gameObject);
            spawnfoe.currentfoe--;
            Destroy(this.gameObject, 1.3f);
            
            
            if (Playerr.lives <= 0)
            {
                
                Destroy(other.gameObject);
               
            }


        }
        if (other.tag == "laser")
        {
            audiosource.PlayOneShot(Explosionsound);
            
        }

    }



}
