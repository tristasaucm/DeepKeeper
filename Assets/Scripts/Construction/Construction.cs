//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class Construction : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    /// <summary>
    /// Tile base que se usa para  el suelo
    /// </summary>
    [SerializeField] private TileBase Tile;
    /// <summary>
    /// Objeto que hace el preview
    /// </summary>
    [SerializeField] private GameObject Preview;
    /// <summary>
    /// Inventario del jugador para gastar recursos
    /// </summary>
    [SerializeField] private Inventory Player;
    /// <summary>
    /// Tilema de crafteo o objetos para no poderlos dejar flotando
    /// </summary>
    [SerializeField] private Tilemap TilemapCraft;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    /// <summary>
    /// El tilemap que nos encontramos
    /// </summary>
    private Tilemap _tilemap;
    /// <summary>
    /// Lo que se ve para saber donde colocas
    /// </summary>
    private Transform _preview;
    /// <summary>
    /// Para cambiar el color cuando esta mal 
    /// </summary>
    private SpriteRenderer _previewColor;
    /// <summary>
    /// El bool que activa y desactiva la construcion
    /// </summary>
    private bool _construct;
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
        _preview = Preview.GetComponent<Transform>();
        _previewColor = Preview.GetComponent<SpriteRenderer>();
        _construct = false;
        Preview.SetActive(false);
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        //if (InputManager.Instance.ConstructWasPressedThisFrame())
        //{
        //    _construct = !_construct;
        //    Preview.SetActive(_construct);
        //    //TilemapCrafteo.Desactivate();
        //}
        if (_construct)
        {
            UiManager.Instance.RaftActive();
           Construct();
        }
        else
        {
            UiManager.Instance.RaftUnActive();
            //Desactivate();
        }
        
        
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    /// <summary>
    /// Activa la contruccion
    /// </summary>
    public void Activate()
    {
        _construct = !_construct;
        Preview.SetActive(_construct);
    }
    /// <summary>
    /// Desactiva la constuccion
    /// </summary>
    public void Desactivate()
    {
        _construct = false;
        Preview.SetActive(_construct);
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
        _preview.position = pos;
        //Calculamos la posicion 
        Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int CellPos = _tilemap.WorldToCell(selectedPos);
        //Miramos si tenemos materiales
        int wood = Player.HasWood();
        //Color del preview
        if (_tilemap.HasTile(CellPos) && -1 != wood)
        {
            _previewColor.color = Color.red;
        }
        else
        {
            _previewColor.color = Color.white;
        }
        if (InputManager.Instance.PlaceWasPressedThisFrame() &&!EventSystem.current.IsPointerOverGameObject() && -1 != wood)
        {
            if (!_tilemap.HasTile(CellPos))
            {
                _tilemap.SetTile(CellPos, Tile);
                //Gastamos recursos 
                Player.UseWood(wood-1);
            }
        }
        else if (InputManager.Instance.DestroyWasPressedThisFrame())
        {
            if (_tilemap.HasTile(CellPos) && !TilemapCraft.HasTile(CellPos))
            {
                _tilemap.SetTile(CellPos, null);
                //Recuperamos recursos 
            }
        }
    }
  
    #endregion   

} // class Construction 
// namespace
