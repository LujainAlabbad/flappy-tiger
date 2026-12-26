using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    // Must match your game scene's name exactly
    public string gameSceneName = "SampleScene";

    // Optional: a text that shows which level is selected
    public Text selectedLevelText;

    [Header("Shop (Phase 2)")]
    public GameObject shopPanel;            // the panel opened by the Shop button
    public string[] characterNames;         // same order as the sprites in characterSkin
    public GameObject[] selectedMarks;      // one "Selected" label per character card
    public Text titleText;
    public Text selectedCharacterText;      // optional

    void Start()
    {
        // In case we came back here from a frozen win screen
        Time.timeScale = 1f;

        // PHASE 2: remember the last chosen character
        GameSettings.selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);

        if (shopPanel != null) shopPanel.SetActive(false);
        updateLabel();
        updateShop();
    }

    // Hook these to the Level 1 and Level 2 buttons
    public void SelectEasy()
    {
        GameSettings.level = 1;
        updateLabel();
    }

    public void SelectHard()
    {
        GameSettings.level = 2;
        updateLabel();
    }

    // Hook this to the PLAY button
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // ---------- Shop (Phase 2) ----------
    public void OpenShop()
    {
        shopPanel.SetActive(true);
        updateShop();
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    // Hook each character card's button to this with its number (0, 1, 2, ...)
    public void SelectCharacter(int index)
    {
        GameSettings.selectedCharacter = index;
        PlayerPrefs.SetInt("SelectedCharacter", index);
        PlayerPrefs.Save();
        updateShop();
    }

    void updateShop()
    {
        int sel = GameSettings.selectedCharacter;

        if (selectedMarks != null)
        {
            for (int i = 0; i < selectedMarks.Length; i++)
            {
                if (selectedMarks[i] != null) selectedMarks[i].SetActive(i == sel);
            }
        }

        // Menu title follows the chosen character: FLAPPY TIGER / CAT / ELEPHANT
        if (titleText != null && characterNames != null && sel < characterNames.Length)
        {
            titleText.text = "FLAPPY " + characterNames[sel].ToUpper();
        }
    }
    void updateLabel()
    {
        if (selectedLevelText == null) return;

        if (GameSettings.level == 2)
        {
            selectedLevelText.text = "Selected: Level 2 (Hard)";
        }
        else
        {
            selectedLevelText.text = "Selected: Level 1 (Easy)";
        }
    }
}