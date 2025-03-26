using UnityEngine;
using UnityEditor;

public class BoxSpawner : MonoBehaviour
{
    public float Weight;
    private Quaternion EnemyRotation;
    private Vector3 SpawnPoint;
    void OnDrawGizmos()
    {
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        
        //Debug Utility
        //SpawnEnemy();
        //Gizmos.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one);
        //Gizmos.DrawSphere(SpawnPoint, 0.5f);
    }

    void Start()
    {
        EnemyRotation = Quaternion.LookRotation(-transform.position, Vector3.up);
        EnemyManager.EnemyManagerInstance.AddASpawner(this, Weight);
    }

    public void SpawnEnemy(GameObject EnemyToSpawn)
    {
        //Local offset of bounds
        float XOffset = Random.Range(-1, 1) * transform.localScale.x*0.5f;
        float ZOffset = Random.Range(-1, 1) * transform.localScale.z*0.5f;
        SpawnPoint = new Vector3(XOffset, 0, ZOffset);

        // Calculate the offset Position, relatively to gameObject rotation
        SpawnPoint = gameObject.transform.rotation * SpawnPoint;

        SpawnPoint += transform.position;
        Instantiate(EnemyToSpawn, SpawnPoint, EnemyRotation);
    }
}