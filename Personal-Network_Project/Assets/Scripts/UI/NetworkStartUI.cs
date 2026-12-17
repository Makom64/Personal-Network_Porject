using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkStartUI : MonoBehaviour
{
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;
    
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
        _hostButton.onClick.AddListener(OnHostButtonClicked);
        _clientButton.onClick.AddListener(OnClientButtonClicked);
    }
        
    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(OnHostButtonClicked);
        _clientButton.onClick.RemoveListener(OnClientButtonClicked);
    }

    private void OnHostButtonClicked()
    {
        // 호스트 시작
        if (!NetworkManager.Singleton.StartHost()) return;
        // UI 비활성화
        gameObject.SetActive(false);
    }

    private void OnClientButtonClicked()
    {
        // 클라이언트 시작
        if (!NetworkManager.Singleton.StartClient()) return;
        // UI 비활성화
        gameObject.SetActive(false);
    }
        
    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvent;
    }
        
    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvent;
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"NetworkStartUI : 접속 - {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }
}
