//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using System;
using TMPro;
using UnityEngine;
using static UnityEditor.PlayerSettings;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class Inventory : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase

    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private Item[] _bag;
    private GameObject[] _objetsBag;
    private Item _itemToPick;
    private int _currentPos;
    private Transform _objetTransform;
    private Eating _eating;
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        _bag = new Item[12];
        _objetsBag = new GameObject[12];
        _currentPos = 0;
        _eating = GetComponentInParent<Eating>();
        ItemsSet(LevelManager.Instance.getInventory());
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    /// <summary>
    /// Suelta un objeto del inventario si no se trata de comida sino se lo come
    /// </summary>
    /// <param name="pos"></param>
    public void DropItem(int pos)
    {
        if (_bag[pos] != null)
        {
            Debug.Log("soltando");
            //Ponemos el que tiramos en ultima posicion
            GameObject temp = _objetsBag[pos];
            Item itemTemp = _bag[pos];
            for (int i = pos; i < _bag.Length - 1; i++)
            {
                //Movemos todos uno a la izquierda
                _bag[i] = _bag[i + 1];
                _objetsBag[i] = _objetsBag[i + 1];
            }
            //Vaciamos la ultima posicion para evitar duplicados
            _bag[_bag.Length - 1] = null;
            _objetsBag[_objetsBag.Length - 1] = null;
            _currentPos--;
            if (!Consum(temp))
            {
                _objetTransform = temp.GetComponent<Transform>();
                Vector3 position = this.transform.position;
                position.x += 2;
                _objetTransform.position = position;
                temp.SetActive(true);
            }
           

        }
       

    }
    /// <summary>
    /// Añade un objeto a un cofre o a un sitio con huecos
    /// </summary>
    /// <param name="pos">posicion del objeto que quieres</param>
    /// <returns></returns>
    public GameObject AddItemToChess(int pos)
    {
        if (_bag[pos] != null)
        {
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
            return temp;
        }
        return null;
        
    }
    /// <summary>
    /// Obtiene el sprite del objeto que quieres
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public Sprite GetItem(int pos)
    {
        SpriteRenderer item = _objetsBag[pos].GetComponent<SpriteRenderer>();
        return item.sprite;
    }
    public bool HasItem(int pos)
    {
        bool hasItem = _objetsBag[pos] != null;
        return hasItem;
    }
    public int HasSeeds()
    {
        int i = 0;
        bool Seed = false;
        while (i< _bag.Length && !Seed)
        {
            if (_bag[i]!= null)
            {
                Seed = _bag[i].Seeds();
            }
            
            i++;
        }
        if(i == _bag.Length)
        {
            i = -1;
        }
        return i;
    }
    public int HasWood()
    {
        int i = 0;
        bool Seed = false;
        while (i < _bag.Length && !Seed)
        {
            if (_bag[i] != null)
            {
                Seed = _bag[i].Wood();
            }

            i++;
        }
        if (i == _bag.Length)
        {
            i = -1;
        }
        return i;
    }
    public int TypePlant(int num)
    {
        return _bag[num].GetComponent<Seeds>().GetTipo();
    }
    public void UseSeed(int pos)
    {
        if (_bag[pos] != null)
        {
            Debug.Log("soltando");
            //Ponemos el que tiramos en ultima posicion
            GameObject temp = _objetsBag[pos];
            Item itemTemp = _bag[pos];
            for (int i = pos; i < _bag.Length - 1; i++)
            {
                //Movemos todos uno a la izquierda
                _bag[i] = _bag[i + 1];
                _objetsBag[i] = _objetsBag[i + 1];
            }
            Seed(temp);
        }
    }
    public void UseWood(int pos)
    {
        if (_bag[pos] != null)
        {
            Debug.Log("soltando");
            //Ponemos el que tiramos en ultima posicion
            GameObject temp = _objetsBag[pos];
            Item itemTemp = _bag[pos];
            for (int i = pos; i < _bag.Length - 1; i++)
            {
                //Movemos todos uno a la izquierda
                _bag[i] = _bag[i + 1];
                _objetsBag[i] = _objetsBag[i + 1];
            }
            if (itemTemp.Wood())
            {
                Debug.Log("destruyendo madera");
                _bag[_bag.Length - 1] = null;
                _objetsBag[_objetsBag.Length - 1] = null;
                _currentPos--;
                Destroy(temp);
            }
        }
    }
    public bool pickItem(GameObject item)
    {
        if(_currentPos < _bag.Length && item != null)
        {
            _itemToPick = item.GetComponent<Item>();
            if (_itemToPick)
            {
                //Añadimos el item al array
                _bag[_currentPos] = _itemToPick;
                //guardamos en el array de objetos y lo desactivamos
                _objetsBag[_currentPos] = item.gameObject;
                _objetsBag[_currentPos].SetActive(false);
                _currentPos++;
            }
            return true;
        }else
        {
            return false;
        }
        
    }
    public void SaveInvetory()
    {
        LevelManager.Instance.saveInventory(_objetsBag);
    }

    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    private void ItemsSet(GameObject[] list)
    {
        for (int i = 0; i < list.Length; i++)
        {
            pickItem(list[i]);
        }
    }
    private bool Consum(GameObject temp)
    {
        Food food = temp.GetComponent<Food>();
        //Miramos que sea comida
        if (food)
        {
            _eating.EatFood(food.Consum());
            Destroy(temp);
            return true;
        }else
        {
            return false;
        }

    }
    private void Seed(GameObject temp)
    {

        Seeds seed = temp.GetComponent<Seeds>();
        //Miramos que sea comida
        if (seed)
        {
            _bag[_bag.Length - 1] = null;
            _objetsBag[_objetsBag.Length - 1] = null;
            _currentPos--;
            Destroy(temp);
        }
      
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(_currentPos < _bag.Length)
        {
            _itemToPick = collision.GetComponent<Item>();
            if (_itemToPick)
            {
                //Añadimos el item al array
                _bag[_currentPos] = _itemToPick;
                //guardamos en el array de objetos y lo desactivamos
                _objetsBag[_currentPos] = collision.gameObject;
                _objetsBag[_currentPos].SetActive(false);
                _currentPos++;
                collision.transform.SetParent(null); 
                DontDestroyOnLoad(collision.gameObject);
            }
        }
        
    }
    #endregion   

} // class Inventory 
// namespace
