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
public class Plant : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    /// <summary>
    /// Fases de la planta sus sprites ordenados 
    /// </summary>
    [SerializeField] private Sprite[] Fases;
    /// <summary>
    /// Prefabs de los objetos que va a soltar
    /// </summary>
    [SerializeField] private GameObject []ObjetosSoltados;
    /// <summary>
    /// Capa donde estan las plantas
    /// </summary>
    [SerializeField] private LayerMask CapaPlanta;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    /// <summary>
    /// Sprite renderer de la planta
    /// </summary>
    private SpriteRenderer _spriteRender;
    /// <summary>
    /// Tiempo que empieza la fase
    /// </summary>
    private float _startTime;
    /// <summary>
    /// Tiempo que tarda en cambiar de fase
    /// </summary>
    private float _timeToChange;
    /// <summary>
    /// Etapa en la que se encuentra
    /// </summary>
    private int _etapa = 0;
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        //Ponemos el tiempo inicial y el tiempo de crecimiento por fase
        _startTime = Time.time;
        _timeToChange = Random.Range(3, 10);
        //Obtenemos el sprite renderer
        _spriteRender = GetComponent<SpriteRenderer>();
        if (!_spriteRender)
        {
            Debug.Log("Falta sprite render en planta");
        }
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        //Miramos si ha pasado el tiempo suficiente para cambiar de fase
        if(Time.time -_startTime > _timeToChange)
        {
            if (_etapa < Fases.Length-1)
            {
                _etapa++;
                _spriteRender.sprite = Fases[_etapa];
                _startTime = Time.time;
            }
        }
        //Miramos si nos han hecho click para recogernos
        Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D hit = Physics2D.OverlapPoint(selectedPos, CapaPlanta);
        if (InputManager.Instance.DestroyWasPressedThisFrame() &&  hit && hit.gameObject == gameObject  && !EventSystem.current.IsPointerOverGameObject() )
        {
            if (_etapa == Fases.Length - 1)
            {
                for(int i = 0; i < ObjetosSoltados.Length; i++)
                {
                    Instantiate(ObjetosSoltados[i], transform.position, Quaternion.identity);
                }
                
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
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

    #endregion   

} // class Plant 
// namespace
