using UnityEngine;

public class PetStatusController : MonoBehaviour
{
    [Header("Status Values")]
    [SerializeField] private float food = 100f;
    [SerializeField] private float sleep = 100f;
    [SerializeField] private float fun = 100f;

    [Header("Decrementation Rates (per second)")]
    [SerializeField] private float foodDecreaseRate = 1f;
    [SerializeField] private float sleepDecreaseRate = 1.5f;
    [SerializeField] private float funDecreaseRate = 2f;

    [Header("Limits")]
    [SerializeField] private float minValue = 0f;
    [SerializeField] private float maxValue = 100f;

    public float Food => food;
    public float Sleep => sleep;
    public float Fun => fun;

    private float timer;
    private const float UPDATE_INTERVAL = 0.2f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= UPDATE_INTERVAL)
        {
            DecrementValues(timer);
            timer = 0f;
        }
    }

    private void DecrementValues(float deltaTime)
    {
        if (food > minValue)
            food = Mathf.Max(minValue, food - foodDecreaseRate * deltaTime);

        if (sleep > minValue)
            sleep = Mathf.Max(minValue, sleep - sleepDecreaseRate * deltaTime);

        if (fun > minValue)
            fun = Mathf.Max(minValue, fun - funDecreaseRate * deltaTime);
    }

    public void AddFood(float amount) => food = Mathf.Clamp(food + amount, minValue, maxValue);
    public void AddSleep(float amount) => sleep = Mathf.Clamp(sleep + amount, minValue, maxValue);
    public void AddFun(float amount) => fun = Mathf.Clamp(fun + amount, minValue, maxValue);

    public void ResetAll()
    {
        food = maxValue;
        sleep = maxValue;
        fun = maxValue;
    }
}
