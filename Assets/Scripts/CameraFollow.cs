using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float followZone = 3f;
    [SerializeField] private float followSpeed = 5f;

    private float fixedX;
    private float fixedY;

    private void Awake()
    {
        // Guarda a posição original da câmera nos eixos X e Y.
        // Esses eixos não serão alterados pelo sistema de acompanhamento.
        fixedX = transform.position.x;
        fixedY = transform.position.y;
    }

    private void LateUpdate()
    {
        // A câmera é atualizada depois que todos os movimentos do Player terminaram.
        HandleFollow();
    }

    private void HandleFollow()
    {
        // Calcula a distância do Player em relação ao centro atual da câmera no eixo Z.
        float distanceFromCenter = target.position.z - transform.position.z;

        // Só move a câmera quando o Player sair da zona central.
        if (Mathf.Abs(distanceFromCenter) <= followZone)
        {
            return;
        }

        // Define o Z que a câmera precisa alcançar para trazer o Player
        // de volta para a borda da zona central.
        float targetZ = target.position.z - Mathf.Sign(distanceFromCenter) * followZone;

        // Move suavemente a câmera em direção ao novo Z.
        float newZ = Mathf.Lerp(
            transform.position.z,
            targetZ,
            followSpeed * Time.deltaTime
        );

        // Mantém X e Y fixos e altera somente Z.
        transform.position = new Vector3(
            fixedX,
            fixedY,
            newZ
        );
    }
}