using UnityEngine;

public class TargetMovement : MonoBehaviour
{
    [Header("Bewegungseinstellungen")]
    public float speed = 200f;          
    public float distance = 150f;       

    private RectTransform rectTransform;
    private Vector2 startPosition;
    private int direction = 1;         
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
       
        if (rectTransform != null)
        {
            startPosition = rectTransform.anchoredPosition;
        }
    }

    private void Update()
    {
        if (rectTransform == null) return;

        
        Vector2 currentPosition = rectTransform.anchoredPosition;
        currentPosition.x += speed * direction * Time.deltaTime;
        rectTransform.anchoredPosition = currentPosition;

        
        if (Mathf.Abs(currentPosition.x - startPosition.x) >= distance)
        {
            direction *= -1; 
        }
    }
}