using System.Collections.Generic;
using UnityEngine;

public class AR_Chip : MonoBehaviour
{
    public GameObject chipPrefab;
    List<GameObject> chips = new List<GameObject>();
    int chipsNeeded;
    public int playerNumber;
    float chipOffset = 0.02f;
    public void Awake()
    {
        // Stack should only have this chip
        chips.Clear();
        chips.Add(gameObject);
    }

    private void Update()
    { 
        // Should check pot instead pof player chips
        if (playerNumber >= (int)PlayerOrder.NUM_OF_PLAYERS)
            chipsNeeded = BetManager.Instance.pot / BetManager.Instance.minBet;
        else
            chipsNeeded = BetManager.Instance.chips[playerNumber] / BetManager.Instance.minBet;

        // Need to destroy chips
        if (chips.Count > chipsNeeded)
        {
            for (int i = chipsNeeded; i < chips.Count; i++)
            {
                Destroy(chips[i]);
            }
            foreach (GameObject item in chips) 
            { 
                if (item == null)
                    chips.Remove(item);
            }
        }
        // Need to add chips
        else if (chips.Count < chipsNeeded)
        {
            int chipsToAdd = chipsNeeded - chips.Count;
            for (int i = 0; i < chipsToAdd; i++) 
            {
                GameObject newChip = Instantiate(chipPrefab, transform.position + new Vector3(0, chipOffset * chips.Count, 0), Quaternion.identity);
                chips.Add(newChip);
                newChip.transform.SetParent(gameObject.transform);
            }
        }
    }

    public void DestroyStack()
    {
        foreach(GameObject item in chips)
        {
            if (item == gameObject)
                continue; // This chip needs to be deleted last
            Destroy(item);

        }
        chips.Clear();
        Destroy(gameObject);
    }
}
