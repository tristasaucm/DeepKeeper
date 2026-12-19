//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using static UnityEngine.EventSystems.EventTrigger;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class ConstructionRaft : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private TileBase Tile;
    [SerializeField] private GameObject[] objets;
    [SerializeField] private Tilemap TilemapBalsa;
    [SerializeField] private GameObject Preview;
    [SerializeField] private Tilemap Cultivos;
    [SerializeField] private Sprite maceta;
    [SerializeField] private LayerMask capaDefault;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    /// <summary>
    /// Tilemap de la contruccion encima de la balsa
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
    private int _current = 0;
    private int max;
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
        max = objets.Length;
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
       // if (InputManager.Instance.CraftWasPressedThisFrame())
       // {
       //     _construct = !_construct;
       //     TilemapBalsa.gameObject.GetComponent<Construction>().Desactivate();
       //     Preview.SetActive(_construct);
       // }
        if (_construct)
        {
            UiManager.Instance.ObjectsActive();
            Construct();
            if (InputManager.Instance.PreviousWasPressedThisFrame())
            {
               
                _current--;
                if(_current < 0)
                {
                    _current = max;
                }
            }
            else if (InputManager.Instance.NextWasPressedThisFrame())
            {
                _current++;
                if (_current > max)
                {
                    _current = 0;
                }
            }
            if(_current < max)
            {
                _previewColor.sprite = objets[_current].GetComponent<SpriteRenderer>().sprite;
            }
            else
            {
                _previewColor.sprite = maceta;
            }
          
        }
        else
        {
            UiManager.Instance.ObjectsUnActive();
        }
        
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase

    public void Activate()
    {
        _construct = true;
        Preview.SetActive(_construct);
    }
    public void Desactivate()
    {
        _construct = false;
        Preview.SetActive(_construct);
    }
    public bool isActive()
    {
        return _construct;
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
        Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int CellPos = _tilemap.WorldToCell(selectedPos);
        Vector3 centro = _tilemap.GetCellCenterWorld(CellPos);
        if (TilemapBalsa.HasTile(CellPos)&& Physics2D.OverlapPoint(centro, capaDefault) == null)
        {
            _previewColor.color = Color.white;
        }
        else
        {
            _previewColor.color = Color.red;
        }
        if (InputManager.Instance.PlaceWasPressedThisFrame() && Physics2D.OverlapPoint(centro, capaDefault) == null)
        {
            if (!_tilemap.HasTile(CellPos) && TilemapBalsa.HasTile(CellPos) &&!EventSystem.current.IsPointerOverGameObject())
            {
                if(_current == max)
                {
                    _tilemap.SetTile(CellPos, Tile);
                }
                else
                {
                    Instantiate(objets[_current], centro, Quaternion.identity);
                }
                
                //Gastamos recursos 
            }
        }
        else if (InputManager.Instance.DestroyWasPressedThisFrame())
        {
            if (_tilemap.HasTile(CellPos) && !Cultivos.HasTile(CellPos))
            {
                _tilemap.SetTile(CellPos, null);
                //Recuperamos recursos 
            }
        }
    }
   
    #endregion   

} // class ConstructionRaft 
// namespace
