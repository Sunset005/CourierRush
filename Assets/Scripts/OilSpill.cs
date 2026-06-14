using UnityEngine;

public class OilSpill : MonoBehaviour
{
    private float originalMaxSpeed;
    private float originalTurnSpeed;
    private bool initializedSpeeds = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CarController car = other.GetComponent<CarController>();
        if (car != null)
        {
            // Capture the car's current settings before modifying them
            if (!initializedSpeeds)
            {
                originalMaxSpeed = car.maxSpeed;
                originalTurnSpeed = car.turnSpeed;
                initializedSpeeds = true;
            }

            car.maxSpeed = originalMaxSpeed * 0.5f; // Slow down by 50%
            car.turnSpeed = originalTurnSpeed * 0.5f;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        CarController car = other.GetComponent<CarController>();
        if (car != null && initializedSpeeds)
        {
            // Safely restore whatever inspector values the car had
            car.maxSpeed = originalMaxSpeed;
            car.turnSpeed = originalTurnSpeed;
            initializedSpeeds = false; 
        }
    }
}