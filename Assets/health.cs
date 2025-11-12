using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class health : MonoBehaviour
{
    public bool Healthy = true;
    public Sprite Healthysprite;
    public Sprite Sicksprite;
    public SpriteRenderer spriteRenderer;
    const float TIME_UNTIL_RECOVERY = 3;  // Time in seconds until recovering
    float _timeLastInfected;  // Will store time since we were last infected

    // Start is called before the first frame update
    void Start()
    {
        // spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }



    // Update is called once per frame
    void Update()
    {
        if (!Healthy) {
            // Current time - time last infected = time since you were last infected
            float timeSinceLastInfected = Time.time - _timeLastInfected;

            // Check when we haven't been infected for more than `TIME_UNTIL_RECOVERY` secs
            if (timeSinceLastInfected > TIME_UNTIL_RECOVERY)
            {
                Recover();  // TODO: This function should turn us healthy again :D
            }

        }
    
    }


/* Your OnCollisionEnter2D function should be updated to set `_timeLastInfected = Time.time;` to demonstrate that the person has just touched an infected person!*/

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject otherObject = collision.gameObject;
        if (otherObject.CompareTag("person"))
        {
            health other = collision.gameObject.GetComponent<health>();
            print("collision detected");
            if (other != null && !other.Healthy)
            {
                GetSick();  // TODO: This function should turn us sick :(
                print("collision successful");
            }

        }
    }

    void GetSick()
    {
        Healthy = false;
        _timeLastInfected = Time.time;
        UpdateSprite();
    }

    void Recover()
    {
        Healthy = true;
        UpdateSprite();
    }

     void UpdateSprite()
        {
            if (spriteRenderer == null)
            {
                return;
            }
            if (!Healthy)
            {
                spriteRenderer.sprite = Sicksprite;
            }
            else
            {
                spriteRenderer.sprite = Healthysprite;
            }
        }
    }
