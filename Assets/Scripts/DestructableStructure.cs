using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestructableStructure : MonoBehaviour
{
    public int health = 100;
    public GameObject Droppables;
    public enum materialType { Wood, Stone, Metal }
    public materialType ChosenMaterial;
    public void takeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Instantiate(Droppables, new Vector3(transform.position.x, transform.position.y + 3, transform.position.z), Quaternion.identity);
            switch (ChosenMaterial)
            {//maybe future addition? like for sound or footsteps
                case materialType.Wood:
                    break;
                case materialType.Stone:
                    break;
                default:
                    Debug.Log("No Loot found :P");
                    break;
            }
            Destroy(gameObject);
        }
    }
}
