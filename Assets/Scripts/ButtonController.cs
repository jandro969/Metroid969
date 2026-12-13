using UnityEngine;

/// <summary>
/// Puente para los botones de la UI. Se mantiene para no perder los OnClick del Inspector:
/// GameDataControl vive en otra escena (DontDestroyOnLoad), así que los botones
/// no pueden enlazarse directamente a él.
/// </summary>
public class ButtonController : MonoBehaviour
{
    public void OnPlayButton() => GameDataControl.Instance.StartNewGame();
    public void OnMenuButton() => GameDataControl.Instance.GoToMenu();
    public void OnCreditsButton() => GameDataControl.Instance.GoToCredits();
    public void OnExitButton() => GameDataControl.Instance.QuitGame();
}
