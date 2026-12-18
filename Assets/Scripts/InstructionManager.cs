using UnityEngine;

public class InstructionManager : MonoBehaviour
{
    public GameObject panel;
    public AudioSource clickSound;

    public void Close()
    {
        clickSound.Play();
        panel.SetActive(false);
    }
}
