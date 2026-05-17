using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class Spawnmanager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public spawnfoe spawnfoe;
    public Sprite twolivesprite;
    public Sprite fulllivessprite;
    public Sprite onelivessprite;
    public Sprite nolivessprite;
    public Image livesimages;
    public player Playerr;
    public MenuManager menumanager;
    public TextMeshProUGUI gameovertext;

    void Start()
    {
        spawnfoe = GameObject.Find("Spawnfoe").GetComponent<spawnfoe>();
        Playerr = GameObject.Find("Player").GetComponent<player>();
        menumanager = GameObject.Find("mainmanager").GetComponent<MenuManager>();
        gameovertext.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
    void Update()
    {
        if (spawnfoe.startspawn == true)
        {
            spawnfoe.foespawner();
        }
        switch (Playerr.lives)
        {
            case 1:
                livesimages.sprite = onelivessprite;
                break;
            case 2:
                livesimages.sprite = twolivesprite;
                break;
            case 3:
                livesimages.sprite = fulllivessprite;
                break;
            default:
                livesimages.sprite = nolivessprite;
                break;
        }
        if (livesimages.sprite == nolivessprite)
        {
            gameovertext.gameObject.SetActive(true);
            Time.timeScale = 1f;
            menumanager.OnPRessRafterdeath();
        }


    }
}