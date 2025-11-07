using UnityEngine;
using UnityEngine.SceneManagement;

public class Dealership : MonoBehaviour
{
    public int sceneIndex;
    // public before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Car" && Input.GetKeyDown(KeyCode.I))
        {
            SceneManager.LoadSceneAsync(sceneIndex);
        }
    }
}
