using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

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
        if (state == State.CHASING) {
            UpdateChasing();
        }

 
         if (state == State.PATROL && nav.remainingDistance < 0.6f)
    {
        GoToNextValidLocation();
    }
}

void GoToNextValidLocation()
{
    int attempts = 0;

    do
    {
        currentLocation = (currentLocation + 1) % locations.Length;
        attempts++;

        // prevent infinite loop if all are null
        if (attempts > locations.Length) return;

    } while (locations[currentLocation] == null);

    nav.SetDestination(locations[currentLocation].transform.position);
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

    void UpdateChasing()
    {
        nav.isStopped = false;
        nav.SetDestination(player.transform.position);
        nav.speed = 7f;
    }

     //Reset level if player is caught
 // Change the method name and the parameter type
 [SerializeField] private GameObject explosionPrefab;
private void OnTriggerEnter(Collider other)
{

    if (other.CompareTag("Player"))
    {   
        Debug.Log("Player touched the Enemy trigger bubble!");
        
    
        FPController playerHealth = other.GetComponent<FPController>();

        if (playerHealth != null)
        {
        
            if (playerHealth.CurrentHealth <= 1)
            {
                SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
                SceneManager.LoadScene("MainMenu");
            }
            else 
            {
                if (explosionPrefab != null)
                {
                
                    Instantiate(explosionPrefab, transform.position, transform.rotation);
                }
                playerHealth.TakeDamage(1);
                Debug.Log("Player took damage! Current Health: " + playerHealth.CurrentHealth);
                Destroy(gameObject); // Remove the enemy
            }
        }
    }
}

}
