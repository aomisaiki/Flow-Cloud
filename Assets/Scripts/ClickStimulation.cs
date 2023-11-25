using UnityEngine;

public class ClickStimulation : MonoBehaviour
{
    [SerializeField] private SceneTransitionManager manager;

    public void OnButtonClick()
    {
        manager.GoToSceneAsync(1);
    }

    [ContextMenu("SimulateButtonClick")]
    public void SimulateButtonClick()
    {
        OnButtonClick();
    }
}
