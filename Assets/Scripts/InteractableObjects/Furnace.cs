//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEditor.PlayerSettings;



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
    private Burnable _burnable;
    private bool _itemToburn;
    private bool _burn;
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
        _bag = new Item[3];
        _objetsBag = new GameObject[3];
        _itemToburn = false;
        _burn = false;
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
        if (HasItem(0) && HasItem(1))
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
        if (!_burn || !_itemToburn)
        {
            
            //Mirar si es un objeto que se puede meter
            GameObject item = Player.AddItemToChess(pos);
           

            if (item)
            {

                _itemToPick = item.GetComponent<Item>();
                _burnable = item.GetComponent<Burnable>();
                //Miramos de que tipo es para ponerlo arriba o abajo
                if(!_itemToPick.Wood() && !_burnable)
                {
                    Player.pickItem(item);
                }
                if(_itemToPick.Wood() && _burn)
                {
                    Player.pickItem(item);
                }
                if(_itemToburn && _burnable)
                {

                    Player.pickItem(item);
                }
               if(_itemToPick.Wood() && !_burn)
                {
                    //Añadimos el item al array
                    _bag[0] = _itemToPick;
                    //guardamos en el array de objetos y lo desactivamos
                    _objetsBag[0] = item;
                    _objetsBag[0].SetActive(false);
                    _burn = true;
                }
                else if(!_itemToburn && _burnable)
                {
                    //Añadimos el item al array
                    _bag[1] = _itemToPick;
                    //guardamos en el array de objetos y lo desactivamos
                    _objetsBag[1] = item;
                    _objetsBag[1].SetActive(false);
                    _itemToburn = true;
                }
                   
            }


        }
    }

    public void RemoveItem(int pos)
    {
        if (_objetsBag[pos] != null)
        {
            if (Player.pickItem(_objetsBag[pos]))
            {
                if(pos == 0)
                {
                    _bag[pos] = null;
                    _objetsBag[pos] = null;
                    _burn = false;
                }
                else
                {
                    _bag[pos] = null;
                    _objetsBag[pos] = null;
                    _itemToburn = false;
                }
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
            _objetsTransform = temp.GetComponent<Transform>();
            Vector3 position = this.transform.position;
            _objetsTransform.position = position;
            temp.SetActive(true);

        }


    }
    private void Burn()
    {
        Burnable burn = _objetsBag[1].GetComponent<Burnable>();
        if (!burn.IsBurn())
        {
            burn.burn();
            GameObject temp = _objetsBag[1];
            Item itemTemp = _bag[1];
            _bag[1] = null;
            _objetsBag[1] = null;
            _bag[0] = null;
            _objetsBag[0] = null;

            //Cambiando a posicion salida
            Debug.Log("salida");
            _bag[2] = itemTemp;
            _objetsBag[2] = temp;
            _burn = false;
        }
     
    }
    #endregion

} // class Furnace 
// namespace
