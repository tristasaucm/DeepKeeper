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
public class WaterRecolector : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private GameObject[] ObjetosSoltados;
    [SerializeField] private LayerMask CapaDefault;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private float _startTime;
    private float _timeToChange;
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        _startTime = Time.time;
        _timeToChange = Random.Range(10, 20);
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {

        if (Time.time - _startTime > _timeToChange)
        {
            _startTime = Time.time;
            DropObjects();
           
        }
        if (UiManager.Instance.GetObjetsActive())
        {
            Vector2 selectedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(selectedPos, CapaDefault);
            if (InputManager.Instance.DestroyWasPressedThisFrame() && hit && hit.gameObject == gameObject && !EventSystem.current.IsPointerOverGameObject())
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
    private void DropObjects()
    {
        for (int i = 0; i < ObjetosSoltados.Length; i++)
        {
            Instantiate(ObjetosSoltados[i], transform.position, Quaternion.identity);
        }
    }
    #endregion   

} // class WaterRecolector 
// namespace
