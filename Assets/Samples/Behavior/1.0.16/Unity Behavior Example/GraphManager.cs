using UnityEngine;

public class GraphManager : MonoBehaviour
{
    [SerializeField] private CustomTick eventChannel;

    void Start()
    {
        // InvokeRepeating(nameof(GraphTick), 0, 0.5f);
    }

    public void GraphTick()
    {
        eventChannel.SendEventMessage();
    }

    void FixedUpdate()
    {
        GraphTick();

    }
}
