using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Start is called before the first frame update
public class PersonSpawner : MonoBehaviour
{
    [Header("Assign your Prefab object here:")]
    public GameObject Person;
    void Start()
    {
        SpawnPeople(20);  // Spawn 20 people into the world
    }

    /// <summary>
    /// This function spawns in a bunch of objects into the world,
    /// where each represents a distinct "Person" object.
    /// </summary>
    /// <param name="numPeople">The number of spawned people.</param>
    void SpawnPeople(int numPeople)

    {
        //float leftEdge = -9.8239f + (1.626142f / 2);
        //float rightEdge = 9.8426f - (1.435393f / 2);
        //float topEdge = 4.3408f - (1.544032f / 2);
        //float bottomEdge = -4.41f + (1.237839f / 2);
        for (int i = 0; i < numPeople; i++)
        {
            float x_pos = Random.Range(-8,8);
            float y_pos = Random.Range(-3,4);
            Vector2 pos = new Vector2(x_pos, y_pos);
            // You can generate a random float like: Random.Range(-100f, 100f)
            // You'll want to choose numbers that fit within your screen!
            Instantiate(Person, pos, Quaternion.identity);
            print("DEBUG: Spawning one person!");
        }
    }

}
