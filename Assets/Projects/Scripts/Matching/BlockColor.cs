using UnityEngine;

public class BlockColor : MonoBehaviour
{
    [SerializeField] private MatchColor _blockColor;
    public MatchColor ColorBlock => _blockColor;

    private void Start()
    {
        GameManager.Instance.Register();
    }
}