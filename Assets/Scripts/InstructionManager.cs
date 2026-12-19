using UnityEngine;

//This script is used to control the instructions panel that shows up at the beginning.
//It hides the panel and triggers a sound when the button is pressed.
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
