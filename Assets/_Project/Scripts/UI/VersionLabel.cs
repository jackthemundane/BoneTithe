using TMPro;
using UnityEngine;

public class VersionLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    void Start()
    {
        label.text = $"v{Application.version}";
    }
}