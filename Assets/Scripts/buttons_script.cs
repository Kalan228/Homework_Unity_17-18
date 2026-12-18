using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class buttons_script : MonoBehaviour
{

    [SerializeField] CanvasGroup mainMenu, settingsMenu, quitDialog;
    [SerializeField] Button startButton, settingsButton, quitButton, backButton, confirmButton, cancelButton;
    Tween currentTween;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu.alpha = 1; // прозрачность для анимации
        mainMenu.blocksRaycasts = true;
        settingsMenu.alpha = 0;
        settingsMenu.blocksRaycasts = false;
        quitDialog.alpha = 0;
        quitDialog.blocksRaycasts = false;

        startButton.onClick.AddListener(OnStartClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        quitButton.onClick.AddListener(OnQuitClicked);
        backButton.onClick.AddListener(OnBackClicked);
        confirmButton.onClick.AddListener(OnConfirmClicked);
        cancelButton.onClick.AddListener(OnCancelClicked);
    }

    void OnStartClicked() => Switch(mainMenu, null);
    void OnSettingsClicked() => Switch(mainMenu, settingsMenu);
    void OnBackClicked() => Switch(settingsMenu, mainMenu);
    void OnQuitClicked() => Switch(mainMenu, quitDialog);
    void OnCancelClicked() => Switch(quitDialog, mainMenu);
    void OnConfirmClicked() => Application.Quit();

    // от какой сцены в какую
    void Switch(CanvasGroup from, CanvasGroup to)
    {
        if (currentTween != null && currentTween.IsPlaying()) return;

        from.blocksRaycasts = false;

        var seq = DOTween.Sequence();
        seq.Append(DOTween.To(() => from.alpha, (x) => from.alpha = x, 0f, 0.3f)); // прозрачность меняем до 0 (анимация)

        if (to != null)
        {
            to.blocksRaycasts = true;
            seq.Append(DOTween.To(() => to.alpha, x => to.alpha = x, 1f, 0.3f)); // прозрачность меняем до 1 (анимация)
        }

        seq.OnComplete(() =>
        {
            currentTween = null;
            if (to == null) SceneManager.LoadScene("SampleScene");
        });
        currentTween = seq;
    }
}

