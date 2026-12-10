
using UnityEngine;
using UnityEngine.SceneManagement;

public class FlagController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "penguin")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
