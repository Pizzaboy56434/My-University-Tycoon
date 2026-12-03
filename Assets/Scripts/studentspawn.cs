using UnityEngine;

public class StudentSpawner : MonoBehaviour
{
    public GameObject studentPrefab;

    [Header("Spawn Settings")]
    public int maxStudentsInWorld = 10; 
    public int studentsPerRoom = 2;    

    public void SpawnStudent()
    {
        if (studentPrefab == null) return;

       
   
        int currentStudentCount = Object.FindObjectsByType<navmesh>(FindObjectsSortMode.None).Length;

        
        if (currentStudentCount >= maxStudentsInWorld)
        {
            Debug.Log("Campus is full! Cannot spawn more students.");
            return;
        }

        
        for (int i = 0; i < studentsPerRoom; i++)
        {
            
            if (currentStudentCount >= maxStudentsInWorld) break;

            Vector3 randomOffset = new Vector3(
                Random.Range(-2f, 2f),
                0,
                Random.Range(-2f, 2f)
            );

            Instantiate(studentPrefab, transform.position + randomOffset, Quaternion.identity);
            currentStudentCount++; 
        }
    }
}

// spawns students on campus taking reference to the waypoint script limiting to 2 per room and 20 on campus.