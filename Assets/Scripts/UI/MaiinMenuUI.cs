using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class MaiinMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;
    [Header("View")]
    [SerializeField] private GameObject authorsView;
    [SerializeField] private Dropdown dropdownCharapter;
    void Start()
    {
        playButton.onClick.AddListener(StartLevel1);
        exitButton.onClick.AddListener(ExitGame);
    }
    
    private void StartLevel1()
    {
        SceneManager.LoadScene("Level1");
    }
    private void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
