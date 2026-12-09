
using UnityEngine;
using UnityEngine.SceneManagement;

public class FlagController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 確認碰到旗子的是企鵝
        if (other.gameObject.name == "penguin")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}
