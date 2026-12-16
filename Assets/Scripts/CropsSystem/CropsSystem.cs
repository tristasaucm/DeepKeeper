//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEngine.EventSystems.EventTrigger;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class CropsSystem : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private TileBase MacetaTile;
    [SerializeField] private Tilemap TilemapObjetos;
    [SerializeField] private GameObject Player;
    [SerializeField] private GameObject CultivoFresas;
    [SerializeField] private GameObject CultivoPuerros;
    [SerializeField] private GameObject CultivoPatatas;
    [SerializeField] private LayerMask capaPlantas;
    /// <summary>
    /// El bool que activa y desactiva la construcion
    /// </summary>
    private bool _construct;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private Tilemap _cultivos;
    private Inventory _inventory;
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        _cultivos = this.gameObject.GetComponent<Tilemap>();
        _inventory = Player.GetComponentInChildren<Inventory>();
        _construct = false;
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        //if (InputManager.Instance.CultivateWasPressedThisFrame())
        //{
        //    _construct = !_construct;
        //    //TilemapBalsa.gameObject.GetComponent<Construction>().Desactivate();
        //    // Preview.SetActive(_construct);
        //    Debug.Log(_construct);
        //}
        if (_construct)
        {
            UiManager.Instance.CropsActive();
           // Debug.Log("Cultivos Activos");
           Construct();
        }
        else
        {
            UiManager.Instance.CropsUnActive();
        }
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    // public void ChangeCultivo(Tile Cultivo)
    //{
    //    this.Cultivo = Cultivo;
    //}
    public void Activate()
    {
        _construct = !_construct;
        //Preview.SetActive(_construct);
    }
    public void Desactivate()
    {
        _construct = false;
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    private void Construct()
    {
        //Ponemos el preview 
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //_preview.position = pos;
        Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int CellPos = _cultivos.WorldToCell(selectedPos);
        Vector3 centro = TilemapObjetos.GetCellCenterWorld(CellPos);
        int seed = _inventory.HasSeeds();
        if (InputManager.Instance.PlaceWasPressedThisFrame())
        {
            if(seed != -1)
            {
                if (TilemapObjetos.HasTile(CellPos) && Physics2D.OverlapPoint(centro, capaPlantas) == null)
                {
                    if (TilemapObjetos.GetTile(CellPos) == MacetaTile)
                    {
                        Debug.Log("plantando");
                        int type =_inventory.TypePlant(seed - 1);
                        switch (type)
                        {
                            case 1: Instantiate(CultivoFresas, centro, Quaternion.identity);break;
                            case 2: Instantiate(CultivoPuerros, centro, Quaternion.identity);break;
                            case 3: Instantiate(CultivoPatatas, centro, Quaternion.identity);break;
                        }
                        
                        _inventory.UseSeed(seed-1);
                    }

                    //Gastamos recursos 
                  
                }
            }
           
        }
    }
    #endregion   

} // class CropsSystem 
// namespace
