using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject[] characters;   // Assign your 3 characters in Inspector
    private int activeIndex = 0;

    void Start()
    {
        SetActiveCharacter(0); // Start with the first character
    }

    // Called by "Next" button
    public void NextCharacter()
    {
        int next = (activeIndex + 1) % characters.Length;
        SetActiveCharacter(next);
    }

    // Called by "Back" button
    public void PreviousCharacter()
    {
        int prev = (activeIndex - 1 + characters.Length) % characters.Length;
        SetActiveCharacter(prev);
    }

    // Core logic: activates one character, disables the rest
    private void SetActiveCharacter(int index)
    {
        for (int i = 0; i < characters.Length; i++)
        {
            bool isActive = (i == index);
            characters[i].SetActive(isActive);

            if (isActive)
            {
                Animator anim = characters[i].GetComponent<Animator>();
                AudioSource audio = characters[i].GetComponent<AudioSource>();

                if (anim != null) anim.SetBool("isDancing", true);

                if (audio != null)
                {
                    audio.Stop(); // restart sound each time
                    audio.Play();
                }
            }
        }

        activeIndex = index;
    }
}
