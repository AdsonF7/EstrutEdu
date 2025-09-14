using UnityEngine;
public class RotulaModel : MonoBehaviour
{
    [SerializeField]
    private float _base = 0.2f;

    public float Base
    {
        get => _base;
        set
        {
            if (_base == value) return;
            _base = value;
            AtualizarMalha();
        }
    }

    [SerializeField]
    private float _altura = 0.2f;

    public float Altura
    {
        get => _altura;
        set
        {
            if (_altura == value) return;
            _altura = value;
            AtualizarMalha();
            Debug.Log("Altura atualizada para: " + _altura);
        }
    }

    private MeshFilter _filtroMalha;
    private BoxCollider _colisor;

    public void AtualizarMalha()
    {
        if (_filtroMalha == null)
            return;

        var malha = new Mesh();
        var vertices = new Vector3[12];
        vertices[0] = new Vector3(-Base * 5 / 2f, 0, -Altura * 5 / 2f);
        vertices[1] = new Vector3(Base * 5 / 2f, 0, -Altura * 5 / 2f);
        vertices[2] = new Vector3(Base * 5 / 2f, 0, Altura * 5 / 2f);
        vertices[3] = new Vector3(-Base * 5 / 2f, 0, Altura * 5 / 2f);
        vertices[4] = new Vector3(-Base / 2f, 0.5f, -Altura / 2f);
        vertices[5] = new Vector3(Base / 2f, 0.5f, -Altura / 2f);
        vertices[6] = new Vector3(Base / 2f, 0.5f, Altura / 2f);
        vertices[7] = new Vector3(-Base / 2f, 0.5f, Altura / 2f);

        var triangles = new int[60] {
            0, 5, 1, 0, 4, 5,
            1, 6, 2, 1, 5, 6,
            2, 7, 3, 2, 6, 7,
            3, 4, 0, 3, 7, 4,
            4, 9, 5, 4, 8, 9,
            5, 10, 6, 5, 9, 10,
            6, 11, 7, 6, 10, 11,
            7, 8, 4, 7, 11, 8,
            8, 10, 9, 8, 11, 10,
            0, 1, 2, 0, 2, 3
        };


        malha.Clear();
        malha.MarkDynamic();
        malha.vertices = vertices;
        malha.triangles = triangles;
        malha.RecalculateNormals();
        _filtroMalha.sharedMesh = malha;
    }
}