using System.Collections;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Spawner : MonoBehaviour
{
    public GameObject go; // vai passar o prefab do 
    [SerializeField] private NavMeshSurface surface; // vai passar a superficie
    public string enemyTag;
    
    private int activeEnemies = 0;
    private const int maxEnemies = 5;

   private void Start()
    {

        StartCoroutine(waitTime(3));
    }

    IEnumerator waitTime(int seconds)
    {

        yield return new WaitForSeconds(seconds);
        
        if (activeEnemies < maxEnemies)
        {
            GameObject Enemy = Instantiate(go, GetPointInSurface(), Quaternion.identity);
            Enemy.tag = enemyTag;
            activeEnemies++;
        }
        
        StartCoroutine(waitTime(5));
    }
    
    public void EnemyDied()
    {
        activeEnemies--;
    }

    public Vector3 GetPointInSurface()
    {
        Bounds bounds = surface.navMeshData.sourceBounds; // pega as bordas do navmesh

        float x = Random.Range(bounds.min.x, bounds.max.x); // max e minimas, na documenta��o achei Extents como metade, meio raio das ideias
        float z = Random.Range(bounds.min.z, bounds.max.z);

        Vector3 randomPoint = new Vector3(x, surface.transform.position.y, z); // criando o Vector3 pra pegar no if abaixo

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 50f, NavMesh.AllAreas)) //Vai pegar o ponto que vai spawnar
        {
            return hit.position; // se der certo, spawna num lugar aleat�rio
        }

        return surface.transform.position; // se n der certo, spawna no centro mesmo
    }

}
