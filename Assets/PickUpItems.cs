using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PickUpItems : MonoBehaviour
{
    public string colliderGOName = "";
    public string colliderItemName = "";
    public string debugHelper = "";
    public List<Item> itemList = new List<Item>();
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void OnTriggerEnter(Collider coll)
    {
        colliderGOName = coll.gameObject.name;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, 100f))
        {
            debugHelper = hit.collider.gameObject.name;
            Item pickupItem = hit.collider.gameObject.GetComponent<Item>();
            colliderItemName = "";
            if (pickupItem != null)
                colliderItemName = coll.gameObject.name;
            return;
        }
    }

    void OnTriggerExit(Collider coll)
    {
        
    }
}
