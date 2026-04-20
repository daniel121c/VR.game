using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    NavMeshAgent agent;
    GameObject player;
    TMP_Text text;
    static int nofEnemy;
    GameObject textObj;
    // Start is called before the first frame update
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        text = GameObject.Find("TextScore").GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            agent.SetDestination(player.transform.position);

            if (Vector3.Distance(transform.position, player.transform.position) < 2f)
            {
                Debug.Log("Destroy player");
                Destroy(player);
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag=="projectile")
        {
            text.text = (nofEnemy++).ToString();
            Destroy(this.gameObject);
        }
    }
}
