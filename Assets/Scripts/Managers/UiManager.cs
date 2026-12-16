//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class UiManager : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private GameObject botonCultivos;
    [SerializeField] private GameObject botonObjetos;
    [SerializeField] private GameObject botonBalsa;
    [SerializeField] private Sprite spriteActivo;
    [SerializeField] private Sprite spriteNormal;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private static UiManager _instance;
    private Image _renderCultivos;
    private Image _renderObjetos;
    private Image _renderBalsa;
    private bool _crops;
    private bool _objects;
    private bool _raft;
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    protected void Awake()
    {
        if (_instance == null)
        {
            // Somos la primera y única instancia
            _instance = this;
            Init();
        }
        else
        {

        }
    }
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
     _renderCultivos=  botonCultivos.GetComponent<Image>();
     _renderBalsa=  botonBalsa.GetComponent<Image>();
     _renderObjetos=  botonObjetos.GetComponent<Image>();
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
    /// Propiedad para acceder a la única instancia de la clase.
    /// </summary>
    public static UiManager Instance
    {
        get
        {
            Debug.Assert(_instance != null);
            return _instance;
        }
    }
    public void CropsActive()
    {
        _renderBalsa.sprite = spriteNormal;
        _renderObjetos.sprite = spriteNormal;
        _renderCultivos.sprite = spriteActivo;
    }
    public void RaftActive()
    {
        _renderBalsa.sprite = spriteActivo;
        _renderObjetos.sprite = spriteNormal;
        _renderCultivos.sprite = spriteNormal;
    }
    public void ObjectsActive()
    {
        _renderBalsa.sprite = spriteNormal;
        _renderObjetos.sprite = spriteActivo;
        _renderCultivos.sprite = spriteNormal;
    }
    public void CropsUnActive()
    {
        _renderCultivos.sprite = spriteNormal;
    }
    public void RaftUnActive()
    {
        _renderBalsa.sprite = spriteNormal;
    }
    public void ObjectsUnActive()
    {  
        _renderObjetos.sprite = spriteNormal;
    }
    public bool GetObjetsActive()
    {
        return _renderObjetos.sprite == spriteActivo;
    }
    /// <summary>
    /// Devuelve cierto si la instancia del singleton está creada y
    /// falso en otro caso.
    /// Lo normal es que esté creada, pero puede ser útil durante el
    /// cierre para evitar usar el LevelManager que podría haber sido
    /// destruído antes de tiempo.
    /// </summary>
    /// <returns>Cierto si hay instancia creada.</returns>
    public static bool HasInstance()
    {
        return _instance != null;
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    /// <summary>
    /// Dispara la inicialización.
    /// </summary>
    private void Init()
    {
        // De momento no hay nada que inicializar
    }
    #endregion

} // class UiManager 
// namespace
