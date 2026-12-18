using System.Drawing;
using UnityEngine;
namespace GoldenLightning
{
    public class DumplingManager : MonoBehaviour
{
    /*
    [SerializeField] private Sprite stars3;
    [SerializeField] private Sprite stars2;
    [SerializeField] private Sprite stars1;

    [SerializeField] private Sprite hearts3;
    [SerializeField] private Sprite hearts2;
    [SerializeField] private Sprite hearts1;
*/
    [SerializeField] private GameObject BoilerScene1;
    [SerializeField] private GameObject SteamScene;
    //[SerializeField] private GameObject completed2;
    [SerializeField] private GameObject BoilerScene2;
    [SerializeField] private GameObject MinigamesManager;
    
     [SerializeField] private SpriteRenderer heartsDisplay;
    [SerializeField] private SpriteRenderer starsDisplay;

    [SerializeField] private Sprite[] heartSprites = new Sprite[4];
    [SerializeField] private Sprite[] starSprites = new Sprite[4];

    public int stage;
    private int prevStage = -1;

    [SerializeField] private GameObject EndScene;

    public bool isGameOver = false;
    //private float startTime;

    public int starCount;
    public int heartCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        starCount = 0;
        heartCount = 3;
        isGameOver = false;
        //startTime = Time.time;
        stage = 0;
        heartsDisplay.sprite = heartSprites[heartCount];
        starsDisplay.sprite = starSprites[starCount];
        Debug.Log("Game Start");
        EndScene.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
            {
                return;
            }
        if (stage != prevStage)
            {
                prevStage = stage;
                BoilerScene1.SetActive(stage == 0);
                BoilerScene2.SetActive(stage == 2);
                SteamScene.SetActive(stage == 1); 
                //EndScene.SetActive(false);
            }
        
        if (stage == 0)
            {
                //Debug.Log("BoilerScene1");
                
                //BoilerScene1.GetComponentInChildren<TemperatureCheck>().Beginning();
                if (BoilerScene1.GetComponentInChildren<TemperatureCheck>().completedRound)
                {
                    stage++;
                    Debug.Log(stage);
                }
                
            }
        else if (stage == 2)
        
            {
                if (BoilerScene2.GetComponentInChildren<TemperatureCheck>().completedRound)
                {
                    stage++;
                    Debug.Log(stage);
                }
                
            }
        else if (stage == 1)
            {
                if(SteamScene.GetComponentInChildren<SteamerManagerScript>().completedRound)
                {
                    stage++;
                    Debug.Log(stage);
                }
            }
        else
            {   
                if (starCount >= 1 && heartCount >= 1)
                {
                    winner();
                }
                else
                {
                    loser();
                }
                isGameOver = true;
            }
    }

    public void UpdateUI()
        {
            if (heartsDisplay != null)
            {
                heartsDisplay.sprite = heartSprites[heartCount];
            }
            if (starsDisplay != null)
            {
                starsDisplay.sprite = starSprites[starCount];
            }
        }

    public void loseHeart()
        {
            if (isGameOver)
            {
                return;
            }
            heartCount--;
            UpdateUI();
            Debug.Log("HeartCount: " + heartCount);
            if (heartCount <= 0)
            {
                loser();
            }
        }
    public void addStar()
        {
            if (isGameOver)
            {
                return;
            }
            starCount++;
            UpdateUI();
            Debug.Log("Star Count: " + starCount);
            if (starCount >= 3)
            {
                winner();
            }
        }

    public void winner()
        {
            Debug.Log("Won Game");
            //isGameOver = true;
            stage = 3;
            showEnd();
            MinigamesManager.GetComponentInChildren<MinigamesManager>().DeclareCurrentMinigameWon();
            MinigamesManager.GetComponentInChildren<MinigamesManager>().EndCurrentMinigame(1.5f);
            
        }
    public void loser()
        {
            Debug.Log("Game Over");
            //isGameOver = true;
            stage = 3;
            showEnd();
            MinigamesManager.GetComponentInChildren<MinigamesManager>().DeclareCurrentMinigameLost();
            MinigamesManager.GetComponentInChildren<MinigamesManager>().EndCurrentMinigame(1.5f);
            
        }
    private void showEnd()
        {
            Debug.Log("End");
            isGameOver = true;
            BoilerScene1.SetActive(false);
            BoilerScene2.SetActive(false);
            SteamScene.SetActive(false);
            EndScene.SetActive(true);
        }
    

    
}
}


