using UnityEngine;
using UnityEngine.EventSystems;
 
public class Target : MonoBehaviour, IPointerClickHandler
{
    private GameManager gameManager;
 
    [Header("Punkte fuer diesen Zieltyp")]
    public int pointValue = 10;
    [Header("Audio")]
    public AudioClip hitSound;
 
    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

       
        
    }
 
 
    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameManager != null)
        {
           
            gameManager.IncrementScore(pointValue);
            
        }
         if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position);
        }
        

        Destroy(gameObject);
    }
 
       
       
    
 
}
