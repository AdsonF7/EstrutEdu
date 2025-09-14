using UnityEngine;
using UnityEngine.UIElements;

class CameraControl : MonoBehaviour
{
    public Transform alvo;      // objeto que a câmera vai orbitar
    public float distancia = 15f;
    public float sensibilidade = 2f;
    public float suavizacao = 5f;

    private float rotX;
    private float rotY;

    void Start()
    {
        if (alvo != null)
        {
            Vector3 pos = transform.position - alvo.position;
            //distancia = pos.magnitude;
        }

        Vector3 angulos = transform.eulerAngles;
        rotX = angulos.y;
        rotY = angulos.x;
    }

    void LateUpdate()
    {
        if (alvo == null) return;
        if (Input.GetMouseButton(2))
        {
            rotX += Input.GetAxis("Mouse X") * sensibilidade;
            rotY -= Input.GetAxis("Mouse Y") * sensibilidade;
            rotY = Mathf.Clamp(rotY, -80f, 80f);
        }

        if (Input.mouseScrollDelta.y < 0)
        {
            distancia += (float)0.5;
        }
        if (Input.mouseScrollDelta.y > 0)
        {
            distancia -= (float)0.5;
        }
        Quaternion rotacao = Quaternion.Euler(rotY, rotX, 0);

        Vector3 posicao = rotacao * new Vector3(0.0f, 0.0f, -distancia) + alvo.position;

        transform.rotation = Quaternion.Slerp(transform.rotation, rotacao, Time.deltaTime * suavizacao);
        transform.position = Vector3.Lerp(transform.position, posicao, Time.deltaTime * suavizacao);
    }
}