using UnityEngine;
using TMPro;

public class GestionClic : MonoBehaviour
{
    [SerializeField] TMP_Text texteAffiche;
    public void AfficheNomObjet(string nomObject)
    {
        texteAffiche.text = string.Empty;
        CancelInvoke();
        texteAffiche.text = nomObject;
        Invoke("Efface", 2f);
    }

    void Efface()
    {
        texteAffiche.text = string.Empty;
    }
}
