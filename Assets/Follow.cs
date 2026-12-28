using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform target;          // Objeto a seguir (ej. el jugador)
    public Transform camera;
    private bool getCameraPos = false;
    private Vector3 offset = new Vector3(0f, 0f, 0f);

    //x 0.3  z 1
    // Offset manual en X, Y, Z

    private void Update()
    {
        if(camera != null && !getCameraPos && camera.position != Vector3.zero)
        {
            getCameraPos = true;
            offset = new Vector3(camera.position.x, -0.5f, camera.position.z);
            Debug.Log(camera.position); 
        }
    }
    void LateUpdate()
    {
        if (target != null)
        {
            // Aplica el offset directamente en coordenadas del mundo
            Vector3 behindPosition = target.position - offset;
            //Vector3 behindPosition = target.position;

            transform.position = behindPosition;
            
        
        }
    }
}
