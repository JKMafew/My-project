using System;
using System.Collections;
using System.Threading;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]

public class NpcChaseNavMesh : MonoBehaviour
{
    [Header("Target")]
    public Transform player;                 // arraste no Inspector (ou use tag)
    public string playerTag = "Player";

    [Header("Vision")]
    public float viewDistance = 15f;
    [Range(0f, 360f)]
    public float viewAngle = 90f;

    [Tooltip("Ponto de origem do 'olhar' (ex: cabe�a). Se vazio, usa o pr�prio transform.")]
    public Transform eyes;

    [Tooltip("Layers que bloqueiam a vis�o (paredes, cen�rio). N�O inclua o layer do Player aqui.")]
    public LayerMask obstacleMask;

    [Header("Chase")]
    public float repathInterval = 0.2f;      // evita SetDestination todo frame
    public float stopDistance = 1.5f;

    [Header("Memory (opcional)")]
    public float lostSightGraceTime = 0.8f;  // tempo "de toler�ncia" ap�s perder vis�o

    [Header("Prefabs")]
    public GameObject bullet;

    [Header("Shooting settings")]
    public float bulletSpeed = 3f;
    public float shootWait = 1f;
    public bool canShoot = true;
    public Transform Cannon;

    private NavMeshAgent agent;
    private float repathTimer;
    private float lostSightTimer;
    private bool canSee;
    public bool isWalking = false;
    private Spawner spawner;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = stopDistance;

        if (eyes == null) eyes = transform;

        if (player == null && !string.IsNullOrWhiteSpace(playerTag))
        {
            var go = GameObject.FindGameObjectWithTag(playerTag);
            if (go != null) player = go.transform;
        }
        
        spawner = FindObjectOfType<Spawner>();
    }

    void Update()
    {
        if (player == null) return;

        canSee = CanSeePlayer();

        if (canSee)
        {
            Shoot();
            lostSightTimer = lostSightGraceTime;
            ChasePlayer();
        }
        else
        {
            // "mem�ria" curta: continua indo para o �ltimo destino por um tempo
            if (lostSightTimer > 0f)
            {
                lostSightTimer -= Time.deltaTime;
                ChasePlayer();
            }
            else
            {
                if (!isWalking && !canSee)
                    StopChasing();
            }
        }
    }

    private void ChasePlayer()
    {
        repathTimer -= Time.deltaTime;
        if (repathTimer > 0f) return;
        repathTimer = repathInterval;

        // Evita ficar setando destino se o agente n�o est� em navmesh
        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void StopChasing()
    {
        // Op��o 1: parar onde est�
        agent.isStopped = true;

        // Op��o 2 (alternativa): voltar patrulha/idle aqui
        StartCoroutine(Walking());



        // agent.ResetPath();
    }

    private bool CanSeePlayer()
    {
        Vector3 origin = eyes.position;
        Vector3 target = player.position;

        // Ajuste vertical: mira um pouco acima do pivot (�til se o pivot do player for no p�)
        target += Vector3.up * 1.2f;

        Vector3 dir = target - origin;
        float dist = dir.magnitude;

        if (dist > viewDistance) return false;

        dir /= dist; // normaliza

        // Campo de vis�o
        float angle = Vector3.Angle(eyes.forward, dir);
        if (angle > viewAngle * 0.5f) return false;

        // Linha de vis�o: se bater em obst�culo antes, n�o v�
        if (Physics.Raycast(origin, dir, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            return false;

        return true;
    }

    // Gizmos para visualizar raio/�ngulo no editor
    void OnDrawGizmosSelected()
    {
        if (eyes == null) eyes = transform;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyes.position, viewDistance);

        Vector3 left = Quaternion.Euler(0, -viewAngle * 0.5f, 0) * eyes.forward;
        Vector3 right = Quaternion.Euler(0, viewAngle * 0.5f, 0) * eyes.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(eyes.position, left * viewDistance);
        Gizmos.DrawRay(eyes.position, right * viewDistance);
    }

    IEnumerator Walking()
    {
        isWalking = true;
        Debug.Log("entrou WAlking");
        float velocity = 5f;
        float timer = 0;
        float duration = 3;
        Vector3 rotation = new Vector3(0, UnityEngine.Random.Range(0,180), 0);
        while (timer < duration)
        {
            transform.Rotate(rotation * Time.deltaTime, Space.Self);
            transform.Translate(Vector3.forward * velocity * Time.deltaTime, Space.Self);
            timer += Time.deltaTime;
            yield return null; // espera o pr�ximo frame
        }
        yield return new WaitForSeconds(3f);
        isWalking = false;
        agent.isStopped = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (canSee && canShoot) Shoot();
    }
    private void Shoot()
    {
        if(canShoot)
        {
            Debug.Log("TEntando atirar");
        GameObject bala = Instantiate(bullet, Cannon.position, Cannon.rotation);
        bala.GetComponent<Rigidbody>().linearVelocity = bala.transform.forward * bulletSpeed;
        bala.GetComponent<Bullet>().enemyShooted = true;
        canShoot = false;
        StartCoroutine(CanShoot());
        }
    }
    private IEnumerator CanShoot()
    {
        yield return new WaitForSeconds(shootWait);
        canShoot = true;
    }

    private void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.EnemyDied();
        }
    }
}