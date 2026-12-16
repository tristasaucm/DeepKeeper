//---------------------------------------------------------
// Breve descripción del contenido del archivo
// DeepKeeper
//---------------------------------------------------------

// Añadir aquí el resto de directivas using
using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;



/// <summary>
/// Descripción de qué es y para qué sirve
/// </summary>
public class Item : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos públicos y de inspector en formato PascalCase
    [SerializeField] private Type tipo;
    [SerializeField] private TipoPlantas tipoPlanta; 
    [SerializeField] private float NutritionalValue;
    #endregion
    
    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // Los atributos privados en formato _camelCase
    private enum TipoPlantas
    {
        Fresas,Patatas,Puerros
    }
    private enum Type
    {
        Logs,Seeds,Food
    }
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        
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
    public bool Consum()
    {
        return tipo == Type.Food;
    }
    public float GetNutritionalValue()
    {
        return NutritionalValue;
    }
    public bool Seeds()
    {
        return tipo ==  Type.Seeds;
    }
    public bool Wood()
    {
        return tipo == Type.Logs;
    }
    public int GetTipo()
    {
        switch (tipoPlanta)
        {
            case TipoPlantas.Fresas: return 1;break;
            case TipoPlantas.Puerros: return 2;break;
            case TipoPlantas.Patatas: return 3;break;
        }
        return 0;
    }
    #endregion
    
    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí con ///<summary>
    // Estos métodos se nombren en formato PascalCase

    #endregion   

} // class Item 
// namespace
