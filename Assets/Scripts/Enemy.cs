using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform patrolPointA;
    [SerializeField] private Transform patrolPointB;
    [SerializeField] private float speed = 2f;

    private Vector3 pointA;
    private Vector3 pointB;
    private Vector3 target;

    private void Start()
    {
        GameManager.Instance.RegisterEnemy(gameObject);

        pointA = patrolPointA.position;
        pointB = patrolPointB.position;
        target = pointB;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed *  Time.deltaTime);

        if (transform.position == target)
        {
            target = target == pointA ? pointB : pointA;
        }
    }

    public void Defeat()
    {
        GameManager.Instance.EnemyDefeated(gameObject);
    }
}
