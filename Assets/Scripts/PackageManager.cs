using UnityEngine;
using TMPro;
using System.Collections;

public class PackageManager : MonoBehaviour
{
    public PackageSpawner packageSpawner;
    public TargetSpawner targetSpawner;
    public GameObject package;
    public GameObject target;
    public TargetArrow arrow;

    public AudioSource sfxSource;
    public AudioClip pickupSound;
    public AudioClip deliverySound;

    public GameObject gameOverPanel;

    public TMP_Text scoreText;
    public TMP_Text timerText;

    public TMP_Text finalscoreText;
    public float timeRemaining = 60f;

    int score = 0;
    private bool carryingPackage = false; // State-driven tracking

    IEnumerator Start()
    {
        yield return null;
        yield return null;

        carryingPackage = false;
        packageSpawner.SpawnPackage(true);
        target.SetActive(false);
        
        UpdateArrowTarget();
    }

    void Update()
    {
        timeRemaining -= Time.deltaTime;
        if(timeRemaining <= 0)
        {
            gameOverPanel.SetActive(true);
            finalscoreText.text = "Final Score: " + score;
            return;
        }

        timerText.text = "Time: " + Mathf.CeilToInt(timeRemaining);
        scoreText.text = "Score: " + score;

        UpdateArrowTarget();
    }

    void UpdateArrowTarget()
    {
        // Rely purely on internal game state rather than GameObject activity
        if (!carryingPackage)
        {
            if (package != null) arrow.target = package.transform;
        }
        else
        {
            if (target != null) arrow.target = target.transform;
        }
    }

    public void PackageCollected()
    {
        // Remove the restrictive activeSelf check so it triggers instantly on pickup
        if (!carryingPackage)
        {
            carryingPackage = true;
            package.SetActive(false); // Safeguard closure
            
            // Forces the target to spawn instantly ignoring bounds if necessary
            targetSpawner.SpawnTarget(true); 
            
            UpdateArrowTarget();
            if (sfxSource != null && pickupSound != null)
            {
                sfxSource.PlayOneShot(pickupSound);
            }
        }
    }

    public void DeliveryCompleted()
    {
        if (carryingPackage)
        {
            carryingPackage = false;
            target.SetActive(false); // Safeguard closure
            score++;
            
            packageSpawner.SpawnPackage(true);
            UpdateArrowTarget();
            
            if (sfxSource != null && deliverySound != null)
            {
                sfxSource.PlayOneShot(deliverySound);
            }
        }
    }
}