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
public class PauseManager : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private GameObject PanelInventario;
    [SerializeField] private GameObject PanelPerfil;
    [SerializeField] private GameObject PanelMapa;
    [SerializeField] private GameObject Panel;
    [SerializeField] private GameObject Panel5;
    [SerializeField] private Image Vida;
    [SerializeField] private Image Hambre;
    [SerializeField] private Image Sed;
    [SerializeField] private GameObject Player;
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private bool _pause;
    private Eating _eating;
    private Drinking _drinking;
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        PanelPerfil.SetActive(true);
        PanelMapa.SetActive(false);
        PanelInventario.SetActive(false);
        _pause = false;
        _eating = Player.GetComponent<Eating>();
        if (!_eating)
        {
            Debug.Log("falata eating en el player");
        }
        _drinking = Player.GetComponent<Drinking>();
        if (!_drinking)
        {
            Debug.Log("falata drinking en el player");
        }
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        Hambre.fillAmount = _eating.GetBarInfo();
        Sed.fillAmount = _drinking.GetBarInfo();
        if (InputManager.Instance.PauseWasPressedThisFrame())
        {
            if (!_pause)
            {
                LevelManager.Instance.ChangeToPause();
                _pause = true;
            }
            else
            {
                LevelManager.Instance.ChangeToUnPause();
                _pause = false;
            }
           
        }
    }

    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase
    public void ActivatePerfil()
    {
        PanelPerfil.SetActive(true);
        PanelMapa.SetActive(false);
        PanelInventario.SetActive(false);
    }
    public void ActivateInventario()
    {
        PanelPerfil.SetActive(false);
        PanelMapa.SetActive(false);
        PanelInventario.SetActive(true);
    }
    public void ActivateMapa()
    {
        PanelPerfil.SetActive(false);
        PanelMapa.SetActive(true);
        PanelInventario.SetActive(false);
    }
    #endregion
    
    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase

    #endregion   

} // class UIManager 
// namespace
