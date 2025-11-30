using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private UIDocument UI;

    private Button Pause;
    private Button Resume;
    private Button Restart;
    private Button Level;

    private Parking parking;
    private VisualElement mainContainer;
    private bool isPaused = false;

    void Awake()
    {
        var root = UI.rootVisualElement;

        Pause = root.Q<Button>("Pause");
        Resume = root.Q<Button>("Resume");
        Restart = root.Q<Button>("Restart");
        Level = root.Q<Button>("Level");

        mainContainer = root.Q<VisualElement>("MainContainer");

        parking = GameObject.FindGameObjectWithTag("Parking").GetComponent<Parking>();

        if (Pause != null) Pause.clicked += PauseGame;
        if (Resume != null) Resume.clicked += ResumeGame;
        if (Restart != null) Restart.clicked += RestartGame;
        if (Level != null) Level.clicked += LoadNextLevel;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {
        // ✅ Prevent parking logic from hiding UI when paused
        if (parking != null && !isPaused)
        {
            if (parking.isCarParked)
                mainContainer.style.display = DisplayStyle.Flex;
            else
                mainContainer.style.display = DisplayStyle.None;
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;

        if (Pause != null) Pause.style.visibility = Visibility.Hidden;
        if (mainContainer != null) mainContainer.style.display = DisplayStyle.Flex;
    }

    private void ResumeGame()
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;

            if (mainContainer != null) mainContainer.style.display = DisplayStyle.None;
            if (Pause != null) Pause.style.visibility = Visibility.Visible;
        }
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        if (parking != null) parking.isCarParked = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void LoadNextLevel()
    {
        if (parking != null && parking.isCarParked)
        {
            Time.timeScale = 1f;
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            int nextSceneIndex = currentSceneIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                if (Level != null)
                {
                    Level.SetEnabled(false);
                    Level.text = "No More Levels";
                }
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mainContainer != null)
            mainContainer.style.display = DisplayStyle.None;

        if (Pause != null)
            Pause.style.visibility = Visibility.Visible;

        GameObject parkingObj = GameObject.FindGameObjectWithTag("Parking");

        if (parkingObj != null)
            parking = parkingObj.GetComponent<Parking>();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void StartGameFunction()
    {
        if (Pause != null)
            Pause.style.visibility = Visibility.Visible;
    }
}
