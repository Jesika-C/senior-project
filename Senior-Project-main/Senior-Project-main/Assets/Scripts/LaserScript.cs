using System.Collections;
using System.Threading;
using UnityEngine;

public class LaserScript : MonoBehaviour
{
    public Transform pointA, pointB;
    Renderer ren;
    BoxCollider2D col;
    [SerializeField] int timerOn = 5, timerOff = 2;


    void Start()
    {
        ren = GetComponent<Renderer>();
        col = GetComponent<BoxCollider2D>();
        CreateLaser();
        StartCoroutine(OnOff());
    }

    void CreateLaser()
    {
        transform.position = (pointA.position + pointB.position) / 2f;

        Vector3 direction = pointB.position - pointA.position;
        float distance = direction.magnitude;

        transform.localScale = new Vector3(distance, transform.localScale.y, transform.localScale.z);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    IEnumerator OnOff()
    {
        while (true)
        {
            ren.enabled = true;
            col.enabled = true;
            yield return new WaitForSeconds(timerOn);
            ren.enabled = false;
            col.enabled = false;
            yield return new WaitForSeconds(timerOff);
        }
    }
}

