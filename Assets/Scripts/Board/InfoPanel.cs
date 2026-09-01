using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    [SerializeField]
    private GameObject infoPanel;

    private void Start()
    {
        infoPanel.SetActive(false);
    }

    public void OpenInfo()
    {
        infoPanel.SetActive(true);
    }

    public void CloseInfo()
    {
        infoPanel.SetActive(false);
    }
}