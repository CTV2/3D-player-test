using UnityEngine;
using UnityEngine.AI;

public class enemy_tracker : MonoBehaviour
{
    enum State {CHASING,PATROL,IDLE}

    [SerializeField] private GameObject[] locations;
    [SerializeField] private GameObject Enemy; 

    private NavMeshAgent nav;
    private GameObject player;
    private int currentLocation = 0;

    private State state = State.PATROL;
    void Start()
    {
        nav = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player");
        Debug.Log(player);
        locations = new GameObject[]
        {
            GameObject.Find("pole1"),
            GameObject.Find("pole2"),
            GameObject.Find("pole3"),
            GameObject.Find("pole4")

        };
        nav.SetDestination(locations[0].transform.position);
        
        
    }

    // Update is called once per frame
    void Update()
    {
        // distance to player 
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < 5f)
        {
            StartChase();
        }
        else if (distance > 20)
        {
            StartPatrol();
        }
        
        if (state == State.PATROL && nav.remainingDistance < 0.6f){
            nav.SetDestination(locations[++currentLocation % locations.Length].transform.position);
    }
}


void SetState(State newState)
    {
        state = newState;
        Debug.Log(state);
    }
void StartChase()
    {
         if (state is State.CHASING) return;
        SetState(State.CHASING);
    }

void StartPatrol()
    {
        SetState(State.PATROL);
        nav.speed = 3.5f;
        nav.SetDestination(locations[currentLocation].transform.position);
    }

}
