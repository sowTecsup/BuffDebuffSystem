using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TickManager.OnTick += () => Debug.Log("Tick");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
