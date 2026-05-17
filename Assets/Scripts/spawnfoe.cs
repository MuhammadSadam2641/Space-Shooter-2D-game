using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderKeywordFilter;
using Unity.VisualScripting;
public class spawnfoe : MonoBehaviour
{
    public GameObject foePrefab;
    public int currentfoe = 0;
    public int maxfoe = 8;
    public int randomindex;
    public bool ismaxfoe = false;
    public bool isspawnfoe = false;
    public bool ismanagefoe = false;
    public GameObject spawnedfoe;
    public GameObject[] spawnpoints;
    public GameObject[] prefabs;
    public List<int> spawnpointindex = new List<int>();
    public List<GameObject> foeinthescene = new List<GameObject>();
    public bool startspawn;
    public Dictionary<GameObject, int> spawnpointdictionary = new Dictionary<GameObject, int>();
    void Start()
    {
        for (int i = 0; i < spawnpoints.Length; i++)
        {
            spawnpointindex.Add(i);
        }
    }
    void Update()
    {

    }
    public void foespawner()
    {
        CheckFoe();
        if (ismaxfoe == false && isspawnfoe == false)
        {
            StartCoroutine(SpawnFoeCoroutine());
        }
        if (ismanagefoe == false)
        {
            StartCoroutine(managefoeCoroutine());
        }
    }
    public void spawnfoes()
    {
        if (currentfoe < maxfoe && spawnpointindex.Count > 0 && foeinthescene.Count < maxfoe)
        {
            randomindex = Random.Range(0, spawnpointindex.Count);
            int spawnpointidx = spawnpointindex[randomindex];
            GameObject foe = spawnpoints[spawnpointidx];
            spawnedfoe = Instantiate(foePrefab, foe.transform.position, Quaternion.identity);
            spawnpointindex.RemoveAt(randomindex);
            spawnpointdictionary[spawnedfoe] = spawnpointidx;
            //spawnpointdictionary.Add(spawnedfoe, spawnpointidx);

            currentfoe++;
            foeinthescene.Add(spawnedfoe);
        }
    }
    public void managefoe()
    {
        foreach (GameObject foe in foeinthescene)
        {
            if (spawnpointdictionary.ContainsKey(foe))
            {
                int oldindex = spawnpointdictionary[foe];
                if (!spawnpointindex.Contains(oldindex))
                {
                    spawnpointindex.Add(oldindex);
                }
            }
            if (foe.transform.position.y <= -5.53f)
            {
                // int oldindex = spawnpointdictionary[foe];
                // if (!spawnpointindex.Contains(oldindex))
                // {
                //     spawnpointindex.Add(oldindex);
                // }
                int rand = Random.Range(0, spawnpointindex.Count);
                int newindex = spawnpointindex[rand];
                GameObject newSpawn = spawnpoints[newindex];
                spawnpointindex.RemoveAt(rand);
                spawnpointdictionary[foe] = newindex;
                foe.transform.position = newSpawn.transform.position;
            }
        }
    }
    void CheckFoe()
    {
        if (currentfoe <= maxfoe)
        {
            ismaxfoe = false;
        }
        else
        {
            ismaxfoe = true;
        }
    }
    IEnumerator SpawnFoeCoroutine()
    {
        isspawnfoe = true;//question
        spawnfoes();
        yield return new WaitForSeconds(1f);
        isspawnfoe = false;
    }
    IEnumerator managefoeCoroutine()
    {
        ismanagefoe = true;
        managefoe();
        yield return new WaitForSeconds(1f);
        ismanagefoe = false;
    }


}
