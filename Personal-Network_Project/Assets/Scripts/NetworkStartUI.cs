using UnityEngine;
using UnityEngine.UI;

public class NetworkStartUI : MonoBehaviour
{
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _startButton;
    
    private void OnEnable()
    {
        BindeButtonEvents();
    }
        
    private void Start()
    {
        BindNetworkEvents();
    }
        
    private void OnDisable()
    {
        UnbindButtonEvents();
    }

    private void OnDestroy()
    {
        UnbindNetworkEvents();
    }
        
    private void BindeButtonEvents()
    {
            
    }
        
    private void UnbindButtonEvents()
    {
        
    }
        
    private void BindNetworkEvents()
    {
        
    }
        
    private void UnbindNetworkEvents()
    {
            
    }
        
    
}
