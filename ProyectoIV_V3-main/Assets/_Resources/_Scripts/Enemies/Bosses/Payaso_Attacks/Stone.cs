using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Stone : MonoBehaviour
{
    public enum chooseStoneVelocity
    {
        Slow,
        Normal,
        Fast
    }
    public chooseStoneVelocity stoneVelocity;

    [SerializeField] Transform player;
    float timePrehit;
    [SerializeField] float velocity;
    [SerializeField] float timeToHit;
    [SerializeField] float hit_velocity;
    bool chase=true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform; 

    }

    public void Enable( float _timeToHit)
    {
        print("enable");
        timePrehit = _timeToHit;
        /*
        chooseStoneVelocity _vel,
        if (_vel == chooseStoneVelocity.Slow)
        {
            velocity *= 0.5f;
        }
        else if (_vel == chooseStoneVelocity.Normal)
        {
            
        }
        else
        {
            velocity *= 2;
        }
        */
    }

    private void Update()
    {
        if (chase)
        {
            timePrehit -= Time.deltaTime;
            Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, velocity * Time.deltaTime);

            if (timePrehit <= 0)
            {
                chase = false;
                StartCoroutine(HitGroundAfterDelay(timeToHit));
            }
        }
    }

    private IEnumerator HitGroundAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Vector3 groundPosition = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 dirToGround=(groundPosition - this.transform.position).normalized;
        while (transform.position.y > groundPosition.y)
        {
            transform.position += dirToGround * hit_velocity * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, groundPosition, hit_velocity * Time.deltaTime);
            yield return null;
        }
        yield return null;
    }
}
