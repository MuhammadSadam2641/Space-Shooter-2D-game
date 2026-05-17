using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class Laser : MonoBehaviour
{
    public float laserspeed = 8f;
    public spawnfoe Spawnfoes;
    public player Player;
    public foe enemy;
    public AudioClip Explosionsound;
    public AudioSource audiosource;
   
    
    void Start()
    {
        audiosource = GetComponent<AudioSource>();
        Player = GameObject.Find("Player").GetComponent<player>();
        Spawnfoes = GameObject.Find("Spawnfoe").GetComponent<spawnfoe>();
      
    }
    void Update()
    {
        transform.Translate(Vector3.up * laserspeed * Time.deltaTime);
        laserdestroy();
    }
    public void laserdestroy()
    {
        if (transform.position.y > 5.35f)
        {
            Destroy(this.gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        //ya condition cheak karti hai ky laser game object ky sath jo game object touch hova 
        //hai.kya os tag foe hai.agr foe hai to condition true hai otherwise false.
        if (other.CompareTag("foe"))
        {
            Spawnfoes.foeinthescene.Remove(other.gameObject);
            Animator animator = other.GetComponent<Animator>();
            animator.SetBool("IsDead", true);
            foe foe = other.GetComponent<foe>();
            foe.foespeed = 0;
           Destroy(this.gameObject,0.1f);
            Destroy(other.gameObject,1.5f);
            

            // isdead = true;
            
            Spawnfoes.currentfoe--;
            Player.score += 10;
            if (Player.score >= Player.bestscore)
            {
                Player.bestscore = Player.score;
                PlayerPrefs.SetInt("BestScore", Player.score);
            }
        }
        if (other.CompareTag("mainenemy"))
        {
            audiosource.PlayOneShot(Explosionsound);
            Animator animator = other.GetComponent<Animator>();
            animator.SetBool("IsDead", true);
            Destroy(other.gameObject,1.5f);
            Spawnfoes.startspawn = true;
        }

    }
    IEnumerator Delay()
    {
        yield return new WaitForSeconds(2f);
    }
}
