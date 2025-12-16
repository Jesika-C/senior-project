using System.Collections;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class CrushingObjectScript : MonoBehaviour
{
    [SerializeField] float speed;
    Vector3 targetPos;
    public GameObject ways;
    public Transform[] waypoints;
    int pointIndex, pointCount, direction = 1;

    [SerializeField] float waitDuration;
    int speedMultiplier = 1;


    //uses waypoint array in case we want more points ?? no clue but shoutout tutorials
    void Awake()
    {
        waypoints = new Transform[ways.transform.childCount];

        for (int i = 0; i < ways.gameObject.transform.childCount; i++)
        {
            waypoints[i] = ways.transform.GetChild(i).gameObject.transform;
        }
    }

    void Start()
    {
        pointCount = waypoints.Length;
        pointIndex = 1;
        targetPos = waypoints[pointIndex].transform.position;
    }

    void Update()
    {
        var step = speedMultiplier * speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);

        if (transform.position == targetPos)
        {
            NextPoint();
        }

    }


    void NextPoint()
    {
        if (pointIndex == pointCount - 1)
        {
            direction = -1;
            speed /= 2;
        }

        if (pointIndex == 0)
        {
            speed *= 2;
            direction = 1;
        }

        pointIndex += direction;
        targetPos = waypoints[pointIndex].transform.position;
        StartCoroutine(Stall());
    }


    IEnumerator Stall()
    {
        speedMultiplier = 0;
        yield return new WaitForSeconds(waitDuration);
        speedMultiplier = 1;
    }

}