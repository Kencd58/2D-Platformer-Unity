using UnityEngine;

public class CoolDown_Example : MonoBehaviour
{
    private SpriteRenderer sr;
    [SerializeField] private float redColorDuration = 1;
    public float currentTime = 0 ;
    public float lastTimeDamaged;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        currentTime = Time.time;
        if ( currentTime > lastTimeDamaged + redColorDuration)
        {
            if ( sr.color != Color.white)
            {
                ResetColor();
            }
        }

    }


    public void TakeDamage()
    { 
        sr.color = Color.red;
        lastTimeDamaged = Time.time;

    }
    public void ResetColor()
    {
        sr.color = Color.white;
    }
}
