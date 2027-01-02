using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Boat : MonoBehaviour
{
    public Vector2 newPosition;
    private Transform Player;
    public string nam;
    public Animator anim;
    public float sec=1f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player = collision.transform;
            anim.Play("fade");
            StartCoroutine(DelayFade());
        
        }
    }
    IEnumerator DelayFade()
    {
        yield return new WaitForSeconds(sec);
        Player.position = newPosition;
        SceneManager.LoadScene(nam);
    }
}
