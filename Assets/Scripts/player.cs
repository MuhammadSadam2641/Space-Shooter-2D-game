using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class player : MonoBehaviour
{
    //player variables
    public int score = 0;
    public TextMeshProUGUI scoretext;
    public int bestscore = 0;
    public TextMeshProUGUI bestscoretext;
    public int palyerspeed = 8;
    public float leftboundary = -8f;
    public float rightboundary = 8f;
    //laser vaviables
    public GameObject laseerPrefab;
    public Transform laserpoint;
    //lives
    public int lives = 3;

    void Start()
    {
        bestscore = PlayerPrefs.GetInt("BestScore", 0);
        transform.position = new Vector3(0, 0, 0);

    }

    void UpdateUi()
    {
        scoretext.text = "Score: " + score;
        bestscoretext.text = "Best Score: " + bestscore;
        
    }
    void Update()
    {
        UpdateUi();
        shooting();
        if ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)))
        {

            transform.Translate(Vector3.left * palyerspeed * Time.deltaTime);
            if (transform.position.x < leftboundary)
            {
                transform.position = new Vector3(rightboundary, transform.position.y, 0);

            }

        }
        if ((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)))
        {

            transform.Translate(Vector3.right * palyerspeed * Time.deltaTime);
            if (transform.position.x > rightboundary)
            {
                transform.position = new Vector3(leftboundary, transform.position.y, 0);
            }
        }
        if ((Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) && transform.position.y < 3.5f)
        {
            transform.Translate(Vector3.up * palyerspeed * Time.deltaTime);
        }
        if ((Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) && transform.position.y > -3.5f)
        {
            transform.Translate(Vector3.down * palyerspeed * Time.deltaTime);
        }
    }
    public void shooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(laseerPrefab, laserpoint.position, quaternion.identity);
        }
    }



}
