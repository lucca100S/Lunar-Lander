using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] int score;
    int scoreGoal = 3;
    int currentPlatformIndex = -1;
    [SerializeField] int health = 3;

    public GameObject[] platforms;
    public bool gameOver = false;
    public VisualTreeAsset gameOverPanel;
    public VisualTreeAsset victoryPanel;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnableRandomPlatform();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Score()
    {
        score++;
        UIController.instance.variableLabel.text = $"Plataformas pousadas: {score}/{scoreGoal}";

        if (score >= scoreGoal)
        {
            platforms[currentPlatformIndex].SetActive(false);
            UIController.instance.GetComponent<UIDocument>().visualTreeAsset = victoryPanel;
            UIController.instance.LoadButtons();
            gameOver = true;
        }
        else
        {
            EnableRandomPlatform();
        }
    }

    void EnableRandomPlatform()
    {
        int platformIndex;
        do
        {
            platformIndex = Random.Range(0, platforms.Length);
        } while (currentPlatformIndex == platformIndex);

        if (currentPlatformIndex != -1)
        {
            platforms[currentPlatformIndex].SetActive(false);
        }
        
        platforms[platformIndex].SetActive(true);

        currentPlatformIndex = platformIndex;
    }

    public void Damage()
    {
        health--;
        UIController.instance.hearts[health].visible = false;

        if (health <= 0)
        {
            gameOver = true;
            UIController.instance.GetComponent<UIDocument>().visualTreeAsset = gameOverPanel;
            UIController.instance.LoadButtons();
        }
    }

    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
