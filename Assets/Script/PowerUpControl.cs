using System.Collections.Generic;
using UnityEngine;

public class PowerUpControl : MonoBehaviour
{
    public List<GameObject> _powerUp;

    GameControl _gameControl;
    private void Start()
    {
        _gameControl= gameObject.GetComponent<GameControl>();

        _gameControl._powerUpControl = gameObject.GetComponent<PowerUpControl>();
    }
}
