using System.Collections.Immutable;
using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class DistractionsController : MonoBehaviour
{
    [SerializeField]
    private DistractionInfo[] distractions;

    private PlayableDirector _director;

    public ImmutableArray<DistractionInfo> Distractions => distractions.ToImmutableArray();

    private void Awake()
    {
        _director = GetComponent<PlayableDirector>();
    }

    public DistractionInfo GetRandom()
    {
        return distractions[Random.Range(0, distractions.Length)];
    }
}
