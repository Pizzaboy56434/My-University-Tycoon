using UnityEngine;
using TMPro;

public class RatingSystem : MonoBehaviour
{
    public TextMeshProUGUI ratingText;
    public BuildingManager buildManager;

    [Header("Formula Settings")]
    public float campusCapacity = 4f; 
    private float lastRating = -1f;
    private bool isPopping = false;
    private float popTimer = 0f;
    void Update()
    {
        if (buildManager == null || ratingText == null) return;

        
        int totalRooms = buildManager.numberOfClassrooms + buildManager.numberOfLibraries + buildManager.numberOfCanteens;

        
        StudentStats[] students = FindObjectsByType<StudentStats>(FindObjectsSortMode.None);

        float totalHappiness = 0f;
        float averageHappiness = 0f;

       
        if (students.Length > 0)
        {
            foreach (StudentStats student in students)
            {
                totalHappiness += student.happiness;
            }

            averageHappiness = totalHappiness / students.Length;
        }

    
        float normalizedHappiness = averageHappiness / 100f;

     
        float rating = (totalRooms + normalizedHappiness) / campusCapacity;

        string campusTitle = "";

        if (rating < 4f)
        {
            campusTitle = "Struggling";
            ratingText.color = Color.red;
        }
        else if (rating >= 4f && rating < 8f)
        {
            campusTitle = "Average";
            ratingText.color = Color.yellow;
        }
        else
        {
            campusTitle = "Elite";
            ratingText.color = Color.green;
        }

        
        ratingText.text = "Rating: " + rating.ToString("F1") + " (" + campusTitle + ")";

       
        if (Mathf.Abs(rating - lastRating) > 0.01f)
        {
            lastRating = rating;
            isPopping = true;
            popTimer = 0.2f; // Pop for 0.2 seconds
        }

       
        if (isPopping)
        {
            popTimer -= Time.deltaTime;
            ratingText.transform.localScale = Vector3.one * 1.2f; 

            if (popTimer <= 0)
            {
                isPopping = false;
                ratingText.transform.localScale = Vector3.one; 
            }
        }
    }
}
// this script uses the formula ive used in the gdd to calculate student happiness by room capacity and apply that the overall campus rating in game.