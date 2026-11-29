
using UnityEngine;

public class PhaseManager : MonoBehaviour
{
    [SerializeField] private int faseAtual = 1;

    public int FaseAtual => faseAtual;
    public int TotalFases => PhaseCatalog.Count;
    public bool TemProximaFase => faseAtual < TotalFases;
    public bool TemFaseAnterior => faseAtual > 1;

    public bool AvancarFase()
    {
        if (!TemProximaFase)
        {
            return false;
        }

        faseAtual++;
        return true;
    }

    public bool VoltarFase()
    {
        if (!TemFaseAnterior)
        {
            return false;
        }

        faseAtual--;
        return true;
    }

    public void DefinirFase(int novaFase)
    {
        if (PhaseCatalog.Get(novaFase) == null)
        {
            Debug.LogWarning("Fase inválida: " + novaFase);
            return;
        }

        faseAtual = novaFase;
    }
}
