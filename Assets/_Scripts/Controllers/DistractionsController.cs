using System.Collections.Immutable;
using UnityEngine;

public class DistractionsController : MonoBehaviour
{
    [SerializeField]
    private DistractionInfo[] distractions;

    public ImmutableArray<DistractionInfo> Distractions => distractions.ToImmutableArray();

    public DistractionInfo GetRandom()
    {
        return distractions[Random.Range(0, distractions.Length)];
    }
}
