using UnityEngine;

public class ObgPowerUP : MonoBehaviour
{
    GameControl _gameControl;
    void Start()
    {
        _gameControl = GetComponent<GameControl>();
        _gameControl._powerUpControl._powerUp.Add(gameObject);
    }
}
