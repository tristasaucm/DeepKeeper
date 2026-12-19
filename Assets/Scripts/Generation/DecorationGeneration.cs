//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using UnityEngine;
using UnityEngine.Tilemaps;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class DecorationGeneration : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private int Tam;
    [SerializeField] private Tile[] Decoration;
    [SerializeField] private Tilemap Floor;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private Tilemap _tilemap;
    private int _currentTam;
    private bool _genertate;
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        _tilemap = this.gameObject.GetComponent<Tilemap>();
        Vector2 ini = new Vector2(0, 0);
        
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if (!_genertate)
        {
            Generate(_tilemap.WorldToCell(transform.position), 100);
            _genertate = true;
        }
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase

    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    private void Generate(Vector3Int cellPos, int prob)
    {
        if (_currentTam < Tam)
        {

            int i = Random.Range(0, Decoration.Length);
            bool noNeighbours = NoNeighbours(cellPos);
            if (!_tilemap.HasTile(cellPos) && Floor.HasTile(cellPos) && noNeighbours && Random.Range(0,100)<35)
            {
                _tilemap.SetTile(cellPos, Decoration[i]);
                _currentTam++;
            }

            int nuevaProb = prob - 5;

            int orden = Random.Range(0, 4);

            if (orden == 0)
            {
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.right, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.up, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.left, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.down, nuevaProb);
            }
            else if (orden == 1)
            {
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.left, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.down, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.right, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.up, nuevaProb);
            }
            else if (orden == 2)
            {
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.up, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.right, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.down, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.left, nuevaProb);
            }
            else
            {
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.down, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.left, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.up, nuevaProb);
                if (Random.Range(0, 100) < prob) Generate(cellPos + Vector3Int.right, nuevaProb);
            }
        }

    }
    private bool NoNeighbours(Vector3Int cellPos)
    {
        bool noNeighbours = true;
        for (int x = -2; x <= 2; x++)
        {
            for (int y = -2; y <= 2; y++)
            {
                if (_tilemap.HasTile(cellPos + new Vector3Int(x, y, 0)))
                {
                    noNeighbours = false;
                }
            }
        }
        return noNeighbours;
    }
    #endregion   

} // class DecorationGeneration 
// namespace
