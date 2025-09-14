using UnityEngine;

public class MichelleController : MonoBehaviour
{
    private Animator animator;
    private int currentIndex = 0;
    private int totalAnimations = 3; // Dance1, Dance2, Dance3

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("isDancing", false);
        animator.SetInteger("animationIndex", 0);
    }

    void Update()
    {
        // Toggle dance mode ON/OFF with D
        if (Input.GetKeyDown(KeyCode.D))
        {
            bool isDancing = animator.GetBool("isDancing");
            animator.SetBool("isDancing", !isDancing);

            if (!isDancing)
                animator.SetInteger("animationIndex", currentIndex);
        }

        // Cycle dances with Spacebar
        if (Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetBool("isDancing", true); // auto-enable dancing
            currentIndex = (currentIndex + 1) % totalAnimations;
            animator.SetInteger("animationIndex", currentIndex);
        }

        // Direct dance selection with 1/2/3
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            animator.SetBool("isDancing", true);
            currentIndex = 0;
            animator.SetInteger("animationIndex", currentIndex);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            animator.SetBool("isDancing", true);
            currentIndex = 1;
            animator.SetInteger("animationIndex", currentIndex);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            animator.SetBool("isDancing", true);
            currentIndex = 2;
            animator.SetInteger("animationIndex", currentIndex);
        }

        // Stop dancing with Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            animator.SetBool("isDancing", false);
        }
    }
}
