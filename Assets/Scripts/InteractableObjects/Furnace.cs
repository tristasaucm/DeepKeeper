//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using UnityEngine;
using UnityEngine.EventSystems;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class Furnace : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private GameObject PanelFurnace;
    [SerializeField] private LayerMask CapaDefault;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private Item[] _bag;
    private GameObject[] _objetsBag;
    private PlayerMovement _player;
    private Inventory Player;
    private Item _itemToPick;
    private int _currentPos;
    private Transform _objetsTransform;
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        _bag = new Item[2];
        _objetsBag = new GameObject[2];
        _currentPos = 0;
        PanelFurnace.SetActive(false);
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if (UiManager.Instance.GetObjetsActive())
        {
            Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(selectedPos, CapaDefault);
            if (InputManager.Instance.DestroyWasPressedThisFrame() && hit && hit.gameObject == gameObject && !EventSystem.current.IsPointerOverGameObject())
            {
                //Soltamos los objetos del interior
                IsBeenDestroy();
                Destroy(gameObject);
            }
        }
        if (HasItem(0))
        {
            Burn();
        }
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    public Sprite GetItem(int pos)
    {
        SpriteRenderer item = _objetsBag[pos].GetComponent<SpriteRenderer>();
        return item.sprite;
    }
    public Sprite GetItemPlayer(int pos)
    {
        Sprite item = Player.GetItem(pos);
        return item;
    }
    public bool HasItem(int pos)
    {
        bool hasItem = _objetsBag[pos] != null;
        return hasItem;
    }
    public bool PlayerHasItem(int pos)
    {
        bool hasItem = Player.HasItem(pos);
        return hasItem;
    }
    public void AddItem(int pos)
    {
        if (_currentPos < _bag.Length)
        {
            
            GameObject item = Player.AddItemToChess(pos);
           

            if (item)
            {
                _itemToPick = item.GetComponent<Item>();
                //Miramos de que tipo es para ponerlo arriba o abajo
               if(_itemToPick.Wood())
                {

                }
                else
                {

                }
                    //Añadimos el item al array
                    _bag[_currentPos] = _itemToPick;
                //guardamos en el array de objetos y lo desactivamos
                _objetsBag[_currentPos] = item;
                _objetsBag[_currentPos].SetActive(false);
                _currentPos++;
            }


        }
    }

    public void RemoveItem(int pos)
    {
        if (_objetsBag[pos] != null)
        {
            if (Player.pickItem(_objetsBag[pos]))
            {
                //Si lo recoge lo borramos
                for (int i = pos; i < _bag.Length - 1; i++)
                {
                    //Movemos todos uno a la izquierda
                    _bag[i] = _bag[i + 1];
                    _objetsBag[i] = _objetsBag[i + 1];
                }
                _bag[_bag.Length - 1] = null;
                _objetsBag[_objetsBag.Length - 1] = null;
                _currentPos--;
            }
        }
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    private void OnTriggerEnter2D(Collider2D collision)
    {
        _player = collision.GetComponent<PlayerMovement>();
        if (_player)
        {
            Player = collision.GetComponentInChildren<Inventory>();
            PanelFurnace.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _player = collision.GetComponent<PlayerMovement>();
        if (_player)
        {

            PanelFurnace.SetActive(false);
        }
    }
    private void IsBeenDestroy()
    {
        Debug.Log("soltando items");
        for (int i = 0; i < _objetsBag.Length; i++)
        {
            DropItem(i);
        }
    }
    private void DropItem(int pos)
    {
        if (_bag[pos] != null)
        {
            //Debug.Log("soltando");
            //Ponemos el que tiramos en ultima posicion
            GameObject temp = _objetsBag[pos];
            Item itemTemp = _bag[pos];

            for (int i = pos; i < _bag.Length - 1; i++)
            {
                //Movemos todos uno a la izquierda
                _bag[i] = _bag[i + 1];
                _objetsBag[i] = _objetsBag[i + 1];
            }

            _bag[_bag.Length - 1] = null;
            _objetsBag[_objetsBag.Length - 1] = null;
            _currentPos--;
            _objetsTransform = temp.GetComponent<Transform>();
            Vector3 position = this.transform.position;
            _objetsTransform.position = position;
            temp.SetActive(true);

        }


    }
    private void Burn()
    {

    }
    #endregion

} // class Furnace 
// namespace
