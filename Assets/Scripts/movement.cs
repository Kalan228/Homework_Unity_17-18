using UnityEngine;

public class movement : MonoBehaviour
{
    public float speed = 4f;
    public GameManager gameManager; // для остановки

    // Update is called once per frame
    void Update()
    {
        if (gameManager != null && gameManager.gameOver) return;
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(-horizontal, 0, -vertical);

        transform.Translate(movement.normalized * speed * Time.deltaTime, Space.World);
    }
}
