using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public GameObject finishUI; // Reference to the Finish UI panel

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Show the finish UI
            finishUI.SetActive(true);

            // Pause the game so player stops moving
            Time.timeScale = 0f;
        }
    }
}
