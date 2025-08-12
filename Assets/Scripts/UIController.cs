using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public static UIController instance;
    public Slider fuelSlider;
    public List<VisualElement> hearts;
    public Label variableLabel;
    public Label speedText;
    Label loadingLabel;
    Button playButton;
    Button quitButton;
    Button retryButton;
    Button menuButton;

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

        UIDocument ui = GetComponent<UIDocument>();
        var root = ui.rootVisualElement;
        fuelSlider = root.Q<Slider>("CustomSlider");
        if (fuelSlider != null)
        {
            fuelSlider.SetEnabled(false);
            fuelSlider.style.opacity = 1;
        }
        hearts = root.Query("Heart").ToList();
        variableLabel = root.Q<Label>("VariableLabel");
        speedText = root.Q<Label>("SpeedText");
        loadingLabel = root.Q<Label>("LoadingLabel");

        playButton = root.Q<Button>("PlayButton");
        quitButton = root.Q<Button>("QuitButton");
        playButton.clicked += LoadGame;
        quitButton.clicked += QuitGame;
    }

    public void LoadButtons()
    {
        UIDocument ui = GetComponent<UIDocument>();
        var root = ui.rootVisualElement;

        loadingLabel = root.Q<Label>("LoadingLabel");
        retryButton = root.Q<Button>("RetryButton");
        menuButton = root.Q<Button>("MenuButton");
        retryButton.clicked += LoadGame;
        menuButton.clicked += LoadMenu;
    }

    void LoadGame()
    {
        SceneManager.LoadScene("Game");
        loadingLabel.visible = true;
    }

    void LoadMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Quit in Unity Editor
#endif

        Application.Quit(); // Quit in build
    }

    public void UpdateSpeedText(float speed)
    {
        speedText.text = string.Format("Velocidade: {0:f1} m/s", speed);
        if (speed > 5)
        {
            speedText.style.color = Color.red;
        }
        else
        {
            speedText.style.color = Color.black;
        }
    }
}

