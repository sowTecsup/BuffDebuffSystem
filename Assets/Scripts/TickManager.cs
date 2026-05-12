using UnityEngine;
using System;

public class TickManager : MonoBehaviour
{
   // public static TickManager Instance;

    public static event Action OnTick;

    private float timer;

    private const float TICK= 1f;

    private void Awake()
    {
       // Instance = this;
    }
    private void OnEnable()
    {
        
    }
    void Start()
    {
        
    }

    private void FixedUpdate()
    {
        float dt = Time.deltaTime;

        timer += dt;

        while (timer >= TICK)
        {
            timer -= TICK;
            OnTick?.Invoke();
        }
    }
}
